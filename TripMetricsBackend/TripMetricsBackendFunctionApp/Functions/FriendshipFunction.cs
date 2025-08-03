using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using TripMetricsBackendFunctionApp.Models;
using TripMetricsBackendFunctionApp.Interfaces;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace TripMetricsBackendFunctionApp.Functions
{
    public class FriendshipFunction
    {
        private readonly IFriendshipRepository _friendshipRepository;
        private readonly IUserRepository _userRepository;
        private readonly IFriendshipRequestRepository _friendshipRequestRepository;

        public FriendshipFunction(IFriendshipRepository friendshipRepository, IUserRepository userRepository, IFriendshipRequestRepository friendshipRequestRepository)
        {
            _friendshipRepository = friendshipRepository;
            _userRepository = userRepository;
            _friendshipRequestRepository = friendshipRequestRepository;
        }

        // Helper: Convert U_Id to Name#12345
        private string ToUserTag(User user)
            => user == null ? null : $"{user.Name}#{user.U_Id.Substring(0, 5)}";

        // Helper: Parse Name#12345 to U_Id
        private async Task<string> ResolveUserTagAsync(string tag)
        {
            var match = Regex.Match(tag, @"^(?<name>.+)#(?<idPrefix>[A-Za-z0-9]{5,})$");
            if (!match.Success) return null;
            var name = match.Groups["name"].Value.Trim();
            var idPrefix = match.Groups["idPrefix"].Value.Trim();
            var users = await _userRepository.GetAllAsync();
            var user = users.FirstOrDefault(u =>
                string.Equals(u.Name?.Trim(), name, StringComparison.OrdinalIgnoreCase) &&
                (u.U_Id?.Trim().StartsWith(idPrefix, StringComparison.OrdinalIgnoreCase) ?? false));
            return user?.U_Id;
        }

        [Function("GetFriendship")]
        public async Task<HttpResponseData> GetFriendship(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = "friendships/{user1Id}/{user2Id}")] HttpRequestData req,
            string user1Id,
            string user2Id)
        {
            var logger = req.FunctionContext.GetLogger("GetFriendship");
            try
            {
                if (string.IsNullOrWhiteSpace(user1Id) || string.IsNullOrWhiteSpace(user2Id))
                    return await BadRequest(req, "User IDs must be valid and not empty.");

                var friendship = await _friendshipRepository.GetByIdsAsync(user1Id, user2Id);
                if (friendship == null)
                    return await NotFound(req, "Friendship not found.");

                var friendId = friendship.User1_Id == user1Id ? friendship.User2_Id : friendship.User1_Id;
                var friendUser = (await _userRepository.GetByIdAsync(friendId));
                var dto = new FriendDto
                {
                    FriendTag = ToUserTag(friendUser),
                    FriendName = friendUser?.Name,
                    FriendshipDate = friendship.CreatedAt,
                    InitiatorTag = ToUserTag(await _userRepository.GetByIdAsync(friendship.InitiatorId))
                };

                var response = req.CreateResponse(System.Net.HttpStatusCode.OK);
                await response.WriteAsJsonAsync(dto);
                return response;
            }
            catch
            {
                var response = req.CreateResponse(System.Net.HttpStatusCode.InternalServerError);
                await response.WriteStringAsync("Internal server error.");
                return response;
            }
        }

        [Function("AddFriendship")]
        public async Task<HttpResponseData> AddFriendship(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = "friendships")] HttpRequestData req)
        {
            var logger = req.FunctionContext.GetLogger("AddFriendship");
            try
            {
                var body = await JsonSerializer.DeserializeAsync<AddFriendshipRequest>(req.Body);
                if (body == null || string.IsNullOrWhiteSpace(body.UserTag) || string.IsNullOrWhiteSpace(body.FriendTag))
                    return await BadRequest(req, "Invalid request. 'userTag' and 'friendTag' are required.");

                var userId = await ResolveUserTagAsync(body.UserTag);
                var friendId = await ResolveUserTagAsync(body.FriendTag);
                if (userId == null || friendId == null)
                    return await NotFound(req, "User or friend not found with the given tag.");

                if (userId == friendId)
                    return await BadRequest(req, "Cannot add yourself as a friend.");

                var user = await _userRepository.GetByIdAsync(userId);
                if (user == null)
                    return await NotFound(req, "Requesting user does not exist.");

                var existing = await _friendshipRepository.GetByIdsAsync(userId, friendId);
                if (existing != null)
                    return await Conflict(req, "Friendship already exists.");

                var friendship = new Friendship
                {
                    User1_Id = userId,
                    User2_Id = friendId,
                    CreatedAt = DateTime.UtcNow,
                    InitiatorId = userId
                };
                await _friendshipRepository.AddAsync(friendship);

                var friendUser = await _userRepository.GetByIdAsync(friendId);
                var dto = new FriendDto
                {
                    FriendTag = ToUserTag(friendUser),
                    FriendName = friendUser?.Name,
                    FriendshipDate = friendship.CreatedAt,
                    InitiatorTag = ToUserTag(user)
                };

                var response = req.CreateResponse(System.Net.HttpStatusCode.Created);
                await response.WriteAsJsonAsync(dto);
                return response;
            }
            catch
            {
                var response = req.CreateResponse(System.Net.HttpStatusCode.InternalServerError);
                await response.WriteStringAsync("Internal server error.");
                return response;
            }
        }

        [Function("DeleteFriendship")]
        public async Task<HttpResponseData> DeleteFriendship(
            [HttpTrigger(AuthorizationLevel.Function, "delete", Route = "friendships/{user1Id}/{user2Id}")] HttpRequestData req,
            string user1Id,
            string user2Id)
        {
            if (string.IsNullOrWhiteSpace(user1Id) || string.IsNullOrWhiteSpace(user2Id))
                return await NotFound(req, "User IDs must be provided.");

            var friendship = await _friendshipRepository.GetByIdsAsync(user1Id, user2Id);
            if (friendship == null)
                return await NotFound(req, "Friendship not found.");

            await _friendshipRepository.DeleteAsync(user1Id, user2Id);
            var response = req.CreateResponse(System.Net.HttpStatusCode.NoContent);
            return response;
        }

        [Function("GetUserFriends")]
        public async Task<HttpResponseData> GetUserFriends(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = "friends/{userId}")] HttpRequestData req,
            string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return await NotFound(req, "User ID must be provided.");

            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
                return await NotFound(req, "User not found with the given ID.");

            var friendships = await _friendshipRepository.GetByUserIdAsync(userId);

            var friends = new List<FriendDto>();
            foreach (var f in friendships)
            {
                var otherId = f.User1_Id == userId ? f.User2_Id : f.User1_Id;
                var otherUser = await _userRepository.GetByIdAsync(otherId);
                friends.Add(new FriendDto
                {
                    FriendTag = ToUserTag(otherUser),
                    FriendName = otherUser?.Name,
                    FriendshipDate = f.CreatedAt,
                    InitiatorTag = ToUserTag(await _userRepository.GetByIdAsync(f.InitiatorId))
                });
            }

            var response = req.CreateResponse(System.Net.HttpStatusCode.OK);
            await response.WriteAsJsonAsync(friends);
            return response;
        }

        [Function("SendFriendshipRequest")]
        public async Task<HttpResponseData> SendFriendshipRequest(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = "friendshiprequests")] HttpRequestData req)
        {
            var logger = req.FunctionContext.GetLogger("SendFriendshipRequest");
            try
            {
                var data = await req.ReadFromJsonAsync<FriendshipRequestDto>();
                if (data == null || string.IsNullOrWhiteSpace(data.RequesterTag) || string.IsNullOrWhiteSpace(data.ReceiverTag))
                    return await BadRequest(req, "RequesterTag and ReceiverTag required.");

                var requesterId = await ResolveUserTagAsync(data.RequesterTag);
                var receiverId = await ResolveUserTagAsync(data.ReceiverTag);
                if (requesterId == null || receiverId == null)
                    return await NotFound(req, "Requester or receiver not found with the given tag.");

                if (requesterId == receiverId)
                    return await BadRequest(req, "Cannot send request to self.");

                var requester = await _userRepository.GetByIdAsync(requesterId);
                var receiver = await _userRepository.GetByIdAsync(receiverId);
                if (requester == null || receiver == null)
                    return await NotFound(req, "Requester or receiver does not exist.");

                var existingFriendship = await _friendshipRepository.GetByIdsAsync(requesterId, receiverId);
                if (existingFriendship != null)
                    return await Conflict(req, "You are already friends.");

                if (await _friendshipRequestRepository.ExistsPendingRequestAsync(requesterId, receiverId))
                    return await Conflict(req, "A pending request already exists.");

                var request = new FriendshipRequest
                {
                    RequesterId = requesterId,
                    ReceiverId = receiverId,
                    Status = FriendshipRequestStatus.Pending,
                    CreatedAt = DateTime.UtcNow
                };
                await _friendshipRequestRepository.AddAsync(request);

                var dto = new FriendshipRequestStatusDto
                {
                    RequestId = request.Id,
                    RequesterTag = data.RequesterTag,
                    ReceiverTag = data.ReceiverTag,
                    Status = request.Status.ToString(),
                    CreatedAt = request.CreatedAt
                };

                var response = req.CreateResponse(System.Net.HttpStatusCode.Created);
                await response.WriteAsJsonAsync(dto);
                return response;
            }
            catch
            {
                var response = req.CreateResponse(System.Net.HttpStatusCode.InternalServerError);
                await response.WriteStringAsync("Internal server error.");
                return response;
            }
        }

        [Function("GetOpenFriendshipRequests")]
        public async Task<HttpResponseData> GetOpenFriendshipRequests(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = "friendshiprequests/{userId}/open")] HttpRequestData req, string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return await NotFound(req, "User ID must be provided.");

            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
                return await NotFound(req, "User not found with the given ID.");

            var requests = await _friendshipRequestRepository.GetOpenRequestsForUserAsync(userId);
            var users = (await _userRepository.GetAllAsync()).ToDictionary(u => u.U_Id);

            var dtos = requests.Select(r => new FriendshipRequestStatusDto
            {
                RequestId = r.Id,
                RequesterTag = ToUserTag(users.GetValueOrDefault(r.RequesterId)),
                ReceiverTag = ToUserTag(users.GetValueOrDefault(r.ReceiverId)),
                Status = r.Status.ToString(),
                CreatedAt = r.CreatedAt
            }).ToList();

            var response = req.CreateResponse(System.Net.HttpStatusCode.OK);
            await response.WriteAsJsonAsync(dtos);
            return response;
        }

        [Function("GetSentFriendshipRequests")]
        public async Task<HttpResponseData> GetSentFriendshipRequests(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = "friendshiprequests/{userId}/sent")] HttpRequestData req, string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return await NotFound(req, "User ID must be provided.");

            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
                return await NotFound(req, "User not found with the given ID.");

            var requests = await _friendshipRequestRepository.GetSentRequestsForUserAsync(userId);
            var users = (await _userRepository.GetAllAsync()).ToDictionary(u => u.U_Id);

            var dtos = requests.Select(r => new FriendshipRequestStatusDto
            {
                RequestId = r.Id,
                RequesterTag = ToUserTag(users.GetValueOrDefault(r.RequesterId)),
                ReceiverTag = ToUserTag(users.GetValueOrDefault(r.ReceiverId)),
                Status = r.Status.ToString(),
                CreatedAt = r.CreatedAt
            }).ToList();

            var response = req.CreateResponse(System.Net.HttpStatusCode.OK);
            await response.WriteAsJsonAsync(dtos);
            return response;
        }

        [Function("AcceptFriendshipRequest")]
        public async Task<HttpResponseData> AcceptFriendshipRequest(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = "friendshiprequests/{requestId}/accept")] HttpRequestData req, int requestId)
        {
            var request = await _friendshipRequestRepository.GetByIdAsync(requestId);
            if (request == null)
                return await NotFound(req, "Request not found.");

            if (request.Status == FriendshipRequestStatus.Accepted)
                return await Ok(req, "Request already accepted. Friendship already exists.");

            if (request.Status == FriendshipRequestStatus.Denied)
                return await Conflict(req, "Request was denied.");

            // User existence check
            var requester = await _userRepository.GetByIdAsync(request.RequesterId);
            var receiver = await _userRepository.GetByIdAsync(request.ReceiverId);
            if (requester == null || receiver == null)
                return await NotFound(req, "Requester or receiver does not exist.");

            // Check for existing friendship
            var existing = await _friendshipRepository.GetByIdsAsync(request.RequesterId, request.ReceiverId);
            if (existing != null)
            {
                await _friendshipRequestRepository.UpdateStatusAsync(requestId, FriendshipRequestStatus.Accepted);
                return await Ok(req, "Friendship already exists. Request marked as accepted.");
            }

            // Create friendship
            var friendship = new Friendship
            {
                User1_Id = request.RequesterId,
                User2_Id = request.ReceiverId,
                CreatedAt = DateTime.UtcNow,
                InitiatorId = request.RequesterId
            };
            await _friendshipRepository.AddAsync(friendship);
            await _friendshipRequestRepository.UpdateStatusAsync(requestId, FriendshipRequestStatus.Accepted);

            // Return DTO with tags
            var dto = new FriendshipRequestStatusDto
            {
                RequestId = request.Id,
                RequesterTag = ToUserTag(requester),
                ReceiverTag = ToUserTag(receiver),
                Status = FriendshipRequestStatus.Accepted.ToString(),
                CreatedAt = request.CreatedAt
            };

            var response = req.CreateResponse(System.Net.HttpStatusCode.OK);
            await response.WriteAsJsonAsync(dto);
            return response;
        }

        [Function("DenyFriendshipRequest")]
        public async Task<HttpResponseData> DenyFriendshipRequest(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = "friendshiprequests/{requestId}/deny")] HttpRequestData req, int requestId)
        {
            var request = await _friendshipRequestRepository.GetByIdAsync(requestId);
            if (request == null || request.Status != FriendshipRequestStatus.Pending)
                return await NotFound(req, "Request not found or not pending.");

            await _friendshipRequestRepository.UpdateStatusAsync(requestId, FriendshipRequestStatus.Denied);

            // Return DTO with tags
            var requester = await _userRepository.GetByIdAsync(request.RequesterId);
            var receiver = await _userRepository.GetByIdAsync(request.ReceiverId);
            var dto = new FriendshipRequestStatusDto
            {
                RequestId = request.Id,
                RequesterTag = ToUserTag(requester),
                ReceiverTag = ToUserTag(receiver),
                Status = FriendshipRequestStatus.Denied.ToString(),
                CreatedAt = request.CreatedAt
            };

            var response = req.CreateResponse(System.Net.HttpStatusCode.OK);
            await response.WriteAsJsonAsync(dto);
            return response;
        }

        [Function("BatchAcceptFriendshipRequests")]
        public async Task<HttpResponseData> BatchAcceptFriendshipRequests(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = "friendshiprequests/batch/accept")] HttpRequestData req)
        {
            var logger = req.FunctionContext.GetLogger("BatchAcceptFriendshipRequests");
            try
            {
                var ids = await req.ReadFromJsonAsync<List<int>>();
                if (ids == null || ids.Count == 0)
                    return await BadRequest(req, "Request list must not be empty.");

                var users = (await _userRepository.GetAllAsync()).ToDictionary(u => u.U_Id);
                var results = new List<BatchResultDto>();
                foreach (var id in ids)
                {
                    try
                    {
                        var request = await _friendshipRequestRepository.GetByIdAsync(id);
                        if (request != null && request.Status == FriendshipRequestStatus.Pending)
                        {
                            var existing = await _friendshipRepository.GetByIdsAsync(request.RequesterId, request.ReceiverId);
                            if (existing == null)
                            {
                                var friendship = new Friendship
                                {
                                    User1_Id = request.RequesterId,
                                    User2_Id = request.ReceiverId,
                                    CreatedAt = DateTime.UtcNow,
                                    InitiatorId = request.RequesterId
                                };
                                await _friendshipRepository.AddAsync(friendship);
                            }
                            await _friendshipRequestRepository.UpdateStatusAsync(id, FriendshipRequestStatus.Accepted);
                            results.Add(new BatchResultDto
                            {
                                RequestId = id,
                                Status = "Accepted",
                                RequesterTag = ToUserTag(users.GetValueOrDefault(request.RequesterId)),
                                ReceiverTag = ToUserTag(users.GetValueOrDefault(request.ReceiverId))
                            });
                        }
                        else
                        {
                            results.Add(new BatchResultDto { RequestId = id, Status = "Skipped" });
                        }
                    }
                    catch (Exception ex)
                    {
                        results.Add(new BatchResultDto { RequestId = id, Status = "Error", ErrorMessage = ex.Message });
                    }
                }
                var response = req.CreateResponse(System.Net.HttpStatusCode.OK);
                await response.WriteAsJsonAsync(results);
                return response;
            }
            catch (Exception ex)
            {
                var response = req.CreateResponse(System.Net.HttpStatusCode.InternalServerError);
                await response.WriteStringAsync("Internal server error.");
                return response;
            }
        }

        [Function("BatchDenyFriendshipRequests")]
        public async Task<HttpResponseData> BatchDenyFriendshipRequests(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = "friendshiprequests/batch/deny")] HttpRequestData req)
        {
            var logger = req.FunctionContext.GetLogger("BatchDenyFriendshipRequests");
            try
            {
                var ids = await req.ReadFromJsonAsync<List<int>>();
                if (ids == null || ids.Count == 0)
                    return await BadRequest(req, "Request list must not be empty.");

                var users = (await _userRepository.GetAllAsync()).ToDictionary(u => u.U_Id);
                var results = new List<BatchResultDto>();
                foreach (var id in ids)
                {
                    try
                    {
                        var request = await _friendshipRequestRepository.GetByIdAsync(id);
                        if (request != null && request.Status == FriendshipRequestStatus.Pending)
                        {
                            await _friendshipRequestRepository.UpdateStatusAsync(id, FriendshipRequestStatus.Denied);
                            results.Add(new BatchResultDto
                            {
                                RequestId = id,
                                Status = "Denied",
                                RequesterTag = ToUserTag(users.GetValueOrDefault(request.RequesterId)),
                                ReceiverTag = ToUserTag(users.GetValueOrDefault(request.ReceiverId))
                            });
                        }
                        else
                        {
                            results.Add(new BatchResultDto { RequestId = id, Status = "Skipped" });
                        }
                    }
                    catch (Exception ex)
                    {
                        results.Add(new BatchResultDto { RequestId = id, Status = "Error", ErrorMessage = ex.Message });
                    }
                }
                var response = req.CreateResponse(System.Net.HttpStatusCode.OK);
                await response.WriteAsJsonAsync(results);
                return response;
            }
            catch (Exception ex)
            {
                var response = req.CreateResponse(System.Net.HttpStatusCode.InternalServerError);
                await response.WriteStringAsync("Internal server error.");
                return response;
            }
        }

        private class FriendDto
        {
            public string FriendTag { get; set; }
            public string FriendName { get; set; }
            public DateTime FriendshipDate { get; set; }
            public string InitiatorTag { get; set; }
        }

        private class AddFriendshipRequest
        {
            public string UserTag { get; set; }
            public string FriendTag { get; set; }
        }

        private class FriendshipRequestDto
        {
            public string RequesterTag { get; set; }
            public string ReceiverTag { get; set; }
        }

        private class FriendshipRequestStatusDto
        {
            public int RequestId { get; set; }
            public string RequesterTag { get; set; }
            public string ReceiverTag { get; set; }
            public string Status { get; set; }
            public DateTime CreatedAt { get; set; }
        }

        private class BatchResultDto
        {
            public int RequestId { get; set; }
            public string Status { get; set; }
            public string ErrorMessage { get; set; }
            public string RequesterTag { get; set; }
            public string ReceiverTag { get; set; }
        }

        private async Task<HttpResponseData> BadRequest(HttpRequestData req, string msg)
        {
            var resp = req.CreateResponse(System.Net.HttpStatusCode.BadRequest);
            await resp.WriteStringAsync(msg);
            return resp;
        }

        private async Task<HttpResponseData> Conflict(HttpRequestData req, string msg)
        {
            var resp = req.CreateResponse(System.Net.HttpStatusCode.Conflict);
            await resp.WriteStringAsync(msg);
            return resp;
        }

        private async Task<HttpResponseData> NotFound(HttpRequestData req, string msg)
        {
            var resp = req.CreateResponse(System.Net.HttpStatusCode.NotFound);
            await resp.WriteStringAsync(msg);
            return resp;
        }

        private async Task<HttpResponseData> Ok(HttpRequestData req, string msg)
        {
            var resp = req.CreateResponse(System.Net.HttpStatusCode.OK);
            await resp.WriteStringAsync(msg);
            return resp;
        }
    }
}
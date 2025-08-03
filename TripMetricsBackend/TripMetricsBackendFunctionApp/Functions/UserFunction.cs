using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;

using System.Net;
using System.Text.Json;

using TripMetricsBackendFunctionApp.Models;
using TripMetricsBackendFunctionApp.Interfaces;

namespace TripMetricsBackendFunctionApp.Functions
{
    public class UserFunction
    {
        private readonly IUserRepository _userRepository;
        private readonly IUserAchievementRepository _userAchievementRepository;

        public UserFunction(IUserRepository userRepository, IUserAchievementRepository userAchievementRepository)
        {
            _userRepository = userRepository;
            _userAchievementRepository = userAchievementRepository;
        }

        [Function("AddUser")]
        public async Task<HttpResponseData> AddUser(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = "users")] HttpRequestData req,
            FunctionContext executionContext)
        {
            _ = executionContext.GetLogger("AddUser");
            var requestBody = await req.ReadAsStringAsync();
            if (string.IsNullOrWhiteSpace(requestBody))
            {
                var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                await badResponse.WriteStringAsync("Request body is empty.");
                return badResponse;
            }
            var data = JsonSerializer.Deserialize<AddUserRequest>(requestBody, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (data == null || string.IsNullOrWhiteSpace(data.U_Id) || string.IsNullOrWhiteSpace(data.Name))
            {
                var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                await badResponse.WriteStringAsync("Invalid user data. U_Id and Name are required.");
                return badResponse;
            }

            var user = new User
            {
                U_Id = data.U_Id,
                Name = data.Name
            };

            await _userRepository.AddAsync(user);

            await _userAchievementRepository.CheckAndCreateUserAchievementsAsync(user.U_Id);

            var response = req.CreateResponse(HttpStatusCode.Created);
            var userDto = new UserDto
            {
                U_Id = user.U_Id,
                Name = user.Name
            };
            await response.WriteAsJsonAsync(userDto);
            return response;
        }

        [Function("EditUserName")]
        public async Task<HttpResponseData> EditUserName(
            [HttpTrigger(AuthorizationLevel.Function, "put", Route = "users/{id}/name")] HttpRequestData req,
            string id,
            FunctionContext executionContext)
        {
            var logger = executionContext.GetLogger("EditUserName");
            var requestBody = await req.ReadAsStringAsync();
            if (string.IsNullOrWhiteSpace(requestBody))
            {
                var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                await badResponse.WriteStringAsync("Request body is empty.");
                return badResponse;
            }
            var data = JsonSerializer.Deserialize<EditUserNameRequest>(requestBody, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (data == null || string.IsNullOrWhiteSpace(data.Name))
            {
                var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                await badResponse.WriteStringAsync("Invalid name.");
                return badResponse;
            }

            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
            {
                var notFound = req.CreateResponse(HttpStatusCode.NotFound);
                await notFound.WriteStringAsync("User not found.");
                return notFound;
            }

            user.Name = data.Name;
            await _userRepository.UpdateAsync(user);

            var response = req.CreateResponse(HttpStatusCode.OK);
            var userDto = new UserDto
            {
                U_Id = user.U_Id,
                Name = user.Name
            };
            await response.WriteAsJsonAsync(userDto);
            return response;
        }

        [Function("PseudoDeleteUser")]
        public async Task<HttpResponseData> PseudoDeleteUser(
            [HttpTrigger(AuthorizationLevel.Function, "delete", Route = "users/{id}")] HttpRequestData req,
            string id,
            FunctionContext executionContext)
        {
            var logger = executionContext.GetLogger("PseudoDeleteUser");
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
            {
                var notFound = req.CreateResponse(HttpStatusCode.NotFound);
                await notFound.WriteStringAsync("User not found.");
                return notFound;
            }

            // Pseudo-delete: anonymize the user's name
            user.Name = $"deleted_user_{user.U_Id}";
            await _userRepository.UpdateAsync(user);

            var response = req.CreateResponse(HttpStatusCode.OK);
            await response.WriteStringAsync("User pseudo-deleted.");
            return response;
        }

        [Function("CheckOrCreateUser")]
        public async Task<HttpResponseData> CheckOrCreateUser(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = "users/check-or-create")] HttpRequestData req,
            FunctionContext executionContext)
        {
            _ = executionContext.GetLogger("CheckOrCreateUser");
            var requestBody = await req.ReadAsStringAsync();
            if (string.IsNullOrWhiteSpace(requestBody))
            {
                var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                await badResponse.WriteStringAsync("Request body is empty.");
                return badResponse;
            }
            var data = JsonSerializer.Deserialize<AddUserRequest>(requestBody, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (data == null || string.IsNullOrWhiteSpace(data.U_Id) || string.IsNullOrWhiteSpace(data.Name))
            {
                var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                await badResponse.WriteStringAsync("Invalid user data. U_Id and Name are required.");
                return badResponse;
            }

            var existingUser = await _userRepository.GetByIdAsync(data.U_Id);

            if (existingUser != null && string.Equals(existingUser.Name, data.Name, StringComparison.OrdinalIgnoreCase))
            {
                var conflictResponse = req.CreateResponse(HttpStatusCode.Conflict);
                await conflictResponse.WriteStringAsync("User already exists.");
                return conflictResponse;
            }

            if (existingUser == null)
            {
                var newUser = new User
                {
                    U_Id = data.U_Id,
                    Name = data.Name
                };
                await _userRepository.AddAsync(newUser);

                await _userAchievementRepository.CheckAndCreateUserAchievementsAsync(data.U_Id);

                var createdResponse = req.CreateResponse(HttpStatusCode.Created);
                var userDto = new UserDto
                {
                    U_Id = newUser.U_Id,
                    Name = newUser.Name
                };
                await createdResponse.WriteAsJsonAsync(userDto);
                return createdResponse;
            }
            else
            {
                var mismatchResponse = req.CreateResponse(HttpStatusCode.Conflict);
                await mismatchResponse.WriteStringAsync("User ID exists with a different name.");
                return mismatchResponse;
            }
        }

        [Function("GetAllUsers")] 
        public async Task<HttpResponseData> GetAllUsers(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = "users")] HttpRequestData req)
        {
            var users = await _userRepository.GetAllAsync();
            var response = req.CreateResponse(HttpStatusCode.OK);
            await response.WriteAsJsonAsync(users);
            return response;
        }

        [Function("GetUserById")]
        public async Task<HttpResponseData> GetUserById(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = "users/{id}")] HttpRequestData req,
                string id, FunctionContext executionContext)
        {
            _ = executionContext.GetLogger("GetUserById");

            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
            {
                var notFound = req.CreateResponse(HttpStatusCode.NotFound);
                await notFound.WriteStringAsync("User not found.");
                return notFound;
            }

            var response = req.CreateResponse(HttpStatusCode.OK);
            var userDto = new UserDto
            {
                U_Id = user.U_Id,
                Name = user.Name
            };
            await response.WriteAsJsonAsync(userDto);
            return response;
        }

        [Function("SetUserOnlineStatus")]
        public async Task<HttpResponseData> SetUserOnlineStatus(
            [HttpTrigger(AuthorizationLevel.Function, "put", Route = "users/{id}/online")] HttpRequestData req,
            string id)
        {
            var requestBody = await req.ReadAsStringAsync();
            var data = JsonSerializer.Deserialize<SetOnlineStatusRequest>(requestBody, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (data == null)
            {
                var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                await badResponse.WriteStringAsync("Invalid request body.");
                return badResponse;
            }

            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
            {
                var notFound = req.CreateResponse(HttpStatusCode.NotFound);
                await notFound.WriteStringAsync("User not found.");
                return notFound;
            }

            await _userRepository.SetOnlineStatusAsync(id, data.IsOnline);

            var response = req.CreateResponse(HttpStatusCode.OK);
            await response.WriteStringAsync("User online status updated.");
            return response;
        }

        [Function("GetOnlineUserCount")]
        public async Task<HttpResponseData> GetOnlineUserCount(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = "users/online/count")] HttpRequestData req)
        {
            int count = await _userRepository.GetOnlineUserCountAsync();
            var response = req.CreateResponse(HttpStatusCode.OK);
            await response.WriteAsJsonAsync(new { OnlineUserCount = count });
            return response;
        }

        private class AddUserRequest
        {
            public string U_Id { get; set; }
            public string Name { get; set; }
        }

        private class EditUserNameRequest
        {
            public string Name { get; set; }
        }

        private class UserDto
        {
            public string U_Id { get; set; }
            public string Name { get; set; }
        }

        private class SetOnlineStatusRequest
        {
            public bool IsOnline { get; set; }
        }
    }
}
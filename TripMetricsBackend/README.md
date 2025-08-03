# TripMetricsFunctionApp

A backend service for managing users, driver logbooks, achievements, friendships, and categories, built with .NET 9 and Azure Functions.

---

## Features

- **User Management:** Create, update, pseudo-delete, and manage friendships and friendship requests between users.
- **Driver Logbooks:** Add and retrieve driver logbooks with GPS data, including top speed.
- **Achievements:** Periodically checks and updates user achievements based on driving activity, including recurring achievements.
- **Categories:** Organize achievements into categories.
- **Achievement Locking:** Expired or completed user achievements are now locked and cannot be updated further.

---

## Data Models

### User

- `U_Id` (string): Unique user identifier.
- `Name` (string): User's name.
- `IsOnline` (bool): Whether the user is currently online.

> **Note:**  
> The API does **not** return navigation properties (`DriverLogbooks`, `UserAchievements`, `FriendshipsAsUser1`, `FriendshipsAsUser2`) in user GET responses. Only `U_Id`, `Name`, and `IsOnline` are returned.

### DriverLogbook

- `DL_Id` (int): Logbook entry ID.
- `U_Id` (string): Associated user ID.
- `DistanceKm` (double): Distance covered.
- `Start_Date_Time` (DateTime): Start timestamp of the trip.
- `End_Date_Time` (DateTime): End timestamp of the trip.
- `TopSpeedKmH` (double): Top speed reached during the trip.
- `GPSPositions` (collection): GPS positions for the trip.

> **Note:**  
> The API does **not** return the `User` navigation property in logbook GET responses. Only the above fields are included.

### GPSPosition

- `G_Id` (int): GPS position ID.
- `DL_Id` (int): Associated logbook ID.
- `Date_Time` (DateTime): Timestamp of the GPS position.
- `GPS_Coordinates` (string): GPS coordinates.

> **Note:**  
> The API does **not** return the `DriverLogbook` navigation property in GPS position GET responses.

### Achievement

- `A_Id` (int): Achievement ID.
- `Name` (string): Achievement name.
- `Description` (string): Achievement description.
- `AchievementStartDate` (DateOnly): When the achievement becomes available.
- `AchievementExpirationDate` (DateOnly): When the achievement expires.
- `Category_Id` (int): Associated category ID.

> **Note:**  
> The API does **not** return the `Category` or `UserAchievements` navigation properties in achievement GET responses.

### UserAchievement

- `U_Id` (string): User ID (composite key).
- `A_Id` (int): Achievement ID (composite key).
- `AchievementPercentage` (double): Progress towards the achievement.
- `IsDone` (bool): True if the achievement is completed (100% progress).
- `IsLocked` (bool): True if the achievement is locked (cannot be updated, either because it is completed or expired).

> **Note:**  
> The API does **not** return the `User` or `Achievement` navigation properties in user achievement GET responses.  
> The `/api/userachievements/{U_Id}` endpoint returns a DTO:
> ```json
> [
>   {
>     "AchievementId": 1,
>     "AchievementName": "string",
>     "AchievementDescription": "string",
>     "AchievementPercentage": 0.0,
>     "CategoryId": 1,
>     "CategoryDescription": "string",
>     "IsDone": false,
>     "IsLocked": false
>   }
> ]
> ```

### Category

- `C_Id` (int): Category ID.
- `Description` (string): Category description.

> **Note:**  
> The API does **not** return the `Achievements` navigation property in category GET responses.

### RecurringAchievement

- `Id` (int): Primary key.
- `Achievement_Id` (int): Foreign key to the associated achievement.
- `StartDate` (DateOnly): The date when the recurring achievement schedule starts.
- `EndDate` (DateOnly): The date when the recurring achievement schedule ends.
- `Recurrence` (enum): How often the achievement should be created (`Daily`, `Weekly`, `Monthly`, `Yearly`).
- `NextOccurrence` (DateOnly): The next scheduled creation date.

> **Note:**  
> The API does **not** return the `Achievement` navigation property in recurring achievement GET responses.

### FriendshipRequest

- `Id` (int): Unique request identifier.
- `RequesterId` (string): User ID of the sender.
- `ReceiverId` (string): User ID of the receiver.
- `Status` (string): `"Pending"`, `"Accepted"`, or `"Denied"`.
- `CreatedAt` (DateTime): When the request was created.

### Friendship

- `User1_Id` (string): First user ID (composite key).
- `User2_Id` (string): Second user ID (composite key).
- `CreatedAt` (DateTime): Date the friendship was established.
- `InitiatorId` (string): User ID of the user who initiated the friendship.

> **Note:**  
> The API does **not** return the `User1` or `User2` navigation properties in friendship GET responses. Only DTOs are returned.

---

## API Endpoints

Base URLs:
- Dev: `dev-url`
- Prod: `prod-url`
- Function Code dev: `?code=dev`
- Function Code prod: `?code=prod`


### 🧍 User Endpoints

| Endpoint                              | Method | Description                                                                 | Request Body Example |
|----------------------------------------|--------|-----------------------------------------------------------------------------|----------------------|
| `/api/users`                          | GET    | Get all users (returns `U_Id`, `Name`, and `IsOnline`)                      | _No body_            |
| `/api/users/{id}`                     | GET    | Get user by Id (returns `U_Id`, `Name`, and `IsOnline`)                     | _No body_            |
| `/api/users`                          | POST   | Create a new user with provided ID and name                                 | `{ "U_Id": "string", "Name": "string" }` |
| `/api/users/check-or-create`           | POST   | Check if user exists; create if not                                         | `{ "U_Id": "string", "Name": "string" }` |
| `/api/users/{id}/name`                | PUT    | Update the name of the specified user                                       | `{ "Name": "string" }` |
| `/api/users/{id}`                     | DELETE | Anonymize (pseudo-delete) the user                                          | _No body_            |
| `/api/users/{id}/online`              | PUT    | Set the user's online status                                                | `{ "IsOnline": true }` or `{ "IsOnline": false }` |
| `/api/users/online/count`             | GET    | Get the count of users currently online                                     | _No body_            |

**Notes:**
- `IsOnline` is a boolean property indicating if the user is currently online.
- The `SetUserOnlineStatus` endpoint allows updating a user's online status.
- The `GetOnlineUserCount` endpoint returns the number of users with `IsOnline = true`.
- All user GET endpoints now include the `IsOnline` property in their responses.

---

### 🚗 Driver Logbook Endpoints

| Endpoint                                   | Method | Description                                                                 | Request Body Example |
|--------------------------------------------|--------|-----------------------------------------------------------------------------|----------------------|
| `/api/driverlogbooks`                      | POST   | Add a new logbook entry with GPS data and top speed                         | `{ "U_Id": "string", "Start_Date_Time": "2024-01-01T00:00:00Z", "End_Date_Time": "2024-01-01T00:00:00Z", "DistanceKm": 0.0, "TopSpeedKmH": 120.5, "GPSPositions": [ { "Date_Time": "2024-01-01T00:00:00Z", "GPS_Coordinates": "string" } ] }` |
| `/api/driverlogbooks/user/{U_Id}`          | GET    | Retrieve all logbooks for a specific user, **including all GPS positions for each logbook** | _No body_            |
| `/api/gpspositions/user/{U_Id}`            | GET    | Get a flat list of all GPS positions for all logbooks of a user             | _No body_            |

**Notes:**
- `/api/driverlogbooks/user/{U_Id}` now returns each logbook with its associated GPS positions.
- `/api/gpspositions/user/{U_Id}` returns a flat list of all GPS positions for the user.
- Duplicate logbooks (same user, date, and identical GPS sequence) are blocked with `409 Conflict`.
- All GPS positions must have valid coordinates.

---

### 🏆 Achievements (Timer & Manual Triggered)

| Endpoint/Trigger                                 | Method | Description                                                                                                                        | Request Body Example |
|--------------------------------------------------|--------|------------------------------------------------------------------------------------------------------------------------------------|----------------------|
| Timer Triggered (`CheckAchievementsOnceADay`)    | -      | Periodically checks and creates missing user achievements for all users and all currently active achievements, including recurring achievements. Also locks expired user achievements. | _Not HTTP-accessible_ |
| `/api/CheckUserAchievementsManually/{U_Id}`      | GET    | Manually triggers the check to create missing user achievements for a specific user and all currently active achievements. Returns the number of new records created. | _No body_            |
| `/api/CheckAchievementsManually`                 | GET    | Manually triggers the creation of recurring achievements for all users. Returns the number of new recurring achievements created.   | _No body_            |

**Notes:**
- `/api/CheckUserAchievementsManually/{U_Id}`: Checks and creates user achievements for a specific user.
- `/api/CheckAchievementsManually`: Checks and creates new recurring achievements for all users.
- **Expired user achievements are now automatically locked by the daily timer trigger.**

---

### 🧑‍🎓 User Achievement Endpoints

| Endpoint                              | Method | Description                                                                                                   | Request Body Example |
|----------------------------------------|--------|---------------------------------------------------------------------------------------------------------------|----------------------|
| `/api/userachievements/{U_Id}`         | GET    | Returns all user achievements for the specified user as a list of DTOs:<br>`AchievementId`, `AchievementName`, `AchievementDescription`, `AchievementPercentage`, `CategoryId`, `CategoryDescription`, `IsDone`, `IsLocked` | _No body_            |

---

### 🧩 Achievement & Category Endpoints

| Endpoint                                         | Method | Description                                                        | Request Body Example |
|--------------------------------------------------|--------|--------------------------------------------------------------------|----------------------|
| `/api/achievements`                              | GET    | Get all achievements                                               | _No body_            |
| `/api/categories`                                | GET    | Get all categories                                                 | _No body_            |
| `/api/achievements/category/{categoryId}`        | GET    | Get all achievements for a specific category                       | _No body_            |
| `/api/achievements`                              | POST   | Add a new achievement (category must exist)                        | `{ "Name": "string", "Description": "string", "AchievementStartDate": "2024-01-01", "AchievementExpirationDate": "2024-12-31", "CategoryDescription": "string" }` |
| `/api/categories`                                | POST   | Add a new category                                                 | `"Category description as a string"` |
| `/api/categories/{id}`                           | DELETE | Delete a category (resets related achievements' `Category_Id` = 0) | _No body_            |
| `/api/achievements/{id}`                         | DELETE | Delete an achievement                                              | _No body_            |

---

### 👥 Friendship & Friendship Request Endpoints

> **Note:**  
> If your `userTag` contains a `#` (e.g., `Name#12345`), you **must** URL-encode it as `%23` in the URL path.  
> For example, use `/api/friends/Name%2312345` instead of `/api/friends/Name#12345`.

| Endpoint                                                        | Method | Description                                                                                                 | Request Body Example |
|-----------------------------------------------------------------|--------|-------------------------------------------------------------------------------------------------------------|----------------------|
| `/api/friendships`                                              | POST   | Add a new friendship by user tag and friend tag (`Name#12345`). **(Admin/Testing only, not user flow!)**     | `{ "UserTag": "Name#12345", "FriendTag": "Name#67890" }` |
| `/api/friendships/{user1Id}/{user2Id}`                          | DELETE | Delete the friendship between two users (by user IDs)                                                       | _No body_            |
| `/api/friendships/{user1Id}/{user2Id}`                          | GET    | Get friendship details (returns DTO: friendTag, friendName, friendshipDate, initiatorTag)                   | _No body_            |
| `/api/friends/{userId}`                                         | GET    | Get a list of friends for a user (by user ID). Returns a list of DTOs: friendTag, friendName, friendshipDate, initiatorTag | _No body_            |
| `/api/friendshiprequests`                                       | POST   | Send a friendship request.                                                                                  | `{ "RequesterTag": "Name#12345", "ReceiverTag": "Name#67890" }` |
| `/api/friendshiprequests/{userId}/open`                         | GET    | Get all open (pending) friendship requests received by the user (by user ID).                               | _No body_            |
| `/api/friendshiprequests/{userId}/sent`                         | GET    | Get all friendship requests sent by the user (by user ID), with their statuses.                             | _No body_            |
| `/api/friendshiprequests/{requestId}/accept`                    | POST   | Accept a friendship request (creates a friendship if not already exists).                                   | _No body_            |
| `/api/friendshiprequests/{requestId}/deny`                      | POST   | Deny a friendship request.                                                                                  | _No body_            |
| `/api/friendshiprequests/batch/accept`                          | POST   | Accept multiple friendship requests at once.                                                                | `[1, 2, 3]` (list of request IDs) |
| `/api/friendshiprequests/batch/deny`                            | POST   | Deny multiple friendship requests at once.                                                                  | `[1, 2, 3]` (list of request IDs) |

---

### Usage and Behavior

#### **Sending a Friendship Request**
- **POST `/api/friendshiprequests`**
- Body: `{ "RequesterTag": "Name#12345", "ReceiverTag": "Name#67890" }`
- Returns: DTO with request ID, sender, receiver, status, and creation date.
- **Errors:**  
  - 400 if missing/invalid data or self-request.  
  - 404 if either user does not exist.  
  - 409 if already friends or a pending request exists.

#### **Viewing Open Requests**
- **GET `/api/friendshiprequests/{userId}/open`**
- Returns: List of pending requests where the user is the receiver.

#### **Viewing Sent Requests**
- **GET `/api/friendshiprequests/{userId}/sent`**
- Returns: List of all requests sent by the user, with their statuses (`Pending`, `Accepted`, `Denied`).

#### **Accepting or Denying Requests**
- **POST `/api/friendshiprequests/{requestId}/accept`**  
  Accepts a pending request, creates a friendship if not already present, and marks the request as accepted.
- **POST `/api/friendshiprequests/{requestId}/deny`**  
  Denies a pending request and marks it as denied.
- **Errors:**  
  - 404 if request not found or not pending.  
  - 409 if already denied.

#### **Batch Accept/Deny**
- **POST `/api/friendshiprequests/batch/accept`**  
  Accepts multiple requests by IDs.  
  Body: `[1,2,3]`
- **POST `/api/friendshiprequests/batch/deny`**  
  Denies multiple requests by IDs.  
  Body: `[1,2,3]`
- Returns: List of results per request (`Accepted`, `Denied`, `Skipped`, or `Error`).

#### **Getting Friendship Details**
- **GET `/api/friendships/{user1Id}/{user2Id}`**
- Returns: DTO with friendTag, friendName, friendshipDate, and initiatorTag.
- **Errors:**  
  - 404 if friendship not found.

#### **Getting All Friends**
- **GET `/api/friends/{userId}`**
- Returns: List of friends as DTOs (friendTag, friendName, friendshipDate, initiatorTag).

#### **Deleting a Friendship**
- **DELETE `/api/friendships/{user1Id}/{user2Id}`**
- Removes the friendship between two users.

#### **Direct Friendship Creation (Admin/Testing Only)**
- **POST `/api/friendships`**
- Body: `{ "UserTag": "Name#12345", "FriendTag": "Name#67890" }`
- **Note:** This endpoint bypasses the request/accept flow and should only be used for admin/testing.

---

## Notable Changes

- **Friendship endpoints now use user IDs in the URL** for all GET/DELETE/list operations:
  - `/api/friendships/{user1Id}/{user2Id}`
  - `/api/friends/{userId}`
  - `/api/friendshiprequests/{userId}/open`
  - `/api/friendshiprequests/{userId}/sent`
- **Friendship creation and friendship request POST endpoints** still use user tags in the request body for user lookup.
- **All logic and error handling now expect user IDs in the URL for friendship and friendship request endpoints.**
- **Backward-incompatible change:** If you previously used user tags in the URL for friendship endpoints, you must now use user IDs.

- **DriverLogbook** now includes a `TopSpeedKmH` property. The POST endpoint for logbooks requires this value.
- **Duplicate logbook detection**: The backend blocks duplicate logbooks for the same user, date, and identical GPS sequence.
- **Achievements**: Recurring achievements are now supported and created automatically based on schedule.
- **Manual achievement check**: New endpoint `/api/CheckUserAchievementsManually/{U_Id}` for on-demand achievement assignment.
- **Recurring achievements manual trigger**: New endpoint `/api/CheckAchievementsManually` for creating recurring achievements for all users.
- **API responses**: All navigation properties are excluded from API responses. Only direct fields are returned, and endpoints that return lists of objects use DTOs where appropriate.
- **New endpoint:** `/api/gpspositions/user/{U_Id}` returns all GPS positions for a user.
- **Updated endpoint:** `/api/driverlogbooks/user/{U_Id}` now includes all GPS positions for each logbook.
- **UserAchievement model** now includes `IsDone` (true if completed) and `IsLocked` (true if completed or expired).
- **Achievements are locked**: When a user achievement is completed (100%) or the achievement expires, it is locked and cannot be updated further.
- **Daily timer trigger**: Now also locks all expired user achievements automatically.
- **API responses**: User achievement DTOs now include `IsDone` and `IsLocked` fields.
- **Friendship POST endpoint updated**: Now supports adding friendships using a `friendTag` in the format `Name#12345`.
- **User model updated**: Added `IsOnline` property to indicate if a user is currently online.
- **New endpoints for user online status**: `/api/users/{id}/online` to set a user's online status and `/api/users/online/count` to get the count of users currently online.
- **Friendship Requests**: Added a new `FriendshipRequest` model and endpoints to handle sending, accepting, and denying friendship requests.
- **Friendship model updated**: Added `CreatedAt` and `InitiatorId` fields to track when the friendship was established and who initiated it.
- **New endpoints for friendship requests**: `/api/friendshiprequests` to send requests, `/api/friendshiprequests/{userId}/open` to view open requests, and `/api/friendshiprequests/{requestId}/accept` or `/api/friendshiprequests/{requestId}/deny` to manage requests.

# ChatApplication — Realtime Chat (SignalR)

A small realtime chat sample built with ASP.NET Core (Razor Pages/MVC view) and SignalR. It demonstrates broadcasting, direct messaging using a generated receiver id, and group-based messaging with alert notifications.

## Features

- Broadcast messages to all connected clients
- One-to-one direct messages using a generated receiver id
- Join / Leave groups and send group messages
- Group alert notifications
- Simple browser-based UI located at Views/Chat/Index.cshtml

## Tech stack

- .NET 8
- ASP.NET Core (Razor Pages / MVC view)
- SignalR (server hub and Microsoft SignalR client in the browser)

## Prerequisites

- .NET 8 SDK installed
- A modern web browser
- (Optional) Visual Studio 2022/2026 or Visual Studio Code

## Setup & Run

1.  Clone the repository: git clone https://github.com/PreetBodar/Realtime-Chat-Application.git
2.  Open a terminal in the project folder and restore dependencies: dotnet restore
3.  Run the application: dotnet run
4.  Open a browser and navigate to the chat UI (for example): https://localhost:5001/Chat/Index

    Note: If running from Visual Studio, open the solution and run using IIS Express or the project profile.

## Server: ChatHub (Hubs/ChatHub.cs)

The SignalR hub exposes the following server-side methods that the client can invoke:

- GetRecieverId(connectionId) — get the receiver id associated with a connection
- SendMessageToAllUsers(username, message) — broadcast message to other clients
- SendMessageToUser(username, message, userId) — direct message to a user identified by receiver id
- JoinGroup(groupName) / LeaveGroup(groupName) — manage group membership for the current connection
- SendMessageToGroup(username, message, groupName) — message to other group members
- SendAlertToGroup(message, groupName) — send alert to other group members

The hub sends events to clients using these event names:

- "SignalREvent" (message, username, senderId) — direct message
- "SignalREventByGroup" (message, username, groupName, senderId) — group or broadcast messages
- "SignalREventAlert" (message) — group alerts

## Client: Views/Chat/Index.cshtml

The client UI uses the Microsoft SignalR browser client (loaded from CDN in the sample) and connects to the hub at `/chathub`. It includes controls for entering a username, sending broadcast messages, direct messages by receiver id, joining/leaving groups, and sending group messages.

Key element IDs used by the script:

- usernameInput, messageInput, sendToAllBtn
- userIdInput, PersonalMessageInput, sendToUserBtn
- groupInput, joinGroupBtn, leaveGroupBtn, groupDropDown, groupList
- GroupMessageInput, sendToGroupBtn
- chatList, RecieverIdDisplay

## Configuring the hub endpoint

Make sure the hub is registered and mapped in Program.cs (example):

```csharp
builder.Services.AddSignalR();
// ...
app.MapHub<ChatApplication.Hubs.ChatHub>("/chathub");
```

## License

This project does not include a license file. Add an appropriate license if you plan to publish the repository.
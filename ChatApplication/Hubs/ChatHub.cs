
using Microsoft.AspNetCore.SignalR;

namespace ChatApplication.Hubs
{
    public class ChatHub : Hub
    {
        private static Dictionary<string, string> _userIdList = new Dictionary<string, string>();
        public override Task OnConnectedAsync()
        {
            Random random = new Random();
            string recieverId = random.Next(100000000,int.MaxValue).ToString();
            _userIdList.Add(Context.ConnectionId, recieverId);
            return base.OnConnectedAsync(); 
        }

        public override Task OnDisconnectedAsync(Exception? exception)
        {
            _userIdList.Remove(Context.ConnectionId);
            return base.OnDisconnectedAsync(exception);
        }

        /// <summary>
        /// Get Reciever Id
        /// </summary>
        /// <param name="connectionId"></param>
        /// <returns></returns>
        public string GetRecieverId(string connectionId)
        {
            if(_userIdList.TryGetValue(connectionId,out string? recieverId))
            {
                return recieverId;
            }
            return "not Found";
        }

        /// <summary>
        /// Send message to All users
        /// </summary>
        /// <param name="username"></param>
        /// <param name="message"></param>
        public async Task SendMessageToAllUsers(string username, string message)
        { 
            await Clients.Others.SendAsync(
                "SignalREventByGroup",
                message,
                username,
                "All",
                _userIdList[Context.ConnectionId]);
        }

        /// <summary>
        /// Send Message to one user
        /// </summary>
        /// <param name="username"></param>
        /// <param name="message"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<bool> SendMessageToUser(string username, string message, string userId)
        {
            string reciever = _userIdList.FirstOrDefault(item => item.Value == userId).Key;
            if (reciever != null)
            {
                await Clients.Client(reciever).SendAsync(
                    "SignalREvent", 
                    message, 
                    username,
                    _userIdList[Context.ConnectionId]
                    );
                return true;
            }
            return false;
        }

        /// <summary>
        /// join in group
        /// </summary>
        /// <param name="groupName"></param>
        public async Task JoinGroup(string groupName)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, groupName);
        }

        /// <summary>
        /// Leave group
        /// </summary>
        /// <param name="groupName"></param>
        public async Task LeaveGroup(string groupName)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupName);
        }

        /// <summary>
        /// Send Message to group
        /// </summary>
        /// <param name="username"></param>
        /// <param name="message"></param>
        /// <param name="groupName"></param>
        public async Task SendMessageToGroup(string username, string message, string groupName)
        {
            await Clients.OthersInGroup(groupName).SendAsync(
                "SignalREventByGroup",
                message,
                string.IsNullOrEmpty(username) ? _userIdList[Context.ConnectionId] : username, 
                groupName,
                _userIdList[Context.ConnectionId]);
        }

        /// <summary>
        /// Send Alert message to group
        /// </summary>
        /// <param name="message"></param>
        /// <param name="groupName"></param>
        public async Task SendAlertToGroup(string message, string groupName)
        {
            await Clients.OthersInGroup(groupName).SendAsync("SignalREventAlert", message);
        }
    }
}

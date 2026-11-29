using System.Collections.Concurrent;
using Newtonsoft.Json;
using Microsoft.AspNetCore.SignalR;

namespace PlateformeKaypic.Hubs
{
    public class WebRTCHub : Hub
    {
        private static RoomManager roomManager = new RoomManager();

        public override Task OnDisconnectedAsync(Exception exception)
        {
            roomManager.DeleteRoom(Context.ConnectionId);
            _ = NotifyRoomInfoAsync(false);
            return base.OnDisconnectedAsync(exception);
        }

        public async Task CreateRoom(string name)
        {
            var roomInfo = roomManager.CreateRoom(Context.ConnectionId, name);
            await Groups.AddToGroupAsync(Context.ConnectionId, roomInfo.RoomId);
            await Clients.Caller.SendAsync("created", roomInfo.RoomId);
            await NotifyRoomInfoAsync(false);
        }

        public async Task Join(string roomId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, roomId);
            await Clients.Caller.SendAsync("joined", roomId);
            await Clients.Group(roomId).SendAsync("ready");
        }

        public async Task LeaveRoom(string roomId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, roomId);
            await Clients.Group(roomId).SendAsync("bye");
        }

        public async Task GetRoomInfo()
        {
            await NotifyRoomInfoAsync(true);
        }

        public async Task SendMessage(string roomId, object message)
        {
            await Clients.OthersInGroup(roomId).SendAsync("message", message);
        }

        private async Task NotifyRoomInfoAsync(bool onlyCaller)
        {
            var list = roomManager.GetAllRoomInfo().Select(r => new
            {
                r.RoomId,
                r.Name,
                Button = "<button class='btn-join'>Join</button>"

            });

            var data = JsonConvert.SerializeObject(list);

            if (onlyCaller)
                await Clients.Caller.SendAsync("updateRoom", data);
            else
                await Clients.All.SendAsync("updateRoom", data);
        }
    }

    public class RoomManager
    {
        private int nextRoomId = 1;
        private ConcurrentDictionary<int, RoomInfo> rooms = new();

        public RoomInfo CreateRoom(string connectionId, string name)
        {
            var room = new RoomInfo
            {
                RoomId = nextRoomId.ToString(),
                Name = name,
                HostConnectionId = connectionId
            };
            rooms[nextRoomId++] = room;
            return room;
        }

        public void DeleteRoom(string connectionId)
        {
            var room = rooms.FirstOrDefault(r => r.Value.HostConnectionId == connectionId);
            if (!room.Equals(default(KeyValuePair<int, RoomInfo>)))
                rooms.TryRemove(room.Key, out _);
        }

        public List<RoomInfo> GetAllRoomInfo() => rooms.Values.ToList();
    }

    public class RoomInfo
    {
        public string RoomId { get; set; }
        public string Name { get; set; }
        public string HostConnectionId { get; set; }
    }
}

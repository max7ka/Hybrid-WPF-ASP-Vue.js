using Microsoft.AspNetCore.SignalR;

namespace ServerAspnet
{
    public class ClockHub : Hub
    {
        public override async Task OnConnectedAsync()
        {
            await SendTime();
        }

        private async Task SendTime()
        {
            while (true)
            {
                await Clients.All.SendAsync("ReceiveTime", DateTime.Now.ToString("HH:mm:ss"));
                await Task.Delay(1000);
            }
        }
    }
}

using Akka.Actor;
using Microsoft.AspNetCore.SignalR;
using StateTrendWatcher.Infrastructure;

namespace StateTrendWatcher.Communication
{
    public class CommunicationActor : ReceiveActor
    {
        private readonly IHubContext<DashboardHub> _hubContext;
        private readonly IServiceScope _scope;

        public CommunicationActor(IServiceProvider sp)
        {
            _scope = sp.CreateScope();
            _hubContext = sp.GetService<IHubContext<DashboardHub>>();

            Receive<string>(message =>
            {
                Console.WriteLine($"Received message: {message}");
                _hubContext.Clients.All.SendAsync("AveTrend", message);
            });
        }
    }
}

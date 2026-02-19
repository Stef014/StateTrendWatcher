using Akka.Actor;
using Microsoft.AspNetCore.SignalR;
using StateTrendWatcher.Communication;
using StateTrendWatcher.Infrastructure;

namespace StateTrendWatcher.Feedback;
public class FeedbackActorProvider
{
    private IActorRef feedbackActorInstance { get; set; }

    public FeedbackActorProvider(ActorSystem actorSystem, CommunicationActorProvider provider, IHubContext<DashboardHub> hubContext)
    {
        var communicationActor = provider.GetCommunicationActor();
        feedbackActorInstance = actorSystem.ActorOf(Props.Create<FeedbackActor>(communicationActor), "feedbackActor");
    }

    public IActorRef GetFeedbackActor()
    {
        return feedbackActorInstance;
    }
}

using Akka.Actor;

namespace StateTrendWatcher.Communication
{
    public class CommunicationActorProvider
    {
        private IActorRef communicationActorInstance { get; set; }

        public CommunicationActorProvider(ActorSystem actorSystem, IServiceProvider sp)
        {
            communicationActorInstance = actorSystem.ActorOf(Props.Create<CommunicationActor>(sp), "communicationActor");
        }

        public IActorRef GetCommunicationActor()
        {
            return communicationActorInstance;
        }
    }
}

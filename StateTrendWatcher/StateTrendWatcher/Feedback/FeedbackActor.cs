using Akka.Actor;
using Microsoft.AspNetCore.SignalR;
using StateTrendWatcher.Feedback.Models;
using StateTrendWatcher.Infrastructure;

namespace StateTrendWatcher.Feedback;

public class FeedbackActor : ReceiveActor
{
    IActorRef CommunicationActorRef { get; set; }
    private IList<FeedbackPoint> _feedbackPoints { get; set; }

    public FeedbackActor(IActorRef communicationActor)
    {
        this.CommunicationActorRef = communicationActor;
        _feedbackPoints = new List<FeedbackPoint>();
        
        Receive<FeedbackPoint>(point =>
        {
            _feedbackPoints.Add(point);
            Console.WriteLine($"Received feedback point: x={point.x}, y={point.y}");

            if (_feedbackPoints.Average(p => p.x) > _feedbackPoints.Average(p => p.y))
            {
                this.CommunicationActorRef.Tell("Bad");
            }

            if (_feedbackPoints.Average(p => p.x) < _feedbackPoints.Average(p => p.y))
            {
                this.CommunicationActorRef.Tell("Good");
            }

            if (_feedbackPoints.Average(p => p.x) == _feedbackPoints.Average(p => p.y))
            {
                this.CommunicationActorRef.Tell("Ave");
            }
        });
    }
}

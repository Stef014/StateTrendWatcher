using Akka.Actor;
using Microsoft.AspNetCore.Mvc;
using StateTrendWatcher.Feedback.Dtos;
using StateTrendWatcher.Feedback.Models;

namespace StateTrendWatcher.Feedback;
public class SubmitFeedback
{
    private IActorRef feedbackActor { get; set; }

    public SubmitFeedback(FeedbackActorProvider provider)
    {
        feedbackActor = provider.GetFeedbackActor();
    }

    public async Task Execute(FeedbackDto feedbackPointDto)
    {

        var feedbackPoint = new FeedbackPoint
        {
            x = feedbackPointDto.x,
            y = feedbackPointDto.y
        };
        
        this.feedbackActor.Tell(feedbackPoint);
    }
}

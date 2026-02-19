using Microsoft.AspNetCore.Mvc;
using StateTrendWatcher.Feedback;
using StateTrendWatcher.Feedback.Dtos;
using StateTrendWatcher.Feedback.Models;

namespace StateTrendWatcher.Controllers;

[Route("api/[controller]")]
[ApiController]
public class FeedbackStateController : ControllerBase
{
    private SubmitFeedback submitFeedback { get; }

    public FeedbackStateController(SubmitFeedback submitFeedback)
    {
        this.submitFeedback = submitFeedback;
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] FeedbackDto feedbackPointDto)
    {
        if (feedbackPointDto == null)
        {
            return BadRequest("Feedback point cannot be null.");
        }

        await submitFeedback.Execute(feedbackPointDto);
        return Ok("Feedback submitted successfully.");
    }
}

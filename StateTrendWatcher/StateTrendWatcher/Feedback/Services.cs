using StateTrendWatcher.Communication;

namespace StateTrendWatcher.Feedback;

public static class Services
{
    public static void AddFeedbackServices(this IServiceCollection services)
    {
        services.AddSingleton<CommunicationActorProvider>();
        services.AddSingleton<FeedbackActorProvider>();
        services.AddSingleton<SubmitFeedback>();
    }
}
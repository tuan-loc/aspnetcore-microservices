using Contracts.ScheduledJobService;

namespace Hangfire.API.Services.Interfaces
{
    public interface IBackgroundJobService
    {
        IScheduledJobService ScheduledJobService { get; }
        string? SendEmailContent(string email, string subject, string emailContent, DateTimeOffset enqueueAt);
    }
}

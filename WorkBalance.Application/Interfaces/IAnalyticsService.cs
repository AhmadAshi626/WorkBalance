using WorkBalance.Application.DTOs;

namespace WorkBalance.Application.Interfaces;

public interface IAnalyticsService
{
    Task<AnalyticsDto> GetAnalyticsAsync();
}

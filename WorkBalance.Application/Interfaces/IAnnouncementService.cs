using WorkBalance.Application.DTOs;

namespace WorkBalance.Application.Interfaces;

public interface IAnnouncementService
{
    Task<AnnouncementDto> CreateAnnouncementAsync(CreateAnnouncementDto dto, int adminId);
    Task<List<AnnouncementDto>> GetAnnouncementsForLeaderAsync(int leaderId);
    Task<List<AnnouncementDto>> GetAllAnnouncementsAsync();
    Task MarkAsReadAsync(int id);
}
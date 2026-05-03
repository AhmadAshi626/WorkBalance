using Microsoft.EntityFrameworkCore;
using WorkBalance.Application.DTOs;
using WorkBalance.Application.Interfaces;
using WorkBalance.Domain.Entities;
using WorkBalance.Infrastructure.Persistence;

namespace WorkBalance.Infrastructure.Repositories;

public class AnnouncementService : IAnnouncementService
{
    private readonly AppDbContext _context;
    private readonly INotificationService _notificationService;

    public AnnouncementService(AppDbContext context, INotificationService notificationService)
    {
        _context = context;
        _notificationService = notificationService;
    }

    public async Task<AnnouncementDto> CreateAnnouncementAsync(CreateAnnouncementDto dto, int adminId)
    {
        var admin = await _context.Users.FindAsync(adminId);
        var leader = await _context.Users.FindAsync(dto.TargetLeaderId);

        var announcement = new Announcement
        {
            Title = dto.Title,
            Message = dto.Message,
            SentByAdminId = adminId,
            TargetLeaderId = dto.TargetLeaderId
        };

        _context.Announcements.Add(announcement);
        await _context.SaveChangesAsync();

        await _notificationService.CreateNotificationAsync(
            dto.TargetLeaderId,
            $"New announcement from Admin: {dto.Title}");

        return new AnnouncementDto
        {
            Id = announcement.Id,
            Title = announcement.Title,
            Message = announcement.Message,
            SentByAdminName = admin?.FullName ?? "",
            TargetLeaderName = leader?.FullName ?? "",
            TargetLeaderId = announcement.TargetLeaderId,
            IsRead = announcement.IsRead,
            CreatedAt = announcement.CreatedAt
        };
    }

    public async Task<List<AnnouncementDto>> GetAnnouncementsForLeaderAsync(int leaderId)
    {
        var announcements = await _context.Announcements
            .Include(a => a.SentByAdmin)
            .Include(a => a.TargetLeader)
            .Where(a => a.TargetLeaderId == leaderId)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync();

        return announcements.Select(a => new AnnouncementDto
        {
            Id = a.Id,
            Title = a.Title,
            Message = a.Message,
            SentByAdminName = a.SentByAdmin?.FullName ?? "",
            TargetLeaderName = a.TargetLeader?.FullName ?? "",
            TargetLeaderId = a.TargetLeaderId,
            IsRead = a.IsRead,
            CreatedAt = a.CreatedAt
        }).ToList();
    }

    public async Task<List<AnnouncementDto>> GetAllAnnouncementsAsync()
    {
        var announcements = await _context.Announcements
            .Include(a => a.SentByAdmin)
            .Include(a => a.TargetLeader)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync();

        return announcements.Select(a => new AnnouncementDto
        {
            Id = a.Id,
            Title = a.Title,
            Message = a.Message,
            SentByAdminName = a.SentByAdmin?.FullName ?? "",
            TargetLeaderName = a.TargetLeader?.FullName ?? "",
            TargetLeaderId = a.TargetLeaderId,
            IsRead = a.IsRead,
            CreatedAt = a.CreatedAt
        }).ToList();
    }

    public async Task MarkAsReadAsync(int id)
    {
        var announcement = await _context.Announcements.FindAsync(id);
        if (announcement != null)
        {
            announcement.IsRead = true;
            await _context.SaveChangesAsync();
        }
    }
}
using WorkBalance.Application.DTOs;

namespace WorkBalance.Application.Interfaces;

public interface IChangeRequestService
{
    Task<ChangeRequestResponseDto?> CreateChangeRequestAsync(CreateChangeRequestDto dto, int requestedById);
    Task<List<ChangeRequestResponseDto>> GetAllChangeRequestsAsync();
    Task<List<ChangeRequestResponseDto>> GetMyChangeRequestsAsync(int userId);
    Task<ChangeRequestResponseDto?> ReviewChangeRequestAsync(int id, ReviewChangeRequestDto dto, int reviewedById);
}
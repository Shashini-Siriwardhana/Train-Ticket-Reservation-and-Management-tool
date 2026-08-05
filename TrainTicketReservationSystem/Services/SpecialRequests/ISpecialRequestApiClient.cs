using TrainTicketReservationSystem.Models.SpecialRequests;

namespace TrainTicketReservationSystem.Services.SpecialRequests
{
  public interface ISpecialRequestApiClient
  {
    Task<IReadOnlyList<SpecialRequestDto>> GetAllRequests(CancellationToken cancellationToken = default);
    Task<SpecialRequestDto?> GetRequestById(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SpecialRequestDto>> GetRequestByBookingId(Guid bookingId, CancellationToken cancellationToken = default);
    Task<SpecialRequestDto?> CreateRequest(CreateSpecialRequestRequest request, CancellationToken cancellationToken = default);
    Task<bool> UpdateRequest(Guid id, UpdateSpecialRequestRequest request, CancellationToken cancellationToken = default);
    Task<bool> DeleteRequest(Guid id, CancellationToken cancellationToken = default);
  }
}

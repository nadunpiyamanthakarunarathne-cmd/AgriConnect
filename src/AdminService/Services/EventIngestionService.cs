using System.Text.Json;
using AgriConnect.AdminService.Data;
using AgriConnect.AdminService.Models;
using AgriConnect.Shared.Contracts;
using Microsoft.EntityFrameworkCore;

namespace AgriConnect.AdminService.Services;

public interface IEventIngestionService
{
    /// <exception cref="ArgumentException">event is invalid</exception>
    Task IngestAsync(PlatformEventDto dto);
}

public class EventIngestionService(AdminDbContext db, IUserAccountService users) : IEventIngestionService
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
    };

    public async Task IngestAsync(PlatformEventDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.EventType)) throw new ArgumentException("EventType is required.");
        if (string.IsNullOrWhiteSpace(dto.SourceService)) throw new ArgumentException("SourceService is required.");
        if (!EventTypes.All.Contains(dto.EventType)) throw new ArgumentException($"Unknown event type '{dto.EventType}'.");

        var when = dto.OccurredAt?.ToUniversalTime() ?? DateTime.UtcNow;

        db.PlatformEvents.Add(new PlatformEvent
        {
            EventType = dto.EventType, SourceService = dto.SourceService,
            ActorUserId = dto.ActorUserId, EntityId = dto.EntityId,
            Amount = dto.Amount, PayloadJson = dto.PayloadJson, OccurredAt = when
        });

        if (dto.EventType == EventTypes.UserRegistered)
        {
            if (string.IsNullOrWhiteSpace(dto.ActorUserId) || string.IsNullOrWhiteSpace(dto.PayloadJson))
                throw new ArgumentException("UserRegistered needs ActorUserId and PayloadJson.");

            UserRegisteredPayload? payload;
            try { payload = JsonSerializer.Deserialize<UserRegisteredPayload>(dto.PayloadJson, Json); }
            catch (JsonException) { throw new ArgumentException("PayloadJson is not a valid UserRegisteredPayload."); }
            if (payload is null || payload.Role == UserRole.Admin)
                throw new ArgumentException("Invalid registration payload.");

            await users.UpsertFromRegistrationAsync(dto.ActorUserId!, payload, when);
        }

        await db.SaveChangesAsync();
    }
}

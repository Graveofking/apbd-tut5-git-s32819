using Microsoft.AspNetCore.Mvc;
using RoomBookingApi.Models;

namespace RoomBookingApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationsController : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<Reservation>> GetReservations(
        [FromQuery] DateOnly? date,
        [FromQuery] string? status,
        [FromQuery] int? roomId)
    {
        var reservations = DataStore.Reservations.AsEnumerable();

        if (date.HasValue)
            reservations = reservations.Where(r => r.Date == date.Value);

        if (!string.IsNullOrWhiteSpace(status))
            reservations = reservations.Where(r => r.Status.Equals(status, StringComparison.OrdinalIgnoreCase));

        if (roomId.HasValue)
            reservations = reservations.Where(r => r.RoomId == roomId.Value);

        return Ok(reservations.ToList());
    }

    [HttpGet("{id:int}")]
    public ActionResult<Reservation> GetReservation(int id)
    {
        var reservation = DataStore.Reservations.FirstOrDefault(r => r.Id == id);
        if (reservation is null)
            return NotFound(new { message = $"Reservation with id {id} not found." });

        return Ok(reservation);
    }

    [HttpPost]
    public ActionResult<Reservation> CreateReservation([FromBody] Reservation reservation)
    {
        var room = DataStore.Rooms.FirstOrDefault(r => r.Id == reservation.RoomId);
        if (room is null)
            return NotFound(new { message = $"Room with id {reservation.RoomId} not found." });

        if (!room.IsActive)
            return Conflict(new { message = $"Room {reservation.RoomId} is inactive and cannot be booked." });

        if (HasOverlap(reservation))
            return Conflict(new { message = "The reservation overlaps with an existing reservation for this room on the same day." });

        reservation.Id = DataStore.NextReservationId;
        DataStore.Reservations.Add(reservation);

        return CreatedAtAction(nameof(GetReservation), new { id = reservation.Id }, reservation);
    }

    [HttpPut("{id:int}")]
    public IActionResult UpdateReservation(int id, [FromBody] Reservation updated)
    {
        var existing = DataStore.Reservations.FirstOrDefault(r => r.Id == id);
        if (existing is null)
            return NotFound(new { message = $"Reservation with id {id} not found." });

        var room = DataStore.Rooms.FirstOrDefault(r => r.Id == updated.RoomId);
        if (room is null)
            return NotFound(new { message = $"Room with id {updated.RoomId} not found." });

        if (!room.IsActive)
            return Conflict(new { message = $"Room {updated.RoomId} is inactive and cannot be booked." });

        if (HasOverlap(updated, excludeId: id))
            return Conflict(new { message = "The updated reservation overlaps with an existing reservation for this room on the same day." });

        existing.RoomId = updated.RoomId;
        existing.OrganizerName = updated.OrganizerName;
        existing.Topic = updated.Topic;
        existing.Date = updated.Date;
        existing.StartTime = updated.StartTime;
        existing.EndTime = updated.EndTime;
        existing.Status = updated.Status;

        return Ok(existing);
    }

    [HttpDelete("{id:int}")]
    public IActionResult DeleteReservation(int id)
    {
        var reservation = DataStore.Reservations.FirstOrDefault(r => r.Id == id);
        if (reservation is null)
            return NotFound(new { message = $"Reservation with id {id} not found." });

        DataStore.Reservations.Remove(reservation);
        return NoContent();
    }
    
    private static bool HasOverlap(Reservation candidate, int excludeId = -1)
    {
        return DataStore.Reservations
            .Where(r => r.Id != excludeId
                     && r.RoomId == candidate.RoomId
                     && r.Date == candidate.Date)
            .Any(r => candidate.StartTime < r.EndTime && candidate.EndTime > r.StartTime);
    }
}

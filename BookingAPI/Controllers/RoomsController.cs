using BookingAPI.Core.Entities;
using BookingAPI.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BookingAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{
    private readonly IRoomRepository _roomRepository;

    public RoomsController(IRoomRepository roomRepository)
    {
        _roomRepository = roomRepository;
    }

    // GET: api/rooms
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _roomRepository.GetAllAsync());

    // GET: api/rooms/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var room = await _roomRepository.GetByIdAsync(id);
        if (room == null) return NotFound();
        return Ok(room);
    }

    // POST: api/rooms
    [HttpPost]
    public async Task<IActionResult> Create(Room room)
    {
        var created = await _roomRepository.AddAsync(room);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    // PUT: api/rooms/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Room room)
    {
        if (id != room.Id) return BadRequest("ID mismatch");
        var existing = await _roomRepository.GetByIdAsync(id);
        if (existing == null) return NotFound();
        await _roomRepository.UpdateAsync(room);
        return NoContent();
    }

    // DELETE: api/rooms/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var existing = await _roomRepository.GetByIdAsync(id);
        if (existing == null) return NotFound();
        await _roomRepository.DeleteAsync(id);
        return NoContent();
    }
}

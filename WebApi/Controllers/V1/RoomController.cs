using Application.DTOs;
using Application.Interfaces;
using Application.Responces;
using Asp.Versioning;
using Domain.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers.V1;

[Authorize]
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/room")]
public class RoomController(
    IRoomService roomService,
    ILogger<RoomController> logger) : ControllerBase
{
    private IRoomService service = roomService;
    private ILogger<RoomController> _logger = logger;

    [HttpPost]
    public async Task<ApiResponse<bool>> AddRoom(CreateRoomDto dto)
    {
        _logger.LogInformation("POST rooms {date}", DateTime.Now);
        return await service.AddRoomAsync(dto);
    }

    [HttpPut("{id:int}")]
    public async Task<ApiResponse<bool>> UpdateRoom(int id, UpdateRoomDto dto)
    {
        _logger.LogInformation("PUT rooms/{id} {date}", id, DateTime.Now);
        return await service.UpdateRoomAsync(id, dto);
    }

    [HttpPatch("{id:int}/deactivate")]
    public async Task<ApiResponse<bool>> DeactivateRoom(int id)
    {
        _logger.LogInformation("PATCH rooms/{id}/deactivate {date}", id, DateTime.Now);
        return await service.DeactivateRoomAsync(id);
    }

    [HttpGet]
    public async Task<PagedResponse<RoomDto>> GetRooms([FromQuery] RoomFilter filter)
    {
        _logger.LogInformation("GET rooms {date}", DateTime.Now);
        return await service.GetRoomsAsync(filter);
    }
}

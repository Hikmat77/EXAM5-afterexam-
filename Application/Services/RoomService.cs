
using System.Net;
using Application.DTOs;
using Application.Interfaces;
using Application.Responces;
using Domain.Interfaces;
using Domain.Models;
using Domain.Filters;
using Microsoft.Extensions.Caching.Memory;

namespace Application.Services;

public class RoomService(
    IRoomRepository roomRepository,
    IMemoryCache memoryCache) : IRoomService
{
    private IRoomRepository repository = roomRepository;
    private IMemoryCache cache = memoryCache;

    public async Task<ApiResponse<bool>> AddRoomAsync(CreateRoomDto dto)
    {
        var room = new Room()
        {
            Name = dto.Name
        };

        var res = await repository.AddRoomAsync(room);

        if (res == true)
            cache.Remove("rooms-version");

        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Added!", res)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Not added.", res);
    }

    public async Task<ApiResponse<bool>> DeactivateRoomAsync(int id)
    {
        var res = await repository.DeactivateRoomAsync(id);

        if (res == true)
            cache.Remove("rooms-version");

        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Deactivated!", res)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Not deactivated.", res);
    }

    public async Task<PagedResponse<RoomDto>> GetRoomsAsync(RoomFilter filter)
    {
        var version = cache.GetOrCreate("rooms-version", entry => Guid.NewGuid());
        var cacheKey = $"rooms:{version}:{filter.PageNumber}:{filter.PageSize}:{filter.Name}:{filter.IsActive}";

        return (await cache.GetOrCreateAsync(cacheKey, async entry =>
        {
            entry.SlidingExpiration = TimeSpan.FromMinutes(2);
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30);

            var rooms = await repository.GetRoomsAsync(filter);
            var items = rooms.Items.Select(x => new RoomDto()
            {
                Id = x.Id,
                Name = x.Name,
                IsActive = x.IsActive
            }).ToList();

            return new PagedResponse<RoomDto>(
                items,
                rooms.TotalCount,
                rooms.PageNumber,
                rooms.PageSize,
                "List of rooms.");
        }))!;
    }

    public async Task<ApiResponse<bool>> UpdateRoomAsync(int id, UpdateRoomDto dto)
    {
        var room = new Room()
        {
            Id = id,
            Name = dto.Name,
            IsActive = dto.IsActive
        };

        var res = await repository.UpdateRoomAsync(room);

        if (res == true)
            cache.Remove("rooms-version");

        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Updated!", res)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Not updated.", res);
    }
}

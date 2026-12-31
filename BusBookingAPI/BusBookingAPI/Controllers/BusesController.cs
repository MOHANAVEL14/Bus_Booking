using BusBookingAPI.DTOs;
using BusBookingAPI.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BusBookingAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BusesController : ServiceControllerBase
    {
        private readonly IBusService _busService;

        public BusesController(IBusService busService)
        {
            _busService = busService;
        }

        [HttpGet]
        [AllowAnonymous]
        [ProducesResponseType(typeof(IReadOnlyList<BusDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetBuses(CancellationToken cancellationToken) =>
            Ok(await _busService.GetBusesAsync(cancellationToken));

        [HttpGet("{busId:int}")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(BusDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetBus(int busId, CancellationToken cancellationToken) =>
            Respond(await _busService.GetBusAsync(busId, cancellationToken));

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(BusDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> CreateBus([FromBody] BusWriteDto request, CancellationToken cancellationToken) =>
            Respond(await _busService.CreateBusAsync(request, cancellationToken));

        [HttpPut("{busId:int}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(BusDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> UpdateBus(int busId, [FromBody] BusWriteDto request, CancellationToken cancellationToken) =>
            Respond(await _busService.UpdateBusAsync(busId, request, cancellationToken));

        [HttpDelete("{busId:int}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeactivateBus(int busId, CancellationToken cancellationToken) =>
            Respond(await _busService.DeactivateBusAsync(busId, cancellationToken));
    }
}

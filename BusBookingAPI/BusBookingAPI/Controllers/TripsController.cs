using BusBookingAPI.DTOs;
using BusBookingAPI.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BusBookingAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TripsController : ServiceControllerBase
    {
        private readonly ITripService _tripService;

        public TripsController(ITripService tripService)
        {
            _tripService = tripService;
        }

        [HttpGet]
        [AllowAnonymous]
        [ProducesResponseType(typeof(IReadOnlyList<TripSummaryDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetTrips(
            [FromQuery] bool includeAll = false,
            CancellationToken cancellationToken = default)
        {
            var allowAll = includeAll && User.IsInRole("Admin");
            return Ok(await _tripService.GetTripsAsync(allowAll, cancellationToken));
        }

        [HttpGet("{tripId:int}/seats")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(IReadOnlyList<TripSeatDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetTripSeats(int tripId, CancellationToken cancellationToken) =>
            Respond(await _tripService.GetTripSeatsAsync(tripId, cancellationToken));

        [HttpGet("search")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(IReadOnlyList<TripSearchResultDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Search([FromQuery] TripSearchDto request, CancellationToken cancellationToken) =>
            Respond(await _tripService.SearchTripsAsync(request, cancellationToken));

        [HttpGet("{tripId:int}")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(TripDetailsDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetTrip(int tripId, CancellationToken cancellationToken) =>
            Respond(await _tripService.GetTripAsync(tripId, cancellationToken));

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(TripDetailsDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> CreateTrip([FromBody] TripWriteDto request, CancellationToken cancellationToken) =>
            Respond(await _tripService.CreateTripAsync(request, cancellationToken));

        [HttpPut("{tripId:int}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(TripDetailsDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> UpdateTrip(int tripId, [FromBody] TripWriteDto request, CancellationToken cancellationToken) =>
            Respond(await _tripService.UpdateTripAsync(tripId, request, cancellationToken));
    }
}

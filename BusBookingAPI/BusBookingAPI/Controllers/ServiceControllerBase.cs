using BusBookingAPI.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BusBookingAPI.Controllers
{
    public abstract class ServiceControllerBase : ControllerBase
    {
        protected IActionResult Respond<T>(ServiceResult<T> result) =>
            result.Success
                ? StatusCode(result.StatusCode, result.Data)
                : StatusCode(result.StatusCode, new { message = result.Message });
    }
}

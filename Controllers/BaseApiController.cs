using CWebApplication.DTO;
using Microsoft.AspNetCore.Mvc;

namespace CWebApplication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BaseApiController : ControllerBase
    {
        protected IActionResult SuccessResponse<T>(T data, string message = "Operation successful")
        {
            var response = ApiResponse<T>.SuccessResponse(data, message);
            return Ok(response);
        }

        protected IActionResult CreatedResponse<T>(T data, string actionName, object routeValues, string message = "Resource created successfully")
        {
            var response = ApiResponse<T>.SuccessResponse(data, message);
            return CreatedAtAction(actionName, routeValues, response);
        }

        protected IActionResult NotFoundResponse(string message = "Resource not found")
        {
            var response = ApiResponse<object>.NotFoundResponse(message);
            return NotFound(response);
        }

        protected IActionResult BadRequestResponse(string message, List<string>? errors = null)
        {
            var response = ApiResponse<object>.FailureResponse(message, errors);
            return BadRequest(response);
        }

        protected IActionResult ValidationErrorResponse(Dictionary<string, string[]> validationErrors, string message = "Validation failed")
        {
            var response = ApiResponse<object>.ValidationFailureResponse(message, validationErrors);
            return BadRequest(response);
        }

        protected IActionResult NoContentResponse()
        {
            return NoContent();
        }
    }
}
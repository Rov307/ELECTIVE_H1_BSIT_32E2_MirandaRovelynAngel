using Microsoft.AspNetCore.Mvc;
using ResolutionsApi.Models;
using ResolutionsApi.Services;

namespace ResolutionsApi.Controllers
{
    [ApiController]
    [Route("api/resolutions")]
    public class ResolutionsController : ControllerBase
    {
        // A) GET ALL with filter/search
        [HttpGet]
        public IActionResult GetAll([FromQuery] string? isDone, [FromQuery] string? title)
        {
            var items = ResolutionStore.Resolutions.AsEnumerable();

            if (!string.IsNullOrEmpty(isDone))
            {
                if (!bool.TryParse(isDone, out bool done))
                {
                    return BadRequest(new ErrorResponse
                    {
                        Details = new() { "isDone must be true or false" }
                    });
                }
                items = items.Where(r => r.IsDone == done);
            }

            if (!string.IsNullOrEmpty(title))
            {
                items = items.Where(r =>
                    r.Title.Contains(title, StringComparison.OrdinalIgnoreCase));
            }

            return Ok(new { items });
        }

        // B) GET BY ID
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new ErrorResponse
                {
                    Details = new() { "id must be greater than zero" }
                });
            }

            var item = ResolutionStore.Resolutions.FirstOrDefault(r => r.Id == id);

            if (item == null)
            {
                return NotFound(new ErrorResponse
                {
                    Error = "NotFound",
                    Message = "Resource not found."
                });
            }

            return Ok(item);
        }

        // C) CREATE
        [HttpPost]
        public IActionResult Create([FromBody] Resolution? request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Title))
            {
                return BadRequest(new ErrorResponse
                {
                    Details = new() { "title is required" }
                });
            }

            var resolution = new Resolution
            {
                Id = ResolutionStore.NextId,
                Title = request.Title.Trim(),
                IsDone = false,
                CreatedAt = DateTime.UtcNow
            };

            ResolutionStore.Resolutions.Add(resolution);

            return CreatedAtAction(nameof(GetById), new { id = resolution.Id }, resolution);
        }

        // D) UPDATE (PUT)
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Resolution? request)
        {
            if (id <= 0 || request == null || request.Id == 0)
            {
                return BadRequest(new ErrorResponse());
            }

            if (id != request.Id)
            {
                return BadRequest(new ErrorResponse
                {
                    Message = "Route id does not match body id.",
                    Details = new()
                    {
                        $"route id: {id}",
                        $"body id: {request.Id}"
                    }
                });
            }

            if (string.IsNullOrWhiteSpace(request.Title))
            {
                return BadRequest(new ErrorResponse
                {
                    Details = new() { "title is required" }
                });
            }

            var existing = ResolutionStore.Resolutions.FirstOrDefault(r => r.Id == id);

            if (existing == null)
            {
                return NotFound(new ErrorResponse
                {
                    Error = "NotFound",
                    Message = "Resource not found."
                });
            }

            existing.Title = request.Title.Trim();
            existing.IsDone = request.IsDone;
            existing.UpdatedAt = DateTime.UtcNow;

            return Ok(existing);
        }

        // E) DELETE
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new ErrorResponse());
            }

            var item = ResolutionStore.Resolutions.FirstOrDefault(r => r.Id == id);

            if (item == null)
            {
                return NotFound(new ErrorResponse
                {
                    Error = "NotFound",
                    Message = "Resource not found."
                });
            }

            ResolutionStore.Resolutions.Remove(item);
            return NoContent();
        }
    }
}

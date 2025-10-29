using API.DTOs;
using API.Features.Positions.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace API.Controllers
{
    public class PositionsController : BaseApiController
    {
        private readonly IMediator _mediator;
        private readonly IWebHostEnvironment _env;

        public PositionsController(IMediator mediator, IWebHostEnvironment env)
        {
            _mediator = mediator;
            _env = env;
        }

        // Endpoint used by the client/internal API to POST positions
        [HttpPost]
        public async Task<IActionResult> Receive([FromBody] PositionDto dto)
        {
            var result = await _mediator.Send(new ReceivePosition.Command(dto));
            return Ok(result);
        }

        // Simulation endpoint - reads Data/positions.json and feeds them through the MediatR pipeline
        [HttpGet("simulate")]
        public async Task<IActionResult> Simulate()
        {
            var file = Path.Combine(_env.ContentRootPath, "Data", "positions.json");
            if (!System.IO.File.Exists(file)) return NotFound("positions.json not found");

            var json = await System.IO.File.ReadAllTextAsync(file);
            var positions = JsonSerializer.Deserialize<List<PositionDto>>(json);

            if (positions == null || !positions.Any()) return BadRequest("No positions found in the JSON file");

            foreach (var pos in positions)
            {
                await _mediator.Send(new ReceivePosition.Command(pos));
                await Task.Delay(3000); // simulate arrival interval
            }

            return Ok(new { message = "Simulation complete", count = positions.Count });
        }
    }
}

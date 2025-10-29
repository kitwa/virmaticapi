using MediatR;
using Microsoft.AspNetCore.SignalR;
using global::API.DTOs;
using global::API.Entities;
using global::API.Data;
using API.Hubs;

namespace API.Features.Positions.Commands
{
    public class ReceivePosition
    {
        public class Command : IRequest<PositionDto>
        {
            public PositionDto Position { get; set; }
            public Command(PositionDto position) { Position = position; }
        }

        public class Handler : IRequestHandler<Command, PositionDto>
        {
            private readonly DataContext _context;
            private readonly IHubContext<PositionHub> _hub;

            public Handler(DataContext context, IHubContext<PositionHub> hub)
            {
                _context = context;
                _hub = hub;
            }

            public async Task<PositionDto> Handle(Command request, CancellationToken cancellationToken)
            {
                if (request?.Position == null) throw new ArgumentNullException(nameof(request.Position));

                var entity = new Position
                {
                    DeviceId = request.Position.DeviceId,
                    Latitude = request.Position.Latitude,
                    Longitude = request.Position.Longitude,
                    Timestamp = request.Position.Timestamp,
                    Speed = request.Position.Speed
                };

                _context.Positions.Add(entity);
                await _context.SaveChangesAsync(cancellationToken);

                // Broadcast to SignalR clients
                await _hub.Clients.All.SendAsync("ReceivePositionUpdate", new
                {
                    deviceId = entity.DeviceId,
                    latitude = entity.Latitude,
                    longitude = entity.Longitude,
                    timestamp = entity.Timestamp,
                    speed = entity.Speed
                }, cancellationToken);

                // Return saved dto (optional)
                return new PositionDto
                {
                    DeviceId = entity.DeviceId,
                    Latitude = entity.Latitude,
                    Longitude = entity.Longitude,
                    Timestamp = entity.Timestamp,
                    Speed = entity.Speed
                };
            }
        }
    }
}


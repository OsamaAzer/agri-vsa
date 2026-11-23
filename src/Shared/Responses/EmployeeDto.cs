using Shared.Contracts;

namespace Shared.Responses
{
    public class EmployeeDto
    {
        public Guid Id { get; set; }
        public Guid LocationId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public PositionType Position { get; set; }
        public LocationDto? Location { get; set; }
    }
}

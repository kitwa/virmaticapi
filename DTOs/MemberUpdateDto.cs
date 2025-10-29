using API.Entities;

namespace API.DTOs
{
    public class MemberUpdateDto
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Phone { get; set; }
        public string Twitter { get; set; }
        public string Youtube { get; set; }
        public string Instagram { get; set; }
        public string Facebook { get; set; }
        public int? PropertyId { get; set; } // Only for Property Managers and Contractors
    }
}
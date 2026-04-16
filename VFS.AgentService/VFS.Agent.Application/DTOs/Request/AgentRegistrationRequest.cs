namespace VFS.Agent.Application.DTOs.Request
{
    public class AgentRegistrationRequest
    {
        public int CountryId { get; set; }
        public int CityId { get; set; }

        public string CompanyName { get; set; }
        public string CompanyAddress { get; set; }
        public string LandlineNumber { get; set; }
        public string Website { get; set; }
        public string FaxNumber { get; set; }

        public string CompanyEmail { get; set; }
        public string LicenseNumber { get; set; }

        public string ContactPersonName { get; set; }
        public string Designation { get; set; }
        public string MobileNumber { get; set; }

        public int NumberOfProposedUsers { get; set; }

        public string AdminUserName { get; set; }

        public List<string> SubUserNames { get; set; } = new List<string>();
    }
}

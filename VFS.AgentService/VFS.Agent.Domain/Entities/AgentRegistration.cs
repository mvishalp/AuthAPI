namespace VFS.Agent.Domain.Entities
{
    public class AgentRegistration
    {
        public int Id { get; set; }
        public int CountryId { get; set; }
        public int CityId { get; set; }
        public string RegistrationRefNo { get; set; }
        public string CompanyName { get; set; }
        public string CompanyAddress { get; set; }
        public string LandlineNumber { get; set; }
        public string Website { get; set; }
        public string Fax { get; set; }
        public string FaxNumber { get; set; }
        public string CompanyEmail { get; set; }
        public string LicenseNumber { get; set; }
        public string ContactPersonName { get; set; }
        public string Designation { get; set; }
        public string MobileNumber { get; set; }
        public int AllowedSubusers { get; set; }
        public string RegistrationStatus { get; set; }
        public string AdminUserName { get; set; }
         public int NumberOfProposedUsers { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
    }
}

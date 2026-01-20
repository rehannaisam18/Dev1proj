namespace Dev1proj.models
{
    public class EmployeeProfile
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }
        public string FullName { get; set; }
        public int MaxWeeklyHours { get; set; }
        public String Department { get; set; }
        public string Designation { get; set; }
    }
}

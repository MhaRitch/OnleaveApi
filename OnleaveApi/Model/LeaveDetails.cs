namespace OnleaveApi.Model
{
    public class LeaveDetails
    {
        public required int id { get; set; }
        public required string name { get; set; }
        public required string leaveType { get; set; }
        public required string leaveDt { get; set; }
        public string? status  { get; set; }
    }
}

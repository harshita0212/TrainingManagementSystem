using System.Collections.Generic;


public class FakeDbContext
{
    public List<Training> Trainings { get; set; } = new List<Training>();
    public List<User> Users { get; set; } = new List<User>();
    public List<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}

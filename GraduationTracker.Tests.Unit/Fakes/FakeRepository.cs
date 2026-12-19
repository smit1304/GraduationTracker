using System.Linq;
using GraduationTracker.Models;

namespace GraduationTracker.Repositories
{
    public class FakeRepository : IRepository
    {        
        private readonly Requirement[] requirements =
        {
            new Requirement{Id = 100, Name = "Math", MinimumMark=50, Courses = new int[]{1}, Credits=1 },
            new Requirement{Id = 102, Name = "Science", MinimumMark=50, Courses = new int[]{2}, Credits=1 },
            new Requirement{Id = 103, Name = "Literature", MinimumMark=50, Courses = new int[]{3}, Credits=1},
            new Requirement{Id = 104, Name = "Physichal Education", MinimumMark=50, Courses = new int[]{4}, Credits=1 }
        };

        public FakeRepository(){}
        public FakeRepository(Requirement[] _requirements)
        {
            requirements = _requirements;
        }

        public Requirement GetRequirement(int id)
        {
            var requirement = requirements.FirstOrDefault(r => r.Id == id);
            return requirement;
        }

        public Requirement[] GetAllRequirements()
        {
            return requirements;
        }
    }
}
using GraduationTracker.Models;

namespace GraduationTracker.Repositories
{
    public interface IRepository
    {
        Requirement GetRequirement(int id);      

        Requirement[] GetAllRequirements();
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GraduationTracker.Helpers;
using GraduationTracker.Models;
using GraduationTracker.Repositories;

namespace GraduationTracker.Services
{
    public partial class GraduationTrackerService
    {   
        private readonly IRepository _repository;
        public GraduationTrackerService(IRepository repository)
        {
            _repository = repository;
        }
        
        public Tuple<bool, STANDING>  HasGraduated(Diploma diploma, Student student)
        {
            if(student.Courses.Any(c => c.Mark is < 0 or > 100))            
            {
                throw new ArgumentOutOfRangeException($"Every course mark must be between 0 and 100");
            }

            var credits = 0;
            var average = 0;

            //fetch all requirements
            var requirements = _repository.GetAllRequirements().ToDictionary(r => r.Id);
            
            // validate if diploma's requirements are present in database or requirements are empty same case
            var missingRequirements = diploma.Requirements.Where(id => !requirements.ContainsKey(id)).ToArray();
            if(missingRequirements.Length > 0)
            {
                throw new InvalidOperationException(
                    $"Diploma {diploma.Id} references unknown requirements: {string.Join(", ", missingRequirements)}");
            }

            // begin evaluating student
            foreach(var req in diploma.Requirements)
            {
                foreach(var course in student.Courses
                .Where(c => requirements[req].Courses.Contains(c.Id)))
                {
                    average += course.Mark;
                    if (course.Mark > requirements[req].MinimumMark)
                        credits += requirements[req].Credits;
                }
                
            }
 
 
            average = average / student.Courses.Length;

            var standing = STANDING.None;

            if (average < 50)
                standing = STANDING.Remedial;
            else if (average < 80)
                standing = STANDING.Average;
            else if (average < 95)
                standing = STANDING.MagnaCumLaude;
            else if (average >= 95)
                standing = STANDING.SumaCumLaude;
            else 
                standing = STANDING.None;

            switch (standing)
            {
                case STANDING.Remedial:
                    return new Tuple<bool, STANDING>(false, standing);
                case STANDING.Average:
                    return new Tuple<bool, STANDING>(true, standing);
                case STANDING.SumaCumLaude:
                    return new Tuple<bool, STANDING>(true, standing);
                case STANDING.MagnaCumLaude:
                    return new Tuple<bool, STANDING>(true, standing);

                default:
                    return new Tuple<bool, STANDING>(false, standing);
            } 
        }
    }
}

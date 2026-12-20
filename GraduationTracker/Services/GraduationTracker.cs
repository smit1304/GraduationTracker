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
            var totalCoursesCount = 0;
            var countedCourses = new HashSet<int>();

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
                    // skip already counted course
                    if(!countedCourses.Add(course.Id))
                        continue;

                    average += course.Mark;
                    totalCoursesCount++;
                    if (course.Mark >= requirements[req].MinimumMark)
                        credits += requirements[req].Credits;
                }
            }
 
            // in order to graduate student must full fill the credit requirement of the diploma 
            // along with that student must obtain an average 50 or more.
            // case: a students satisfies the credits but have lesser avg than 50
            // or student doesnt met the credits and avg could be anything 
            // both case student must not graduate 
           
            if (credits < diploma.Credits)
                return Tuple.Create(false, STANDING.None);

            if( totalCoursesCount == 0)
                return Tuple.Create(false, STANDING.None);

            average = average / totalCoursesCount;
            var standing = average switch
            {
                >= 95 => STANDING.SumaCumLaude,
                >= 80 => STANDING.MagnaCumLaude,
                >= 50 => STANDING.Average,
                _     => STANDING.Remedial,
            };

            return Tuple.Create(standing != STANDING.Remedial, standing);
        }
    }
}

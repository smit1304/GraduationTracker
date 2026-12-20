using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.Linq;
using GraduationTracker.Models;
using GraduationTracker.Services;
using GraduationTracker.Repositories;

namespace GraduationTracker.Tests.Unit
{
    [TestClass]
    public class GraduationTrackerTests
    {
        [TestMethod]
        [DataRow(50, Standing.Average)]
        [DataRow(79, Standing.Average)]
        [DataRow(80, Standing.MagnaCumLaude)]
        [DataRow(94, Standing.MagnaCumLaude)]
        [DataRow(95, Standing.SummaCumLaude)]
        [DataRow(100, Standing.SummaCumLaude)]
        public void HasGraduated_AverageBoundaries(int mark, Standing expected)
        {
            var tracker = new GraduationTrackerService(new FakeRepository());
            var diploma = new Diploma
            {
                Id = 1,
                Credits = 4,
                Requirements = new int[] { 100, 102, 103, 104 }
            };

            var student = new Student
            {
                Id = 1,
                Courses = new Course[]
                {
                    new Course{Id = 1, Name = "Math", Mark=mark },
                    new Course{Id = 2, Name = "Science", Mark=mark },
                    new Course{Id = 3, Name = "Literature", Mark=mark },
                    new Course{Id = 4, Name = "Physichal Education", Mark=mark }
                }
            };

            // act
            var result = tracker.HasGraduated(diploma, student);

            // assert
            Assert.IsTrue(result.Item1);
            Assert.AreEqual(expected, result.Item2);
        }

        [TestMethod]
        public void HasGraduated_CreditsMetButAverageBelow50_Remedia()
        {
            // arrange 
            var tracker = new GraduationTrackerService(new FakeRepository());
            var diploma = new Diploma
            {
                Id = 1,
                Credits = 3,
                Requirements = new int[] { 100, 102, 103, 104 }
            };

            var student = new Student
            {
                Id = 1,
                Courses = new Course[]
                {
                    new Course{Id = 1, Name = "Math", Mark=50 },
                    new Course{Id = 2, Name = "Science", Mark=70 },
                    new Course{Id = 3, Name = "Literature", Mark= 60},
                    new Course{Id = 4, Name = "Physichal Education", Mark=0 }
                }
            };

            // act
            var result = tracker.HasGraduated(diploma, student);

            // assert
            Assert.IsFalse(result.Item1);
            Assert.AreEqual(Standing.Remedial, result.Item2);
        }

        [TestMethod]
        [DataRow(-10)]
        [DataRow(130)]
        [DataRow(-1)]
        [DataRow(101)]
        public void HasGraduated_OneMarkOutOfRange_Throws(int badMark)
        {
            // arrange
            var tracker = new GraduationTrackerService(new FakeRepository());
            var diploma = new Diploma
            {
                Id = 1,
                Credits = 4,
                Requirements = new int[] { 100, 102, 103, 104 }
            };
            var student = new Student
            {
                Id = 1,
                Courses = new Course[]
                {
                    new Course { Id = 1, Name = "Math", Mark = 90 },
                    new Course { Id = 2, Name = "Science", Mark = 90 },
                    new Course { Id = 3, Name = "Literature", Mark = 90 },
                    new Course { Id = 4, Name = "Physical Education", Mark = badMark }
                }
            };

            // act + assert
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(
                () => tracker.HasGraduated(diploma, student));
        }

        //throw exception if requirements are not found  
        [TestMethod]
        public void HasGraduated_RequirementNotFound_Throws()
        {
            // arrange
            var tracker = new GraduationTrackerService(new FakeRepository(new Requirement[]{}));
            var diploma = new Diploma
            {
                Id = 1,
                Credits = 4,
                Requirements = new int[] { 100, 102, 103, 104, 9999 }
            };
            var student = new Student
            {
                Id = 1,
                Courses = new Course[]
                {
                    new Course { Id = 1, Name = "Math", Mark = 90 },
                    new Course { Id = 2, Name = "Science", Mark = 90 },
                    new Course { Id = 3, Name = "Literature", Mark = 90 },
                    new Course { Id = 4, Name = "Physical Education", Mark = 90 }
                }
            };
            
            // act + assert
            Assert.ThrowsExactly<InvalidOperationException>(
                () => tracker.HasGraduated(diploma, student));
        }

        [TestMethod]
        [DataRow(9999)]
        [DataRow(4)]
        public void HasGraduated_CreditNotMet(int credits)
        {
            // arrange 
            var tracker = new GraduationTrackerService(new FakeRepository());
            var diploma = new Diploma
            {
                Id = 1,
                Credits = credits,
                Requirements = new int[] { 100, 102, 103, 104 }
            };

            var student = new Student
            {
                Id = 1,
                Courses = new Course[]
                {
                    new Course{Id = 1, Name = "Math", Mark=60 },
                    new Course{Id = 2, Name = "Science", Mark=60 },
                    new Course{Id = 3, Name = "Literature", Mark=60 },
                    new Course{Id = 4, Name = "Physichal Education", Mark=3 }
                }
            };

            // act
            var result = tracker.HasGraduated(diploma, student);

            Assert.IsFalse(result.Item1);
            Assert.AreEqual(Standing.None, result.Item2);
        }

        [TestMethod]
        public void HasGraduated_NoCourses_DoesNotGraduate()
        {
            // arrange 
            var tracker = new GraduationTrackerService(new FakeRepository());
            var diploma = new Diploma
            {
                Id = 1,
                Credits = 4,
                Requirements = new int[] { 100, 102, 103, 104 }
            };

            var student = new Student
            {
                Id = 1,
                Courses = new Course[]
                {
                    
                }
            };

            //act
            var result = tracker.HasGraduated(diploma, student);

            //arrange 
            Assert.IsFalse(result.Item1);
            Assert.AreEqual(Standing.None,result.Item2);
        }

        [TestMethod]
        public void HasGraduated_SameCourseInTwoRequirements_CreditsCountedOnce()
        {
            var requirements = new Requirement[]
	        {
	            new Requirement { Id = 100, Name = "Math",         MinimumMark = 50, Courses = new int[] { 1 }, Credits = 1 },
	            new Requirement { Id = 101, Name = "Applied Math", MinimumMark = 50, Courses = new int[] { 1 }, Credits = 1 }
	        };

            var tracker = new GraduationTrackerService( new FakeRepository(requirements));
            var diploma = new Diploma
            {
                Id = 1,
                Credits = 2,
                Requirements = new int[] {100, 101}
            };
            var student = new Student
    	    {
    	        Id = 1,
    	        Courses = new Course[]
    	        {
    	            new Course { Id = 1, Name = "Math", Mark = 90 }
    	        }
    	    };

            //act 
            var result = tracker.HasGraduated(diploma, student);

            //assert
            Assert.IsFalse(result.Item1);
            Assert.AreEqual(Standing.None,result.Item2);
        }

        [TestMethod]
        public void HasGraduated_ExtraCourseOutsideDiploma_AverageNotCount()
        {
            // arrange 
            var tracker = new GraduationTrackerService(new FakeRepository());
            var diploma = new Diploma
            {
                Id = 1,
                Credits = 3,
                Requirements = new int[] { 100, 102, 104 }
            };

            var student = new Student
            {
                Id = 1,
                Courses = new Course[]
                {
                    new Course{Id = 1, Name = "Math", Mark=80 },
                    new Course{Id = 2, Name = "Science", Mark=80 },
                    new Course{Id = 31, Name = "Literature", Mark=80 },
                    new Course{Id = 4, Name = "Physichal Education", Mark=80 }
                }
            };

            // act
            var result = tracker.HasGraduated(diploma, student);

            // assert
            Assert.IsTrue(result.Item1);
            Assert.AreEqual(Standing.MagnaCumLaude, result.Item2);
        }
    }
}

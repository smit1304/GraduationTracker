using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.Linq;
using GraduationTracker.Models;
using GraduationTracker.Services;
using GraduationTracker.Helpers;
using GraduationTracker.Repositories;

namespace GraduationTracker.Tests.Unit
{
    [TestClass]
    public class GraduationTrackerTests
    {
        [TestMethod]
        public void HasGraduated_AllMarks80_GraduatesMagnaCumLaude()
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
                    new Course{Id = 1, Name = "Math", Mark=80 },
                    new Course{Id = 2, Name = "Science", Mark=80 },
                    new Course{Id = 3, Name = "Literature", Mark=80 },
                    new Course{Id = 4, Name = "Physichal Education", Mark=80 }
                }
            };

            // act
            var result = tracker.HasGraduated(diploma, student);

            // assert
            Assert.IsTrue(result.Item1);
            Assert.AreEqual(STANDING.MagnaCumLaude, result.Item2);
        }

        [TestMethod]
        public void HasGraduated_AllMarks95_GraduatesSumaCumLaude()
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
                    new Course{Id = 1, Name = "Math", Mark=95 },
                    new Course{Id = 2, Name = "Science", Mark=95 },
                    new Course{Id = 3, Name = "Literature", Mark=95 },
                    new Course{Id = 4, Name = "Physichal Education", Mark=95 }
                }
            };

            // act
            var result = tracker.HasGraduated(diploma, student);

            // assert
            Assert.IsTrue(result.Item1);
            Assert.AreEqual(STANDING.SumaCumLaude, result.Item2);
        }

        [TestMethod]
        public void HasGraduated_AllMarks50_GraduatesAverage()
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
                    new Course{Id = 1, Name = "Math", Mark=50 },
                    new Course{Id = 2, Name = "Science", Mark=50 },
                    new Course{Id = 3, Name = "Literature", Mark=50 },
                    new Course{Id = 4, Name = "Physichal Education", Mark=50 }
                }
            };

            // act
            var result = tracker.HasGraduated(diploma, student);

            // assert
            Assert.IsTrue(result.Item1);
            Assert.AreEqual(STANDING.Average, result.Item2);
        }

        [TestMethod]
        public void HasGraduated_AllMarks40_DoesNotGraduate()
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
                    new Course{Id = 1, Name = "Math", Mark=3 },
                    new Course{Id = 2, Name = "Science", Mark=3 },
                    new Course{Id = 3, Name = "Literature", Mark=3 },
                    new Course{Id = 4, Name = "Physichal Education", Mark=3 }
                }
            };

            // act
            var result = tracker.HasGraduated(diploma, student);

            // assert
            Assert.IsFalse(result.Item1);
            Assert.AreEqual(STANDING.Remedial, result.Item2);
        }

        [TestMethod]
        [DataRow(-10)]
        [DataRow(130)]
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
        public void HasGraduated_CreditNotMet()
        {
            // arrange 
            var tracker = new GraduationTrackerService(new FakeRepository());
            var diploma = new Diploma
            {
                Id = 1,
                Credits = 99999,
                Requirements = new int[] { 100, 102, 103, 104 }
            };

            var student = new Student
            {
                Id = 1,
                Courses = new Course[]
                {
                    new Course{Id = 1, Name = "Math", Mark=3 },
                    new Course{Id = 2, Name = "Science", Mark=3 },
                    new Course{Id = 3, Name = "Literature", Mark=3 },
                    new Course{Id = 4, Name = "Physichal Education", Mark=3 }
                }
            };

            // act
            var result = tracker.HasGraduated(diploma, student);

            Assert.IsFalse(result.Item1);
            Assert.AreEqual(STANDING.None, result.Item2);
        }

        [TestMethod]
        public void HasGraduated_DivedeByZero_Throws()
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
            Assert.AreEqual(STANDING.None,result.Item2);
        }

        [TestMethod]
        public void HasGraduated_SameCourseInTwoReqruiements_CreditsCountedOnce()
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

            //Act 

            var result = tracker.HasGraduated(diploma, student);

            //assert
            Assert.IsFalse(result.Item1);
            Assert.AreEqual(STANDING.None,result.Item2);
        }
    }
}

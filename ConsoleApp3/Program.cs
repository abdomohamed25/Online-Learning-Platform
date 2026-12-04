using Microsoft.EntityFrameworkCore;

namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var db = new AppDbContext();

            Console.WriteLine("===== CREATE OPERATIONS =====");

            int instructorId = AddInstructor(db);

            AddCourse(db, instructorId, 1);

            List<int> studentIds = AddSeveralStudents(db);

            if (studentIds.Count > 0)
            {
                EnrollStudent(db, studentIds[0], 2);
            }

            Console.WriteLine("\n===== READ OPERATIONS =====");

            FindCourse(db, 1, "C# Fundamentals");

            FilterCourses(db, 400, 900);

            ShowSubCategories(db, 1);

            ShowCourseRoster(db, 1);

            Console.WriteLine("\n===== UPDATE OPERATIONS =====");

            ChangeCoursePrice(db, 1, 600);

            UpdateProgress(db, 1, 1, 100);

            PublishCourse(db, 1);

            Console.WriteLine("\n===== DELETE OPERATIONS =====");

            UnenrollStudent(db, 1, 1);

            TryDeleteCategory(db, 1);

            SafeDeleteCategory(db, 1);

            DeleteCourse(db, 1);

            Console.WriteLine("\nAll Operations Finished!");

            Console.ReadKey();
        }
        static int AddInstructor(AppDbContext db)
        {
            var instructor = new Instructor
            {
                FullName = "Mohamed Hassan",
                Email = "mohamed@example.com",
                Bio = "Programming Instructor",
                JoinedDate = DateTime.Now
            };

            db.Instructors.Add(instructor);
            db.SaveChanges();

            Console.WriteLine($"Instructor Added. ID = {instructor.Id}");

            return instructor.Id;
        }
        static void AddCourse(AppDbContext db, int instructorId, int categoryId)
        {
            var instructor = db.Instructors.Find(instructorId);
            var category = db.Categories.Find(categoryId);

            if (instructor == null)
            {
                Console.WriteLine("Instructor not found!");
                return;
            }

            if (category == null)
            {
                Console.WriteLine("Category not found!");
                return;
            }

            var course = new Course
            {
                Title = "Entity Framework Core",
                Description = "Learn EF Core",
                Price = 700,
                Level = CourseLevel.Intermediate,
                IsPublished = false,
                PublishedDate = null,
                InstructorId = instructorId,
                CategoryId = categoryId
            };

            db.Courses.Add(course);
            db.SaveChanges();

            Console.WriteLine($"Course Added. ID = {course.Id}");
        }
        static List<int> AddSeveralStudents(AppDbContext db)
        {
            var students = new List<Student>
            {
                new Student
                {
                    FullName = "Student One",
                    Email = "student1@example.com",
                    DateOfBirth = new DateTime(2002, 1, 1)
                },
                new Student
                {
                    FullName = "Student Two",
                    Email = "student2@example.com",
                    DateOfBirth = new DateTime(2003, 2, 2)
                },
                new Student
                {
                    FullName = "Student Three",
                    Email = "student3@example.com",
                    DateOfBirth = new DateTime(2001, 3, 3)
                }
            };

            db.Students.AddRange(students);
            db.SaveChanges();

            foreach (var student in students)
            {
                Console.WriteLine($"Student Added: {student.FullName}, ID: {student.Id}");
            }

            return students.Select(s => s.Id).ToList();
        }
        static void EnrollStudent(AppDbContext db, int studentId, int courseId)
        {
            var student = db.Students.Find(studentId);
            var course = db.Courses.Find(courseId);

            if (student == null)
            {
                Console.WriteLine("Student not found!");
                return;
            }

            if (course == null)
            {
                Console.WriteLine("Course not found!");
                return;
            }

            if (!course.IsPublished)
            {
                Console.WriteLine("Enrollment refused: Course is not published!");
                return;
            }

            var exists = db.Enrollments.Any(e =>
                e.StudentId == studentId &&
                e.CourseId == courseId);

            if (exists)
            {
                Console.WriteLine("Student is already enrolled!");
                return;
            }

            var enrollment = new Enrollment
            {
                StudentId = studentId,
                CourseId = courseId,
                EnrollmentDate = DateTime.Now,
                ProgressPercentage = 0,
                Status = EnrollmentStatus.Active,
                FinalGrade = null
            };

            db.Enrollments.Add(enrollment);
            db.SaveChanges();

            Console.WriteLine("Student Enrolled Successfully!");
        }
        static void FindCourse(AppDbContext db, int id, string title)
        {
            var courseById = db.Courses.Find(id);

            if (courseById == null)
                Console.WriteLine("Course ID not found!");
            else
                Console.WriteLine($"Found by ID: {courseById.Title}");

            var courseByTitle = db.Courses
                .FirstOrDefault(c => c.Title == title);

            if (courseByTitle == null)
                Console.WriteLine("Course title not found!");
            else
                Console.WriteLine($"Found by Title: {courseByTitle.Title}");
        }
        static void FilterCourses(AppDbContext db, decimal minPrice, decimal maxPrice)
        {
            var courses = db.Courses
                .Where(c => c.Price >= minPrice && c.Price <= maxPrice)
                .OrderByDescending(c => c.Price)
                .Select(c => new { c.Title, c.Level, c.Price })
                .ToList();

            foreach (var course in courses)
            {
                Console.WriteLine($"{course.Title} - {course.Level} - {course.Price}");
            }
        }
        static void ShowSubCategories(AppDbContext db, int categoryId)
        {
            var subCategories = db.Categories
                .Where(c => c.ParentCategoryId == categoryId)
                .ToList();

            Console.WriteLine("Direct Sub-Categories:");

            foreach (var category in subCategories)
            {
                Console.WriteLine(category.Name);
            }

            var topCategories = db.Categories
                .Where(c => c.ParentCategoryId == null)
                .ToList();

            Console.WriteLine("Top-Level Categories:");

            foreach (var category in topCategories)
            {
                Console.WriteLine(category.Name);
            }
        }
        static void ShowCourseRoster(AppDbContext db, int courseId)
        {
            var studentIds = db.Enrollments
                .Where(e => e.CourseId == courseId)
                .Select(e => e.StudentId)
                .ToList();

            var students = db.Students
                .Where(s => studentIds.Contains(s.Id))
                .ToList();

            Console.WriteLine($"Number of Enrolled Students: {students.Count}");

            foreach (var student in students)
            {
                Console.WriteLine(student.FullName);
            }
        }
        static void ChangeCoursePrice(AppDbContext db, int courseId, decimal newPrice)
        {
            var course = db.Courses.Find(courseId);

            if (course == null)
            {
                Console.WriteLine("Course not found!");
                return;
            }

            course.Price = newPrice;

            db.SaveChanges();

            Console.WriteLine("Course Price Updated!");
        }

        static void UpdateProgress(AppDbContext db, int studentId, int courseId, int newProgress)
        {
            if (newProgress < 0 || newProgress > 100)
            {
                Console.WriteLine("Progress must be between 0 and 100!");
                return;
            }

            var enrollment = db.Enrollments.Find(studentId, courseId);

            if (enrollment == null)
            {
                Console.WriteLine("Enrollment not found!");
                return;
            }

            enrollment.ProgressPercentage = newProgress;

            if (newProgress == 100)
            {
                enrollment.Status = EnrollmentStatus.Completed;
            }
            else if (enrollment.Status == EnrollmentStatus.Completed)
            {
                enrollment.Status = EnrollmentStatus.Active;
                enrollment.FinalGrade = null;
            }

            db.SaveChanges();

            Console.WriteLine("Progress Updated Successfully!");
        }
        static void PublishCourse(AppDbContext db, int courseId)
        {
            var course = db.Courses.Find(courseId);

            if (course == null)
            {
                Console.WriteLine("Course not found!");
                return;
            }

            course.IsPublished = true;
            course.PublishedDate = DateTime.Now;

            db.SaveChanges();

            Console.WriteLine("Course Published Successfully!");
        }
        static void UnenrollStudent(AppDbContext db, int studentId, int courseId)
        {
            var enrollment = db.Enrollments.Find(studentId, courseId);

            if (enrollment == null)
            {
                Console.WriteLine("Enrollment not found!");
                return;
            }

            db.Enrollments.Remove(enrollment);
            db.SaveChanges();

            Console.WriteLine("Student Unenrolled Successfully!");
        }
        static void TryDeleteCategory(AppDbContext db, int categoryId)
        {
            var category = db.Categories.Find(categoryId);

            if (category == null)
            {
                Console.WriteLine("Category not found!");
                return;
            }

            try
            {
                db.Categories.Remove(category);
                db.SaveChanges();

                Console.WriteLine("Category Deleted!");
            }
            catch (DbUpdateException)
            {
                Console.WriteLine("Cannot delete category because it has sub-categories!");

                db.Entry(category).State = EntityState.Unchanged;
            }
        }
        static void SafeDeleteCategory(AppDbContext db, int categoryId)
        {
            var category = db.Categories.Find(categoryId);

            if (category == null)
            {
                Console.WriteLine("Category not found!");
                return;
            }

            bool hasSubCategories = db.Categories
                .Any(c => c.ParentCategoryId == categoryId);

            if (hasSubCategories)
            {
                Console.WriteLine("Cannot delete: Category has sub-categories!");
                return;
            }

            bool hasCourses = db.Courses
                .Any(c => c.CategoryId == categoryId);

            if (hasCourses)
            {
                Console.WriteLine("Cannot delete: Category has courses!");
                return;
            }

            db.Categories.Remove(category);
            db.SaveChanges();

            Console.WriteLine("Category Deleted Safely!");
        }
        static void DeleteCourse(AppDbContext db, int courseId)
        {
            var course = db.Courses.Find(courseId);

            if (course == null)
            {
                Console.WriteLine("Course not found!");
                return;
            }

            int beforeCount = db.Enrollments.Count(e => e.CourseId == courseId);

            Console.WriteLine($"Enrollments Before Delete: {beforeCount}");

            db.Courses.Remove(course);
            db.SaveChanges();

            int afterCount = db.Enrollments.Count(e => e.CourseId == courseId);

            Console.WriteLine($"Enrollments After Delete: {afterCount}");

            Console.WriteLine("Course Deleted Successfully!");
        }
    }
}

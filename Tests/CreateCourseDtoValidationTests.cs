using ElectiveCourses.DTOs.Courses;
using FluentAssertions;
using System.ComponentModel.DataAnnotations;

namespace UnitTests
{
    public class CreateCourseDtoValidationTests
    {
        [Fact]
        public void Valid_Dto_Should_Pass_Validation()
        {
            var dto = new CreateCourseDto
            {
                Title = "Valid Title",
                MaxStudents = 20,
                TeacherId = 1,
                CategoryId = 1
            };
            var context = new ValidationContext(dto);
            var results = new List<ValidationResult>();

            bool isValid = Validator.TryValidateObject(dto, context, results, true);

            isValid.Should().BeTrue();
        }

        [Fact]
        public void Invalid_Dto_Empty_Title_Should_Fail()
        {
            var dto = new CreateCourseDto
            {
                Title = "",
                MaxStudents = 20,
                TeacherId = 1,
                CategoryId = 1
            };
            var context = new ValidationContext(dto);
            var results = new List<ValidationResult>();

            bool isValid = Validator.TryValidateObject(dto, context, results, true);

            isValid.Should().BeFalse();
            results.Should().Contain(r => r.ErrorMessage.Contains("Название курса обязательно"));
        }

        [Fact]
        public void Invalid_Dto_Title_Too_Short_Should_Fail()
        {
            var dto = new CreateCourseDto
            {
                Title = "AB",
                MaxStudents = 20,
                TeacherId = 1,
                CategoryId = 1
            };
            var context = new ValidationContext(dto);
            var results = new List<ValidationResult>();

            bool isValid = Validator.TryValidateObject(dto, context, results, true);

            isValid.Should().BeFalse();
            results.Should().Contain(r => r.ErrorMessage.Contains("Название должно содержать от 3 до 200 символов"));
        }

        [Fact]
        public void Invalid_Dto_MaxStudents_Out_Of_Range_Should_Fail()
        {
            var dto = new CreateCourseDto
            {
                Title = "Valid",
                MaxStudents = 0,
                TeacherId = 1,
                CategoryId = 1
            };
            var context = new ValidationContext(dto);
            var results = new List<ValidationResult>();

            bool isValid = Validator.TryValidateObject(dto, context, results, true);

            isValid.Should().BeFalse();
            results.Should().Contain(r => r.ErrorMessage.Contains("Количество студентов должно быть от 1 до 500"));
        }

        [Fact]
        public void Invalid_Dto_Missing_Required_Fields_Should_Fail()
        {
            var dto = new CreateCourseDto();
            var context = new ValidationContext(dto);
            var results = new List<ValidationResult>();

            bool isValid = Validator.TryValidateObject(dto, context, results, true);

            isValid.Should().BeFalse();
        }
    }
}
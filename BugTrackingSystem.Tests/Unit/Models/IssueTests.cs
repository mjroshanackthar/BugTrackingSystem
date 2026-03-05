using BugTrackingSystem.API.Models;
using FluentAssertions;
using System.ComponentModel.DataAnnotations;
using Xunit;

namespace BugTrackingSystem.Tests.Unit.Models
{
    public class IssueTests
    {
        [Fact]
        public void Issue_WithValidData_ShouldPassValidation()
        {
            // Arrange
            var issue = new Issue
            {
                Title = "Test Issue",
                Description = "This is a test issue description",
                Status = "Open",
                Priority = "Medium",
                CreatedById = 1,
                CreatedAt = DateTime.UtcNow
            };

            // Act
            var validationContext = new ValidationContext(issue);
            var validationResults = new List<ValidationResult>();
            var isValid = Validator.TryValidateObject(issue, validationContext, validationResults, true);

            // Assert
            isValid.Should().BeTrue();
            validationResults.Should().BeEmpty();
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Issue_WithInvalidTitle_ShouldFailValidation(string title)
        {
            // Arrange
            var issue = new Issue
            {
                Title = title,
                Description = "This is a test issue description",
                Status = "Open",
                Priority = "Medium",
                CreatedById = 1,
                CreatedAt = DateTime.UtcNow
            };

            // Act
            var validationContext = new ValidationContext(issue);
            var validationResults = new List<ValidationResult>();
            var isValid = Validator.TryValidateObject(issue, validationContext, validationResults, true);

            // Assert
            isValid.Should().BeFalse();
            validationResults.Should().Contain(vr => vr.MemberNames.Contains("Title"));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Issue_WithInvalidDescription_ShouldFailValidation(string description)
        {
            // Arrange
            var issue = new Issue
            {
                Title = "Test Issue",
                Description = description,
                Status = "Open",
                Priority = "Medium",
                CreatedById = 1,
                CreatedAt = DateTime.UtcNow
            };

            // Act
            var validationContext = new ValidationContext(issue);
            var validationResults = new List<ValidationResult>();
            var isValid = Validator.TryValidateObject(issue, validationContext, validationResults, true);

            // Assert
            isValid.Should().BeFalse();
            validationResults.Should().Contain(vr => vr.MemberNames.Contains("Description"));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Issue_WithInvalidStatus_ShouldFailValidation(string status)
        {
            // Arrange
            var issue = new Issue
            {
                Title = "Test Issue",
                Description = "This is a test issue description",
                Status = status,
                Priority = "Medium",
                CreatedById = 1,
                CreatedAt = DateTime.UtcNow
            };

            // Act
            var validationContext = new ValidationContext(issue);
            var validationResults = new List<ValidationResult>();
            var isValid = Validator.TryValidateObject(issue, validationContext, validationResults, true);

            // Assert
            isValid.Should().BeFalse();
            validationResults.Should().Contain(vr => vr.MemberNames.Contains("Status"));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Issue_WithInvalidPriority_ShouldFailValidation(string priority)
        {
            // Arrange
            var issue = new Issue
            {
                Title = "Test Issue",
                Description = "This is a test issue description",
                Status = "Open",
                Priority = priority,
                CreatedById = 1,
                CreatedAt = DateTime.UtcNow
            };

            // Act
            var validationContext = new ValidationContext(issue);
            var validationResults = new List<ValidationResult>();
            var isValid = Validator.TryValidateObject(issue, validationContext, validationResults, true);

            // Assert
            isValid.Should().BeFalse();
            validationResults.Should().Contain(vr => vr.MemberNames.Contains("Priority"));
        }

        [Fact]
        public void Issue_WithTitleExceedingMaxLength_ShouldFailValidation()
        {
            // Arrange
            var issue = new Issue
            {
                Title = new string('A', 201), // Exceeds max length of 200
                Description = "This is a test issue description",
                Status = "Open",
                Priority = "Medium",
                CreatedById = 1,
                CreatedAt = DateTime.UtcNow
            };

            // Act
            var validationContext = new ValidationContext(issue);
            var validationResults = new List<ValidationResult>();
            var isValid = Validator.TryValidateObject(issue, validationContext, validationResults, true);

            // Assert
            isValid.Should().BeFalse();
            validationResults.Should().Contain(vr => vr.MemberNames.Contains("Title"));
        }

        [Fact]
        public void Issue_WithValidDefaultValues_ShouldHaveCorrectDefaults()
        {
            // Arrange & Act
            var issue = new Issue();

            // Assert
            issue.Title.Should().BeEmpty();
            issue.Description.Should().BeEmpty();
            issue.Status.Should().BeEmpty();
            issue.Priority.Should().BeEmpty();
            issue.CreatedAt.Should().Be(default);
            issue.UpdatedAt.Should().BeNull();
        }

        [Fact]
        public void Issue_WithValidData_ShouldSetPropertiesCorrectly()
        {
            // Arrange
            var createdAt = DateTime.UtcNow;
            var updatedAt = DateTime.UtcNow.AddHours(1);

            // Act
            var issue = new Issue
            {
                Id = 1,
                Title = "Test Issue",
                Description = "Test Description",
                Status = "InProgress",
                Priority = "High",
                CreatedById = 42,
                CreatedAt = createdAt,
                UpdatedAt = updatedAt
            };

            // Assert
            issue.Id.Should().Be(1);
            issue.Title.Should().Be("Test Issue");
            issue.Description.Should().Be("Test Description");
            issue.Status.Should().Be("InProgress");
            issue.Priority.Should().Be("High");
            issue.CreatedById.Should().Be(42);
            issue.CreatedAt.Should().Be(createdAt);
            issue.UpdatedAt.Should().Be(updatedAt);
        }
    }
}

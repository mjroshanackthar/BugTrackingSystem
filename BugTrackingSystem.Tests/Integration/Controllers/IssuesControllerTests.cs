using BugTrackingSystem.Tests.Factory;
using BugTrackingSystem.Tests.Helpers;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace BugTrackingSystem.Tests.Integration.Controllers
{
    public class IssuesControllerTests : IClassFixture<CustomWebApplicationFactory<Program>>
    {
        private readonly CustomWebApplicationFactory<Program> _factory;

        public IssuesControllerTests(CustomWebApplicationFactory<Program> factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task GetIssues_WithoutAuthentication_ShouldReturnUnauthorized()
        {
            // Arrange
            var client = _factory.CreateClient();

            // Act
            var response = await client.GetAsync("/api/issues");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task GetIssues_WithUserToken_ShouldReturnUserIssuesOnly()
        {
            // Arrange
            var user = TestHelpers.CreateTestUser();
            var client = _factory.CreateClient();
            var token = TestHelpers.GenerateJwtToken(user, _factory.Services.GetRequiredService<Microsoft.Extensions.Configuration.IConfiguration>());
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            // Act
            var response = await client.GetAsync("/api/issues");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            
            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<JsonElement>(content);
            
            result.GetProperty("data").GetArrayLength().Should().BeGreaterThan(0);
            
            // Verify all returned issues belong to the user
            var issues = result.GetProperty("data");
            foreach (var issue in issues.EnumerateArray())
            {
                var createdBy = issue.GetProperty("createdBy");
                createdBy.GetProperty("email").GetString().Should().Be("test@example.com");
            }
        }

        [Fact]
        public async Task GetIssues_WithAdminToken_ShouldReturnAllIssues()
        {
            // Arrange
            var admin = TestHelpers.CreateTestAdmin();
            var client = _factory.CreateClient();
            var token = TestHelpers.GenerateJwtToken(admin, _factory.Services.GetRequiredService<Microsoft.Extensions.Configuration.IConfiguration>());
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            // Act
            var response = await client.GetAsync("/api/issues");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            
            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<JsonElement>(content);
            
            result.GetProperty("data").GetArrayLength().Should().BeGreaterThan(0);
        }

        [Fact]
        public async Task GetIssueById_WithUserToken_OwnIssue_ShouldReturnIssue()
        {
            // Arrange
            var user = TestHelpers.CreateTestUser();
            var client = _factory.CreateClient();
            var token = TestHelpers.GenerateJwtToken(user, _factory.Services.GetRequiredService<Microsoft.Extensions.Configuration.IConfiguration>());
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            // Act
            var response = await client.GetAsync("/api/issues/1"); // Issue 1 is seeded for test user

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            
            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<JsonElement>(content);
            
            result.GetProperty("id").GetInt32().Should().Be(1);
            result.GetProperty("title").GetString().Should().Be("Test Issue");
        }

        [Fact]
        public async Task GetIssueById_WithUserToken_OtherUsersIssue_ShouldReturnForbidden()
        {
            // Arrange
            var user = TestHelpers.CreateTestUser("other@example.com");
            var client = _factory.CreateClient();
            var token = TestHelpers.GenerateJwtToken(user, _factory.Services.GetRequiredService<Microsoft.Extensions.Configuration.IConfiguration>());
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            // Act
            var response = await client.GetAsync("/api/issues/1"); // Issue 1 belongs to test@example.com

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        }

        [Fact]
        public async Task GetIssueById_WithAdminToken_OtherUsersIssue_ShouldReturnIssue()
        {
            // Arrange
            var admin = TestHelpers.CreateTestAdmin();
            var client = _factory.CreateClient();
            var token = TestHelpers.GenerateJwtToken(admin, _factory.Services.GetRequiredService<Microsoft.Extensions.Configuration.IConfiguration>());
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            // Act
            var response = await client.GetAsync("/api/issues/1");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            
            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<JsonElement>(content);
            
            result.GetProperty("id").GetInt32().Should().Be(1);
        }

        [Fact]
        public async Task CreateIssue_WithUserToken_ShouldCreateIssue()
        {
            // Arrange
            var user = TestHelpers.CreateTestUser();
            var client = _factory.CreateClient();
            var token = TestHelpers.GenerateJwtToken(user, _factory.Services.GetRequiredService<Microsoft.Extensions.Configuration.IConfiguration>());
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var createRequest = new
            {
                title = "New Test Issue",
                description = "This is a new test issue",
                priority = "High"
            };

            // Act
            var response = await client.PostAsJsonAsync("/api/issues", createRequest);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Created);
            
            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<JsonElement>(content);
            
            result.GetProperty("title").GetString().Should().Be("New Test Issue");
            result.GetProperty("description").GetString().Should().Be("This is a new test issue");
            result.GetProperty("priority").GetString().Should().Be("High");
            result.GetProperty("status").GetString().Should().Be("Open");
            
            var createdBy = result.GetProperty("createdBy");
            createdBy.GetProperty("email").GetString().Should().Be("test@example.com");
        }

        [Fact]
        public async Task UpdateIssue_WithUserToken_OwnIssue_ShouldUpdateIssue()
        {
            // Arrange
            var user = TestHelpers.CreateTestUser();
            var client = _factory.CreateClient();
            var token = TestHelpers.GenerateJwtToken(user, _factory.Services.GetRequiredService<Microsoft.Extensions.Configuration.IConfiguration>());
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var updateRequest = new
            {
                title = "Updated Issue Title",
                description = "Updated description",
                status = "InProgress",
                priority = "High"
            };

            // Act
            var response = await client.PutAsJsonAsync("/api/issues/1", updateRequest);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            
            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<JsonElement>(content);
            
            result.GetProperty("title").GetString().Should().Be("Updated Issue Title");
            result.GetProperty("status").GetString().Should().Be("InProgress");
            result.GetProperty("updatedAt").GetDateTime().Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromMinutes(1));
        }

        [Fact]
        public async Task UpdateIssue_WithUserToken_OtherUsersIssue_ShouldReturnForbidden()
        {
            // Arrange
            var user = TestHelpers.CreateTestUser("other@example.com");
            var client = _factory.CreateClient();
            var token = TestHelpers.GenerateJwtToken(user, _factory.Services.GetRequiredService<Microsoft.Extensions.Configuration.IConfiguration>());
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var updateRequest = new
            {
                title = "Updated Issue Title"
            };

            // Act
            var response = await client.PutAsJsonAsync("/api/issues/1", updateRequest);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        }

        [Fact]
        public async Task DeleteIssue_WithUserToken_OwnIssue_ShouldDeleteIssue()
        {
            // Arrange
            var user = TestHelpers.CreateTestUser();
            var client = _factory.CreateClient();
            var token = TestHelpers.GenerateJwtToken(user, _factory.Services.GetRequiredService<Microsoft.Extensions.Configuration.IConfiguration>());
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            // Act
            var response = await client.DeleteAsync("/api/issues/1");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            
            var content = await response.Content.ReadAsStringAsync();
            content.Should().Contain("deleted successfully");
        }

        [Fact]
        public async Task DeleteIssue_WithUserToken_OtherUsersIssue_ShouldReturnForbidden()
        {
            // Arrange
            var user = TestHelpers.CreateTestUser("other@example.com");
            var client = _factory.CreateClient();
            var token = TestHelpers.GenerateJwtToken(user, _factory.Services.GetRequiredService<Microsoft.Extensions.Configuration.IConfiguration>());
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            // Act
            var response = await client.DeleteAsync("/api/issues/1");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        }

        [Fact]
        public async Task DeleteIssue_WithAdminToken_OtherUsersIssue_ShouldDeleteIssue()
        {
            // Arrange
            var admin = TestHelpers.CreateTestAdmin();
            var client = _factory.CreateClient();
            var token = TestHelpers.GenerateJwtToken(admin, _factory.Services.GetRequiredService<Microsoft.Extensions.Configuration.IConfiguration>());
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            // Act
            var response = await client.DeleteAsync("/api/issues/1");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            
            var content = await response.Content.ReadAsStringAsync();
            content.Should().Contain("deleted successfully");
        }

        [Fact]
        public async Task GetIssues_WithPagination_ShouldReturnPaginatedResults()
        {
            // Arrange
            var admin = TestHelpers.CreateTestAdmin();
            var client = _factory.CreateClient();
            var token = TestHelpers.GenerateJwtToken(admin, _factory.Services.GetRequiredService<Microsoft.Extensions.Configuration.IConfiguration>());
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            // Act
            var response = await client.GetAsync("/api/issues?pageNumber=1&pageSize=5");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            
            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<JsonElement>(content);
            
            var pagination = result.GetProperty("pagination");
            pagination.GetProperty("pageNumber").GetInt32().Should().Be(1);
            pagination.GetProperty("pageSize").GetInt32().Should().Be(5);
            pagination.GetProperty("totalCount").GetInt32().Should().BeGreaterOrEqualTo(1);
            pagination.GetProperty("totalPages").GetInt32().Should().BeGreaterOrEqualTo(1);
        }

        [Fact]
        public async Task GetIssues_WithFilters_ShouldReturnFilteredResults()
        {
            // Arrange
            var admin = TestHelpers.CreateTestAdmin();
            var client = _factory.CreateClient();
            var token = TestHelpers.GenerateJwtToken(admin, _factory.Services.GetRequiredService<Microsoft.Extensions.Configuration.IConfiguration>());
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            // Act
            var response = await client.GetAsync("/api/issues?status=Open&priority=Medium");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            
            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<JsonElement>(content);
            
            var issues = result.GetProperty("data");
            foreach (var issue in issues.EnumerateArray())
            {
                issue.GetProperty("status").GetString().Should().Be("Open");
                issue.GetProperty("priority").GetString().Should().Be("Medium");
            }
        }

        [Fact]
        public async Task GetIssues_WithSearch_ShouldReturnMatchingResults()
        {
            // Arrange
            var admin = TestHelpers.CreateTestAdmin();
            var client = _factory.CreateClient();
            var token = TestHelpers.GenerateJwtToken(admin, _factory.Services.GetRequiredService<Microsoft.Extensions.Configuration.IConfiguration>());
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            // Act
            var response = await client.GetAsync("/api/issues?search=Test");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            
            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<JsonElement>(content);
            
            var issues = result.GetProperty("data");
            foreach (var issue in issues.EnumerateArray())
            {
                issue.GetProperty("title").GetString().Should().Contain("Test");
            }
        }
    }
}

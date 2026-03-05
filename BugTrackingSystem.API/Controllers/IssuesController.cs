using BugTrackingSystem.API.Data;
using BugTrackingSystem.API.DTOs;
using BugTrackingSystem.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Security.Claims;

namespace BugTrackingSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class IssuesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public IssuesController(ApplicationDbContext context)
        {
            _context = context;
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst("userId")?.Value;
            return int.Parse(userIdClaim ?? "0");
        }

        private string GetCurrentUserRole()
        {
            return User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
        }

        private bool IsAdmin()
        {
            return GetCurrentUserRole() == "Admin";
        }

        private async Task<bool> CanAccessIssue(int issueId)
        {
            if (IsAdmin()) return true;

            var userId = GetCurrentUserId();
            var issue = await _context.Issues.FindAsync(issueId);
            return issue?.CreatedById == userId;
        }

        // GET: api/issues
        [HttpGet]
        public async Task<ActionResult<PaginatedResponseDto<IssueResponseDto>>> GetIssues(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? status = null,
            [FromQuery] string? priority = null,
            [FromQuery] string? search = null,
            [FromQuery] string sortBy = "createdAt")
        {
            try
            {
                // Enforce maximum page size to prevent large data returns
                pageSize = Math.Min(pageSize, 100);
                pageNumber = Math.Max(pageNumber, 1);

                var userId = GetCurrentUserId();
                var isAdmin = IsAdmin();

                var query = _context.Issues.AsQueryable();

                // Apply authorization filter
                if (!isAdmin)
                {
                    query = query.Where(i => i.CreatedById == userId);
                }

                // Apply filters
                if (!string.IsNullOrEmpty(status))
                {
                    query = query.Where(i => i.Status == status);
                }

                if (!string.IsNullOrEmpty(priority))
                {
                    query = query.Where(i => i.Priority == priority);
                }

                if (!string.IsNullOrEmpty(search))
                {
                    query = query.Where(i => i.Title.Contains(search));
                }

                // Apply sorting
                query = sortBy.ToLower() switch
                {
                    "title" => query.OrderBy(i => i.Title),
                    "status" => query.OrderBy(i => i.Status),
                    "priority" => query.OrderBy(i => i.Priority),
                    _ => query.OrderByDescending(i => i.CreatedAt)
                };

                var totalCount = await query.CountAsync();
                var issues = await query
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .Include(i => i.CreatedBy)
                    .ToListAsync();

                var issueDtos = issues.Select(i => new IssueResponseDto
                {
                    Id = i.Id,
                    Title = i.Title,
                    Description = i.Description,
                    Status = i.Status,
                    Priority = i.Priority,
                    CreatedAt = i.CreatedAt,
                    UpdatedAt = i.UpdatedAt,
                    CreatedBy = new UserDto
                    {
                        Id = i.CreatedBy.Id,
                        Name = i.CreatedBy.Name,
                        Email = i.CreatedBy.Email,
                        Role = i.CreatedBy.Role
                    }
                }).ToList();

                var response = new PaginatedResponseDto<IssueResponseDto>
                {
                    Data = issueDtos,
                    Pagination = new PaginationMetaDto
                    {
                        PageNumber = pageNumber,
                        PageSize = pageSize,
                        TotalCount = totalCount,
                        TotalPages = (int)Math.Ceiling((double)totalCount / pageSize)
                    }
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error retrieving issues", error = ex.Message });
            }
        }

        // GET: api/issues/5
        [HttpGet("{id}")]
        public async Task<ActionResult<IssueResponseDto>> GetIssue(int id)
        {
            try
            {
                if (!await CanAccessIssue(id))
                {
                    return Forbid();
                }

                var issue = await _context.Issues
                    .Include(i => i.CreatedBy)
                    .FirstOrDefaultAsync(i => i.Id == id);

                if (issue == null)
                {
                    return NotFound(new { message = "Issue not found" });
                }

                var issueDto = new IssueResponseDto
                {
                    Id = issue.Id,
                    Title = issue.Title,
                    Description = issue.Description,
                    Status = issue.Status,
                    Priority = issue.Priority,
                    CreatedAt = issue.CreatedAt,
                    UpdatedAt = issue.UpdatedAt,
                    CreatedBy = new UserDto
                    {
                        Id = issue.CreatedBy.Id,
                        Name = issue.CreatedBy.Name,
                        Email = issue.CreatedBy.Email,
                        Role = issue.CreatedBy.Role
                    }
                };

                return Ok(issueDto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error retrieving issue", error = ex.Message });
            }
        }

        // POST: api/issues
        [HttpPost]
        public async Task<ActionResult<IssueResponseDto>> CreateIssue(CreateIssueDto createIssueDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new { message = "Invalid input", errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });
            }

            try
            {
                var userId = GetCurrentUserId();

                var issue = new Issue
                {
                    Title = createIssueDto.Title,
                    Description = createIssueDto.Description,
                    Status = "Open",
                    Priority = createIssueDto.Priority ?? "Medium",
                    CreatedById = userId,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Issues.Add(issue);
                await _context.SaveChangesAsync();

                var createdIssue = await _context.Issues
                    .Include(i => i.CreatedBy)
                    .FirstOrDefaultAsync(i => i.Id == issue.Id);

                var issueDto = new IssueResponseDto
                {
                    Id = createdIssue.Id,
                    Title = createdIssue.Title,
                    Description = createdIssue.Description,
                    Status = createdIssue.Status,
                    Priority = createdIssue.Priority,
                    CreatedAt = createdIssue.CreatedAt,
                    UpdatedAt = createdIssue.UpdatedAt,
                    CreatedBy = new UserDto
                    {
                        Id = createdIssue.CreatedBy.Id,
                        Name = createdIssue.CreatedBy.Name,
                        Email = createdIssue.CreatedBy.Email,
                        Role = createdIssue.CreatedBy.Role
                    }
                };

                return CreatedAtAction(nameof(GetIssue), new { id = issue.Id }, issueDto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error creating issue", error = ex.Message });
            }
        }

        // PUT: api/issues/5
        [HttpPut("{id}")]
        public async Task<ActionResult<IssueResponseDto>> UpdateIssue(int id, UpdateIssueDto updateIssueDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new { message = "Invalid input", errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });
            }

            try
            {
                if (!await CanAccessIssue(id))
                {
                    return Forbid();
                }

                var issue = await _context.Issues.FindAsync(id);
                if (issue == null)
                {
                    return NotFound(new { message = "Issue not found" });
                }

                issue.Title = updateIssueDto.Title ?? issue.Title;
                issue.Description = updateIssueDto.Description ?? issue.Description;
                issue.Status = updateIssueDto.Status ?? issue.Status;
                issue.Priority = updateIssueDto.Priority ?? issue.Priority;
                issue.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                var updatedIssue = await _context.Issues
                    .Include(i => i.CreatedBy)
                    .FirstOrDefaultAsync(i => i.Id == id);

                var issueDto = new IssueResponseDto
                {
                    Id = updatedIssue.Id,
                    Title = updatedIssue.Title,
                    Description = updatedIssue.Description,
                    Status = updatedIssue.Status,
                    Priority = updatedIssue.Priority,
                    CreatedAt = updatedIssue.CreatedAt,
                    UpdatedAt = updatedIssue.UpdatedAt,
                    CreatedBy = new UserDto
                    {
                        Id = updatedIssue.CreatedBy.Id,
                        Name = updatedIssue.CreatedBy.Name,
                        Email = updatedIssue.CreatedBy.Email,
                        Role = updatedIssue.CreatedBy.Role
                    }
                };

                return Ok(issueDto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error updating issue", error = ex.Message });
            }
        }

        // DELETE: api/issues/5
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteIssue(int id)
        {
            try
            {
                if (!await CanAccessIssue(id))
                {
                    return Forbid();
                }

                var issue = await _context.Issues.FindAsync(id);
                if (issue == null)
                {
                    return NotFound(new { message = "Issue not found" });
                }

                _context.Issues.Remove(issue);
                await _context.SaveChangesAsync();

                return Ok(new { message = "Issue deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error deleting issue", error = ex.Message });
            }
        }
    }
}

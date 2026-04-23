using Api.Rest.IssueBoard.Data;
using Api.Rest.IssueBoard.Mapping;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shared.Rest.IssueBoard.Dtos;

namespace Api.Rest.IssueBoard.Controllers;

[ApiController]
[Route("api/[controller]")]
public class IssuesController(IssuesDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var issues = await db.Issues
            .OrderByDescending(i => i.CreatedAt)
            .Select(i => IssueMapper.ToDto(i))
            .ToListAsync();
        return Ok(issues);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var issue = await db.Issues.FindAsync(id);
        if (issue is null) return NotFound();
        return Ok(IssueMapper.ToDto(issue));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateIssueDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var issue = IssueMapper.ToModel(dto);
        db.Issues.Add(issue);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = issue.Id }, IssueMapper.ToDto(issue));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateIssueDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var issue = await db.Issues.FindAsync(id);
        if (issue is null) return NotFound();
        IssueMapper.ApplyUpdate(issue, dto);
        await db.SaveChangesAsync();
        return Ok(IssueMapper.ToDto(issue));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var issue = await db.Issues.FindAsync(id);
        if (issue is null) return NotFound();
        db.Issues.Remove(issue);
        await db.SaveChangesAsync();
        return NoContent();
    }
}

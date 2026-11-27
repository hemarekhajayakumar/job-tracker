using System.Security.Claims;
using JobTracker.Api.Data;
using JobTracker.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc; 
using Microsoft.EntityFrameworkCore;

namespace JobTracker.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/jobs/{jobId:int}/interviews")]
public class InterviewsController : ControllerBase
{
    private readonly AppDbContext _db;

    public InterviewsController(AppDbContext db)
    {
        _db = db;
    }

    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    
    // GET /api/jobs/5/interviews -> all interviews of one job
    [HttpGet]
    public async Task<ActionResult<List<InterviewResponse>>> GetAll(int jobId)
    {
        if (!await JobIsMine(jobId))
        {
            return NotFound();
        }
         var interviews = await _db.Interviews
            .Where(i => i.JobApplicationId == jobId)
            .OrderBy(i => i.ScheduledAt)
            .ToListAsync();
            
        return interviews.Select(ToResponse).ToList();
    }
    
        // POST /api/jobs/5/interviews -> add one interview to job 5
    [HttpPost]
    public async Task<ActionResult<InterviewResponse>> Create(int jobId, InterviewRequest request)
    {
        if (!await JobIsMine(jobId))
        {
            return NotFound();
        }

        var interview = new Interview
        {
            Round = request.Round,
            ScheduledAt = request.ScheduledAt,
            Notes = request.Notes,
            Status = request.Status,
            JobApplicationId = jobId   //  parent id from the URL, never from the client
        };

        _db.Interviews.Add(interview);
        await _db.SaveChangesAsync();

        return Created($"/api/jobs/{jobId}/interviews/{interview.Id}", ToResponse(interview));
    }
    
        // PUT /api/jobs/5/interviews/3 -> edit interview 3 of job 5
    [HttpPut("{id:int}")]
    public async Task<ActionResult<InterviewResponse>> Update(int jobId, int id, InterviewRequest request)
    {
        if (!await JobIsMine(jobId))
        {
            return NotFound();
        }

        var interview = await _db.Interviews
            .FirstOrDefaultAsync(i => i.Id == id && i.JobApplicationId == jobId);

        if (interview == null)
        {
            return NotFound();
        }

        interview.Round = request.Round;
        interview.ScheduledAt = request.ScheduledAt;
        interview.Notes = request.Notes;
        interview.Status = request.Status;

        await _db.SaveChangesAsync();

        return ToResponse(interview);
    }

        // DELETE /api/jobs/5/interviews/3 -> remove interview 3 of job 5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int jobId, int id)
    {
        if (!await JobIsMine(jobId))
        {
            return NotFound();
        }

        var interview = await _db.Interviews
            .FirstOrDefaultAsync(i => i.Id == id && i.JobApplicationId == jobId);

        if (interview == null)
        {
            return NotFound();
        }

        _db.Interviews.Remove(interview);
        await _db.SaveChangesAsync();

        return NoContent();
    }


        // Security: is this job mine? Returns true or false.
    private Task<bool> JobIsMine(int jobId)
    {
        return _db.JobApplications.AnyAsync(job => job.Id == jobId && job.UserId == CurrentUserId);
    }

    // Turns a database row into the JSON shape we send back.
    private static InterviewResponse ToResponse(Interview i)
    {
        return new InterviewResponse(i.Id, i.Round, i.ScheduledAt, i.Notes, i.Status, i.JobApplicationId);
    }
}
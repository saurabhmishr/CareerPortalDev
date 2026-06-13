using JobPortalDev.Data;
using JobPortalDev.Models;
using JobPortalDev.Models.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace JobPortalDev.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JobsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public JobsController(ApplicationDbContext context)
        {
            _context= context;
        }

        [HttpGet]
        public IActionResult GetJobs()
        {
            return Ok(_context.Jobs.ToList());
        }

        [HttpGet("{id}")]
        public IActionResult GetJobById(int id)
        {
            if (id <= 0)
            {
                return BadRequest("Invalid job id.");
            }

            var job = _context.Jobs.FirstOrDefault(x => x.Id == id);

            if (job == null)
            {
                return NotFound($"Job with id {id} was not found.");
            }

            return Ok(job);
        }

        [HttpPost]
        public IActionResult CreateJob(CreateJobRequest request)
        {
            var job = new Job
            {
                Title = request.Title,
                Description = request.Description,
                Location = request.Location,
                PostedDate = DateTime.UtcNow
            };

            _context.Jobs.Add(job);
            _context.SaveChanges();

            return CreatedAtAction(
                nameof(GetJobById),
                new { id = job.Id },
                job);
        }

    }
}
    

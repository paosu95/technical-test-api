using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechnicalTest.Data;
using TechnicalTest.Dtos;
using TechnicalTest.Models;

namespace TechnicalTest.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EnterprisesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EnterprisesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateEnterpriseDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var enterprise = new Enterprise
            {
                Name = dto.Name,
                Nit = dto.Nit,
                Gln = dto.Gln
            };

            _context.Enterprises.Add(enterprise);
            await _context.SaveChangesAsync();

            var response = new EnterpriseResponseDto
            {
                Id = enterprise.Id,
                Name = enterprise.Name,
                Nit = enterprise.Nit,
                Gln = enterprise.Gln
            };

            return CreatedAtAction(nameof(GetById), new { id = enterprise.Id }, response);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var enterprises = await _context.Enterprises
                .Include(e => e.Codes)
                .Select(e => new EnterpriseResponseDto
                {
                    Id = e.Id,
                    Name = e.Name,
                    Nit = e.Nit,
                    Gln = e.Gln,
                    Codes = e.Codes.Select(c => new CodeResponseDto
                    {
                        Id = c.Id,
                        OwnerId = c.OwnerId,
                        Name = c.Name,
                        Description = c.Description
                    }).ToList()
                })
                .ToListAsync();

            return Ok(enterprises);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var enterprise = await _context.Enterprises
                .Include(e => e.Codes)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (enterprise == null)
                return NotFound(new { message = "Enterprise not found" });

            var response = new EnterpriseResponseDto
            {
                Id = enterprise.Id,
                Name = enterprise.Name,
                Nit = enterprise.Nit,
                Gln = enterprise.Gln,
                Codes = enterprise.Codes.Select(c => new CodeResponseDto
                {
                    Id = c.Id,
                    OwnerId = c.OwnerId,
                    Name = c.Name,
                    Description = c.Description
                }).ToList()
            };

            return Ok(response);
        }

        [HttpGet("by-nit/{nit:long}")]
        public async Task<IActionResult> GetByNit(long nit)
        {
            var enterprise = await _context.Enterprises
                .Include(e => e.Codes)
                .FirstOrDefaultAsync(e => e.Nit == nit);

            if (enterprise == null)
                return NotFound(new { message = "Enterprise not found" });

            var response = new EnterpriseResponseDto
            {
                Id = enterprise.Id,
                Name = enterprise.Name,
                Nit = enterprise.Nit,
                Gln = enterprise.Gln,
                Codes = enterprise.Codes.Select(c => new CodeResponseDto
                {
                    Id = c.Id,
                    OwnerId = c.OwnerId,
                    Name = c.Name,
                    Description = c.Description
                }).ToList()
            };

            return Ok(response);
        }

        [HttpPatch("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateEnterpriseDto dto)
        {
            var enterprise = await _context.Enterprises.FindAsync(id);

            if (enterprise == null)
                return NotFound(new { message = "Enterprise not found" });

            if (!string.IsNullOrWhiteSpace(dto.Name))
                enterprise.Name = dto.Name;

            if (dto.Nit.HasValue)
                enterprise.Nit = dto.Nit;

            if (dto.Gln.HasValue)
                enterprise.Gln = dto.Gln.Value;

            await _context.SaveChangesAsync();

            var response = new EnterpriseResponseDto
            {
                Id = enterprise.Id,
                Name = enterprise.Name,
                Nit = enterprise.Nit,
                Gln = enterprise.Gln
            };

            return Ok(response);
        }

        [HttpGet("{id:int}/codes")]
        public async Task<IActionResult> GetCodesByEnterprise(int id)
        {
            var enterprise = await _context.Enterprises
                .Include(e => e.Codes)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (enterprise == null)
                return NotFound(new { message = "Enterprise not found" });

            var codes = enterprise.Codes.Select(c => new CodeResponseDto
            {
                Id = c.Id,
                OwnerId = c.OwnerId,
                Name = c.Name,
                Description = c.Description
            }).ToList();

            return Ok(codes);
        }
    }
}
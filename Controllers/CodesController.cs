using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechnicalTest.Data;
using TechnicalTest.Dtos;
using TechnicalTest.Models;

namespace TechnicalTest.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CodesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CodesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateCodeDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var enterprise = await _context.Enterprises.FindAsync(dto.OwnerId);

            if (enterprise == null)
                return BadRequest(new { message = "Owner enterprise not found" });

            var code = new Code
            {
                OwnerId = dto.OwnerId,
                Name = dto.Name,
                Description = dto.Description
            };

            _context.Codes.Add(code);
            await _context.SaveChangesAsync();

            var response = new CodeResponseDto
            {
                Id = code.Id,
                OwnerId = code.OwnerId,
                Name = code.Name,
                Description = code.Description
            };

            return CreatedAtAction(nameof(GetById), new { id = code.Id }, response);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var codes = await _context.Codes
                .Select(c => new CodeResponseDto
                {
                    Id = c.Id,
                    OwnerId = c.OwnerId,
                    Name = c.Name,
                    Description = c.Description
                })
                .ToListAsync();

            return Ok(codes);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var code = await _context.Codes.FirstOrDefaultAsync(c => c.Id == id);

            if (code == null)
                return NotFound(new { message = "Code not found" });

            var response = new CodeResponseDto
            {
                Id = code.Id,
                OwnerId = code.OwnerId,
                Name = code.Name,
                Description = code.Description
            };

            return Ok(response);
        }

        [HttpPatch("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateCodeDto dto)
        {
            var code = await _context.Codes.FindAsync(id);

            if (code == null)
                return NotFound(new { message = "Code not found" });

            if (dto.OwnerId.HasValue)
            {
                var enterpriseExists = await _context.Enterprises.AnyAsync(e => e.Id == dto.OwnerId.Value);
                if (!enterpriseExists)
                    return BadRequest(new { message = "New owner enterprise not found" });

                code.OwnerId = dto.OwnerId.Value;
            }

            if (!string.IsNullOrWhiteSpace(dto.Name))
                code.Name = dto.Name;

            if (dto.Description != null)
                code.Description = dto.Description;

            await _context.SaveChangesAsync();

            var response = new CodeResponseDto
            {
                Id = code.Id,
                OwnerId = code.OwnerId,
                Name = code.Name,
                Description = code.Description
            };

            return Ok(response);
        }

        [HttpGet("{id:int}/enterprise")]
        public async Task<IActionResult> GetEnterpriseByCodeId(int id)
        {
            var code = await _context.Codes
                .Include(c => c.Owner)
                .ThenInclude(e => e.Codes)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (code == null)
                return NotFound(new { message = "Code not found" });

            var response = new EnterpriseResponseDto
            {
                Id = code.Owner.Id,
                Name = code.Owner.Name,
                Nit = code.Owner.Nit,
                Gln = code.Owner.Gln,
                Codes = code.Owner.Codes.Select(c => new CodeResponseDto
                {
                    Id = c.Id,
                    OwnerId = c.OwnerId,
                    Name = c.Name,
                    Description = c.Description
                }).ToList()
            };

            return Ok(response);
        }
    }
}
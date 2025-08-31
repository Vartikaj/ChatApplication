using ChatApplication.Data;
using ChatApplication.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChatApplication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MemberController : ControllerBase
    {

        private readonly AppDbContext _context;
        public MemberController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<AppUser>>> GetMembers()
        {
            var member = await _context.Users.ToListAsync();
            return Ok(member);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AppUser>> GetMember(int id)
        {
            var member = await _context.Users.FindAsync(id);
            return member;
        }
    }
}

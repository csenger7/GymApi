using GymApi.Models;
using GymApi.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymApi.Controllers
{
    [Route("memberlesson")]
    [ApiController]
    public class MemberLessonController : ControllerBase
    {
        private readonly GymdbContext _context;

        public MemberLessonController(GymdbContext context)
        {
            _context = context;
        }

        [HttpPost("assignLesson")]
        public async Task<IActionResult> AssignLesson(MemberLessonDto dto)
        {
            try
            {
                var member = await _context.Members
                .Include(m => m.Lessons)
                .FirstOrDefaultAsync(m => m.Id == dto.MemberId);

                var lesson = await _context.Lessons
                .FindAsync(dto.LessonId);

                if (member == null || lesson == null)
                {
                    return NotFound(new
                    {
                        message = "A tag vagy az óra nem található.",
                        result = false
                    });
                }

                if (member.Lessons.Any(l => l.Id == dto.LessonId))
                {
                    return Conflict(new
                    {
                        message = "A tag már jelentkezett erre az órára.",
                        result = false
                    });
                }

                member.Lessons.Add(lesson);
                await _context.SaveChangesAsync();

                return StatusCode(201, new
                {
                    message = "Sikeres jelentkezés.",
                    result = true
                });
            }
            catch (Exception)
            {
                return BadRequest(new
                {
                    message = "Hiba történt a jelentkezés során.",
                    result = false
                });
            }
        }

        [HttpDelete("deleteLesson")]
        public async Task<IActionResult> DeleteLesson(
        [FromBody] MemberLessonDto dto)
        {
            try
            {
                var member = await _context.Members
                .Include(m => m.Lessons)
                .FirstOrDefaultAsync(m => m.Id == dto.MemberId);

                var lesson = await _context.Lessons
                .FindAsync(dto.LessonId);

                if (member == null || lesson == null)
                {
                    return NotFound(new
                    {
                        message = "A tag vagy az óra nem található.",
                        result = false
                    });
                }

                if (!member.Lessons.Any(l => l.Id == dto.LessonId))
                {
                    return Conflict(new
                    {
                        message = "A jelentkezés nem létezik.",
                        result = false
                    });
                }

                member.Lessons.Remove(lesson);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "Jelentkezés sikeresen törölve.",
                    result = true
                });
            }
            catch (Exception)
            {
                return BadRequest(new
                {
                    message = "Hiba történt a törlés során.",
                    result = false
                });
            }
        }

        [HttpGet("allMembersAllLessons")]
        public async Task<IActionResult> AllMembersAllLessons()
        {
            try
            {
                var members = await _context.Members
                .Include(m => m.Lessons)
                .ToListAsync();

                return Ok(new
                {
                    message = "Sikeres lekérdezés.",
                    result = members
                });
            }
            catch (Exception)
            {
                return BadRequest(new
                {
                    message = "Hiba történt.",
                    result = false
                });
            }
        }

        [HttpGet("memberAndLessons")]
        public async Task<IActionResult> MemberAndLessons(Guid id)
        {
            try
            {
                var member = await _context.Members
                .Include(m => m.Lessons)
                .FirstOrDefaultAsync(m => m.Id == id);

                if (member == null)
                {
                    return NotFound(new
                    {
                        message = "A tag nem található.",
                        result = false
                    });
                }

                return Ok(new
                {
                    message = "Sikeres lekérdezés.",
                    result = member.Lessons
                });
            }
            catch (Exception)
            {
                return BadRequest(new
                {
                    message = "Hiba történt.",
                    result = false
                });
            }
        }
    }
}
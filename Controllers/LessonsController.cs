using GymApi.Models;
using GymApi.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymApi.Controllers
{
    [Route("lessons")]
    [ApiController]
    public class LessonsController : ControllerBase
    {
        private readonly GymdbContext _context;

        public LessonsController(GymdbContext context)
        {
            _context = context;
        }

        [HttpPost("newLesson")]
        public async Task<IActionResult> NewLesson(NewLessonDto dto)
        {
            try
            {
                var lesson = new Lesson
                {
                    Id = Guid.NewGuid(),
                    Name = dto.Name,
                    Trainer = dto.Trainer,
                    DurationMinutes = dto.DurationMinutes,
                    Level = dto.Level,
                    RegTime = DateTime.Now
                };

                _context.Lessons.Add(lesson);
                await _context.SaveChangesAsync();

                return StatusCode(201, new
                {
                    message = "Óra sikeresen létrehozva.",
                    result = lesson
                });
            }
            catch (Exception)
            {
                return BadRequest(new
                {
                    message = "Hiba történt a létrehozás során.",
                    result = false
                });
            }
        }

        [HttpGet("allLesson")]
        public async Task<IActionResult> AllLesson()
        {
            try
            {
                var lessons = await _context.Lessons.ToListAsync();

                if (lessons.Count == 0)
                {
                    return NotFound(new
                    {
                        message = "Nincsenek órák.",
                        result = false
                    });
                }

                return Ok(new
                {
                    message = "Sikeres lekérdezés.",
                    result = lessons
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

        [HttpGet("byId")]
        public async Task<IActionResult> ById(Guid id)
        {
            try
            {
                var lesson = await _context.Lessons.FindAsync(id);

                if (lesson == null)
                {
                    return NotFound(new
                    {
                        message = "Az óra nem található.",
                        result = false
                    });
                }

                return Ok(new
                {
                    message = "Sikeres lekérdezés.",
                    result = lesson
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

        [HttpPut("update")]
        public async Task<IActionResult> Update(Guid id, UpdateLessonDto dto)
        {
            try
            {
                var lesson = await _context.Lessons.FindAsync(id);

                if (lesson == null)
                {
                    return NotFound(new
                    {
                        message = "Az óra nem található.",
                        result = false
                    });
                }

                lesson.Name = dto.Name;
                lesson.Trainer = dto.Trainer;
                lesson.DurationMinutes = dto.DurationMinutes;
                lesson.Level = dto.Level;

                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "Sikeres módosítás.",
                    result = lesson
                });
            }
            catch (Exception)
            {
                return BadRequest(new
                {
                    message = "Hiba történt a módosítás során.",
                    result = false
                });
            }
        }

        [HttpDelete("deleteLesson")]
        public async Task<IActionResult> DeleteLesson(Guid id)
        {
            try
            {
                var lesson = await _context.Lessons.FindAsync(id);

                if (lesson == null)
                {
                    return NotFound(new
                    {
                        message = "Az óra nem található.",
                        result = false
                    });
                }

                _context.Lessons.Remove(lesson);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "Sikeres törlés.",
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
    }
}
using GymApi.Models;
using GymApi.Models.DTOs;
using Microsoft.AspNetCore.Http;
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
        public async Task<IActionResult> NewLesson([FromBody] NewLessonDto newLessonDto)
        {
            try
            {
                var lesson = new Lesson
                {
                    Id = Guid.NewGuid(),
                    Name = newLessonDto.Name,
                    Trainer = newLessonDto.Trainer,
                    DurationMinutes = newLessonDto.DurationMinutes,
                    Level = newLessonDto.Level,
                    RegTime = DateTime.Now
                };

                await _context.Lessons.AddAsync(lesson);
                await _context.SaveChangesAsync();

                return StatusCode(201, new { message = "Sikeres hozzáadás", result = lesson });
            }
            catch (Exception exception)
            {
                return BadRequest(new { message = exception.Message, result = "" });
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
                    return NotFound(new { message = "Nincs találat", result = "" });
                }

                return Ok(new { message = "Sikeres lekérdezés", result = lessons });
            }
            catch (Exception exception)
            {
                return BadRequest(new { message = exception.Message, result = "" });
            }
        }

        [HttpGet("byId")]
        public async Task<IActionResult> GetById([FromQuery] Guid id)
        {
            try
            {
                var lesson = await _context.Lessons.FindAsync(id);
                if (lesson is null)
                {
                    return NotFound(new { message = "Nincs ilyen óra", result = "" });
                }

                return Ok(new { message = "Sikeres lekérdezés", result = lesson });
            }
            catch (Exception exception)
            {
                return BadRequest(new { message = exception.Message, result = "" });
            }
        }

        [HttpPut("update")]
        public async Task<IActionResult> Update([FromQuery] Guid id, [FromBody] UpdateLessonDto updateLessonDto)
        {
            try
            {
                var lesson = await _context.Lessons.FindAsync(id);
                if (lesson is null)
                {
                    return NotFound(new { message = "Nincs ilyen óra", result = "" });
                }

                lesson.Name = updateLessonDto.Name;
                lesson.Trainer = updateLessonDto.Trainer;
                lesson.DurationMinutes = updateLessonDto.DurationMinutes;
                lesson.Level = updateLessonDto.Level;
                _context.Lessons.Update(lesson);
                await _context.SaveChangesAsync();

                return Ok(new { message = "Sikeres módosítás", result = lesson });
            }
            catch (Exception exception)
            {
                return BadRequest(new { message = exception.Message, result = "" });
            }
        }

        [HttpDelete("deleteLesson")]
        public async Task<IActionResult> DeleteLesson([FromQuery] Guid id)
        {
            try
            {
                var lesson = await _context.Lessons.FindAsync(id);

                if (lesson is null)
                {
                    return NotFound(new { message = "Nincs ilyen óra", result = "" });
                }

                _context.Lessons.Remove(lesson);
                await _context.SaveChangesAsync();
                return Ok(new { message = "Sikeres törlés", result = lesson });
            }
            catch (Exception exception)
            {
                return BadRequest(new { message = exception.Message, result = "" });
            }
        }
    }
}

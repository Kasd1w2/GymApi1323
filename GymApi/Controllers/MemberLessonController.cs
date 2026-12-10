using GymApi.Models;
using GymApi.Models.DTOs;
using Microsoft.AspNetCore.Http;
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
        public async Task<IActionResult> AssignLesson([FromBody] AssignLessonDto assignLessonDto)
        {
            try
            {
                var member = await _context.Members.Include(m => m.Lessons).SingleOrDefaultAsync(m => m.Id == assignLessonDto.MemberId);
                var lesson = await _context.Lessons.FindAsync(assignLessonDto.LessonId);

                if (member is null || lesson is null)
                {
                    return StatusCode(404, new { message = "Hibás tag vagy óra ID", result = "" });
                }

                var isValid = member.Lessons.Any(l => l.Id == assignLessonDto.LessonId);
                if (isValid == false)
                {
                    member.Lessons.Add(lesson);
                    await _context.SaveChangesAsync();
                    return Ok(new { message = "Sikeres összerendelés", result = "" });
                }

                return Conflict(new { message = "Erre az órára már jelentkezett a tag", result = "" });
            }
            catch (Exception exception)
            {
                return BadRequest(new { message = exception.Message, result = "" });
            }
        }

        [HttpDelete("deleteLesson")]
        public async Task<IActionResult> DeleteLesson([FromBody] DeleteLessonDto deleteLessonDto)
        {
            try
            {
                var member = await _context.Members.Include(m => m.Lessons).SingleOrDefaultAsync(m => m.Id == deleteLessonDto.MemberId);

                var lesson = await _context.Lessons.FindAsync(deleteLessonDto.LessonId);

                if (member is null || lesson is null)
                {
                    return StatusCode(404, new { message = "Hibás tag vagy óra ID", result = "" });
                }

                var isValid = member.Lessons.Any(l => l.Id == deleteLessonDto.LessonId);

                if (isValid)
                {
                    member.Lessons.Remove(lesson);
                    await _context.SaveChangesAsync();

                    return Ok(new { message = "Sikeres törlés", result = "" });
                }

                return Conflict(new { message = "Erre az órára nem jelentkezett a tag", result = "" });
            }
            catch (Exception exception)
            {
                return BadRequest(new { message = exception.Message, result = "" });
            }
        }

        [HttpGet("allMembersAllLessons")]
        public async Task<IActionResult> AllMembersAllLessons()
        {
            try
            {
                var members = await _context.Members.Include(m => m.Lessons).Select(m => new { Tag = m,Orak = m.Lessons }).ToListAsync();

                if (members.Count == 0)
                {
                    return NotFound(new { message = "Nincs találat", result = "" });
                }

                return Ok(new { message = "Sikeres lekérdezés", result = members });
            }
            catch (Exception exception)
            {
                return BadRequest(new { message = exception.Message, result = "" });
            }
        }

        [HttpGet("memberAndLessons")]
        public async Task<IActionResult> MemberAndLessons([FromQuery] Guid id)
        {
            try
            {
                var member = await _context.Members.Include(m => m.Lessons).Select(m => new {Id = m.Id,Name = m.Name,Lessons = m.Lessons.ToList() }).FirstOrDefaultAsync(m => m.Id == id);

                if (member is null)
                {
                    return NotFound(new { message = "Nincs találat", result = "" });
                }

                return Ok(new { message = "Sikeres lekérdezés", result = member });
            }
            catch (Exception exception)
            {
                return BadRequest(new { message = exception.Message, result = "" });
            }
        }
    }
}

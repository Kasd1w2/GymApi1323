namespace GymApi.Models.DTOs;

// Tag és óra összerendeléséhez / az összerendelés törléséhez
public class NewMemberLessonDto
{
    public Guid MemberId { get; set; }
    public Guid LessonId { get; set; }
}

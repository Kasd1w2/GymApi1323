namespace GymApi.Models.DTOs
{
    public class DeleteLessonDto
    {
        public Guid MemberId { get; set; }
        public Guid LessonId { get; set; }
    }
}

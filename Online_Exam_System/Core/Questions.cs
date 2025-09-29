namespace Online_Exam_System.Core
{
    public class Question
    {
        public long QuestionId { get; set; } //PK
        public Exam Exam { get; set; } //NP
        public long ExamId { get; set; } //FK
        public string Title { get; set; }
        public Type type { get; set; }
       // public TextReader content { get; set; }
        public DateTime CreatedAt { get; set; }

    }

    public enum Type
    {

    }
}

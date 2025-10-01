namespace Online_Exam_System.Core
{
    public class Answer
    {
        public long AnswerId { get; set; } //PK
        public ExamAttempt ExamAttempt { get; set; } //NP
        public long AttemptId { get; set; } //FK
        public Question Question { get; set; }  //NP
        public long QuestionId { get; set; } //FK
       
        public List<int> SeChoice {get; set; }
        public bool IsCorrect { get; set; }
        public DateTime AnswerTime { get; set; }
    }
}

namespace Online_Exam_System.Core
{
    public class ExamAttempt
    {
        public long ExamAttemptId { get; set; } //PK
        public User User { get; set; } //NP
        public long UserId { get; set; } //FK
        public Exam Exam { get; set; } //NP
        public long ExamId { get; set; } //FK
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public int Score { get; set; }
        public int CorrectAnswers { get; set; }
        public int TotalQuestions { get; set; }
        public bool IsCompleted { get; set; }
        public int TimeSpent { get; set; }
        public bool IsHighstScore { get; set; }
    }
}

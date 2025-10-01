namespace Online_Exam_System.Core
{
    public class Exam
    {
        public long ExamId { get; set; } //PK
        public Category Category { get; set; } //Navigational Property  
        public long CatigoryId { get; set; } //FK
        public string ExamTitle { get; set; }
        public string Icon { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int Duration { get; set; }
        public int NumberOfQuestions { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Status { get; set; }



    }

    public enum Status
    {
        Active,
        Inactive,
    }


}

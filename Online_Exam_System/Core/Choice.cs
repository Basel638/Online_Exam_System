namespace Online_Exam_System.Core
{
    public class Choice
    {
        public long ChoiceId    { get; set; } //PK
        public Question Question { get; set; } //NP
        public long QuestionId { get; set; } //FK
       
        public string Content { get; set; }
        public string Image {  get; set; }
        public bool IsCorrect { get; set; }
        public int OrderIndex { get; set; }
    }
}

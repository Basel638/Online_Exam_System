namespace Online_Exam_System.Core
{
    public class Category
    {
        public long CategoryId {  get; set; }
        public string Name { get; set; }
        public string Icon { get; set; }
        public DateTime CreatedAt { get; set; }
        public int ActiveExamsCount { get; set; }

    }
}

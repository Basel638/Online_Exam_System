namespace Online_Exam_System.Core
{
    public class User
    {
       public long UserId { get; set; } //PK
        public string UserName { get; set; } //UK
        public string UserEmail { get; set; } //UK
        public string Password { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PhoneNumber   { get; set; }
        public string PorfileImage { get; set; }
        public bool RememberMe { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Role { get; set; }


    }

    public enum Role { }
}

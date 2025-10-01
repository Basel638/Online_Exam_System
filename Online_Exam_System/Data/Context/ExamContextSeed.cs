using Online_Exam_System.Core;
using System.Text.Json;

namespace Online_Exam_System.Data.Context
{
    public class ExamContextSeed
    {

        public async static Task SeedAsync(ExamContext _examContext)
        {
            if (_examContext.Categories.Count() == 0)
            {

                var categoryData = File.ReadAllText("../Online_Exam_System/Data/DataSeed/categorydata.json");

                var categories = JsonSerializer.Deserialize<List<Category>>(categoryData);

                if (categories?.Count > 0)
                {


                    foreach (var category in categories)
                    {
                        _examContext.Categories.Add(category);
                    }

                }

            }

            if (_examContext.Users.Count() == 0)
            {

                var usersData = File.ReadAllText("../Online_Exam_System/Data/DataSeed/usersData.json");

                var Users = JsonSerializer.Deserialize<List<User>>(usersData);

                if (Users?.Count > 0)
                {


                    foreach (var user in Users)
                    {
                        _examContext.Users.Add(user);
                    }

                }

            }

            if (_examContext.Exams.Count() == 0)
            {

                var ExamData = File.ReadAllText("../Online_Exam_System/Data/DataSeed/Exams.json");

                var Exams = JsonSerializer.Deserialize<List<Exam>>(ExamData);

                if (Exams?.Count > 0)
                {


                    foreach (var exam in Exams)
                    {
                        _examContext.Exams.Add(exam);
                    }

                }

            }


            if (_examContext.ExamAttempts.Count() == 0)
            {

                var ExamAttemptsData = File.ReadAllText("../Online_Exam_System/Data/DataSeed/ExamAttempts.json");

                var ExamAttempts = JsonSerializer.Deserialize<List<ExamAttempt>>(ExamAttemptsData);

                if (ExamAttempts?.Count > 0)
                {


                    foreach (var examAttempt in ExamAttempts)
                    {
                        _examContext.ExamAttempts.Add(examAttempt);
                    }

                }

            }

            if (_examContext.Questions.Count() == 0)
            {

                var QuestionsData = File.ReadAllText("../Online_Exam_System/Data/DataSeed/Questions.json");

                var Questions = JsonSerializer.Deserialize<List<Question>>(QuestionsData);

                if (Questions?.Count > 0)
                {


                    foreach (var question in Questions)
                    {
                        _examContext.Questions.Add(question);
                    }

                }

            }


            if (_examContext.Answers.Count() == 0)
            {

                var AnswersData = File.ReadAllText("../Online_Exam_System/Data/DataSeed/Answers.json");

                var Answers = JsonSerializer.Deserialize<List<Answer>>(AnswersData);

                if (Answers?.Count > 0)
                {


                    foreach (var answer in Answers)
                    {
                        _examContext.Answers.Add(answer);
                    }

                }

            }

            if (_examContext.Choices.Count() == 0)
            {

                var ChoicesData = File.ReadAllText("../Online_Exam_System/Data/DataSeed/Choices.json");

                var Choices = JsonSerializer.Deserialize<List<Choice>>(ChoicesData);

                if (Choices?.Count > 0)
                {


                    foreach (var choice in Choices)
                    {
                        _examContext.Choices.Add(choice);
                    }

                }

            }


            await _examContext.SaveChangesAsync();
        }
    }
}

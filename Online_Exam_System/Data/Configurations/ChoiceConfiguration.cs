using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Online_Exam_System.Core;

namespace Online_Exam_System.Data.Configurations
{
    public class ChoiceConfiguration : IEntityTypeConfiguration<Choice>
    {
        public void Configure(EntityTypeBuilder<Choice> builder)
        {
            builder.HasOne(c => c.Question).WithMany()
                    .HasForeignKey(c => c.QuestionId);


        }
    }
}

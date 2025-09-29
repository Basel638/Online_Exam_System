using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Online_Exam_System.Core;

namespace Online_Exam_System.Data.Configurations
{
    public class ExamAttemptConfiguration : IEntityTypeConfiguration<ExamAttempt>
    {
        public void Configure(EntityTypeBuilder<ExamAttempt> builder)
        {
            builder.HasOne(E => E.User).WithMany()
                   .HasForeignKey(e => e.UserId);
            builder.HasOne(E=>E.Exam).WithMany()
                   .HasForeignKey(e=>e.ExamId);
        }
    }
}

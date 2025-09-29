
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Online_Exam_System.Core;

namespace Online_Exam_System.Data.Configurations
{
    public class ExamConfiguration : IEntityTypeConfiguration<Exam>
    {
        public void Configure(EntityTypeBuilder<Exam> builder)
        {
            builder.HasOne(e => e.Category)
                   .WithMany()
                   .HasForeignKey(e => e.CatigoryId); 
        }
    }
}

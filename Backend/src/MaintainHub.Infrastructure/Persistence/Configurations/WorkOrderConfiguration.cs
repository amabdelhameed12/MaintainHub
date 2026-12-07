using MaintainHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MaintainHub.Infrastructure.Persistence.Configurations;

public class WorkOrderConfiguration : IEntityTypeConfiguration<WorkOrder>
{
    public void Configure(EntityTypeBuilder<WorkOrder> builder)
    {
        builder.Property(w => w.Title).IsRequired().HasMaxLength(200);
        builder.Property(w => w.Description).HasMaxLength(2000);
        builder.Property(w => w.Type).HasConversion<string>().HasMaxLength(20);
        builder.Property(w => w.Priority).HasConversion<string>().HasMaxLength(20);
        builder.Property(w => w.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(w => w.Source).HasConversion<string>().HasMaxLength(30);
        builder.Property(w => w.ReporterName).HasMaxLength(150);
        builder.Property(w => w.ReporterContact).HasMaxLength(150);
        builder.Property(w => w.ResolutionNotes).HasMaxLength(2000);
        builder.Property(w => w.RejectionReason).HasMaxLength(500);
        builder.Property(w => w.RowVersion).IsRowVersion();

        builder.HasOne(w => w.Asset)
            .WithMany(a => a.WorkOrders)
            .HasForeignKey(w => w.AssetId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(w => w.AssignedToUser)
            .WithMany(u => u.AssignedWorkOrders)
            .HasForeignKey(w => w.AssignedToUserId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(w => w.PmSchedule)
            .WithMany(p => p.GeneratedWorkOrders)
            .HasForeignKey(w => w.PmScheduleId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(w => w.Status);
        builder.HasIndex(w => w.DueAtUtc);

        builder.HasQueryFilter(w => !w.IsDeleted);
    }
}

public class WorkOrderStatusHistoryConfiguration : IEntityTypeConfiguration<WorkOrderStatusHistory>
{
    public void Configure(EntityTypeBuilder<WorkOrderStatusHistory> builder)
    {
        builder.Property(h => h.FromStatus).HasConversion<string>().HasMaxLength(20);
        builder.Property(h => h.ToStatus).HasConversion<string>().HasMaxLength(20);
        builder.Property(h => h.ChangedBy).HasMaxLength(150);

        builder.HasOne(h => h.WorkOrder)
            .WithMany(w => w.StatusHistory)
            .HasForeignKey(h => h.WorkOrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasQueryFilter(h => !h.IsDeleted && !h.WorkOrder.IsDeleted);
    }
}

public class WorkOrderCommentConfiguration : IEntityTypeConfiguration<WorkOrderComment>
{
    public void Configure(EntityTypeBuilder<WorkOrderComment> builder)
    {
        builder.Property(c => c.Body).IsRequired().HasMaxLength(2000);

        builder.HasOne(c => c.WorkOrder)
            .WithMany(w => w.Comments)
            .HasForeignKey(c => c.WorkOrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(c => c.User)
            .WithMany()
            .HasForeignKey(c => c.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(c => !c.IsDeleted && !c.WorkOrder.IsDeleted && !c.User.IsDeleted);
    }
}

public class WorkOrderAttachmentConfiguration : IEntityTypeConfiguration<WorkOrderAttachment>
{
    public void Configure(EntityTypeBuilder<WorkOrderAttachment> builder)
    {
        builder.Property(a => a.Kind).HasConversion<string>().HasMaxLength(20);
        builder.Property(a => a.FileName).IsRequired().HasMaxLength(255);
        builder.Property(a => a.StoragePath).IsRequired().HasMaxLength(500);
        builder.Property(a => a.ContentType).HasMaxLength(100);

        builder.HasOne(a => a.WorkOrder)
            .WithMany(w => w.Attachments)
            .HasForeignKey(a => a.WorkOrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasQueryFilter(a => !a.IsDeleted && !a.WorkOrder.IsDeleted);
    }
}

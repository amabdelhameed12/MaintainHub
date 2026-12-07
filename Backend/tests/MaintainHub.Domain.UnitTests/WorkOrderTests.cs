using FluentAssertions;
using MaintainHub.Domain.Common;
using MaintainHub.Domain.Entities;
using MaintainHub.Domain.Enums;
using Xunit;

namespace MaintainHub.Domain.UnitTests;

public class WorkOrderTests
{
    private static WorkOrder CreateSample(WorkOrderPriority priority = WorkOrderPriority.Medium) =>
        WorkOrder.Create("Fix the AC", "It's leaking", WorkOrderType.Corrective, priority,
            WorkOrderSource.InternalApp, assetId: 1, reporterName: null, reporterContact: null,
            createdAtUtc: DateTime.UtcNow);

    [Fact]
    public void Create_sets_status_to_new_and_records_history()
    {
        var workOrder = CreateSample();

        workOrder.Status.Should().Be(WorkOrderStatus.New);
        workOrder.StatusHistory.Should().ContainSingle(h => h.ToStatus == WorkOrderStatus.New);
    }

    [Theory]
    [InlineData(WorkOrderPriority.Critical, 4)]
    [InlineData(WorkOrderPriority.High, 24)]
    public void Create_sets_due_date_according_to_sla(WorkOrderPriority priority, int hours)
    {
        var now = DateTime.UtcNow;
        var workOrder = CreateSample(priority);

        workOrder.DueAtUtc.Should().BeCloseTo(now.AddHours(hours), TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Assign_then_start_moves_through_in_progress()
    {
        var workOrder = CreateSample();

        workOrder.Assign(userId: 10, changedBy: "supervisor@maintainhub.demo");
        workOrder.Status.Should().Be(WorkOrderStatus.Assigned);

        workOrder.Start(changedBy: "technician@maintainhub.demo");
        workOrder.Status.Should().Be(WorkOrderStatus.InProgress);
        workOrder.StartedAtUtc.Should().NotBeNull();
    }

    [Fact]
    public void Cannot_start_a_work_order_that_was_never_assigned()
    {
        var workOrder = CreateSample();

        var act = () => workOrder.Start("technician@maintainhub.demo");

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Full_happy_path_reaches_closed()
    {
        var workOrder = CreateSample();

        workOrder.Assign(10, "supervisor");
        workOrder.Start("technician");
        workOrder.Complete("Replaced the filter", "technician");
        workOrder.Close("supervisor");

        workOrder.Status.Should().Be(WorkOrderStatus.Closed);
        workOrder.ClosedAtUtc.Should().NotBeNull();
        workOrder.StatusHistory.Should().HaveCount(5); // New, Assigned, InProgress, Completed, Closed
    }

    [Fact]
    public void Reject_requires_a_reason()
    {
        var workOrder = CreateSample();

        var act = () => workOrder.Reject(string.Empty, "supervisor");

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Cannot_cancel_a_closed_work_order()
    {
        var workOrder = CreateSample();
        workOrder.Assign(10, "supervisor");
        workOrder.Start("technician");
        workOrder.Complete(null, "technician");
        workOrder.Close("supervisor");

        var act = () => workOrder.Cancel("supervisor");

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void IsOverdue_is_false_once_closed_even_past_due_date()
    {
        var workOrder = CreateSample(WorkOrderPriority.Critical);
        workOrder.Assign(10, "supervisor");
        workOrder.Start("technician");
        workOrder.Complete(null, "technician");
        workOrder.Close("supervisor");

        workOrder.IsOverdue(DateTime.UtcNow.AddDays(10)).Should().BeFalse();
    }
}

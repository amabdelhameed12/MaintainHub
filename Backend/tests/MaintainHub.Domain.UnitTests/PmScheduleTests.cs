using FluentAssertions;
using MaintainHub.Domain.Entities;
using MaintainHub.Domain.Enums;
using Xunit;

namespace MaintainHub.Domain.UnitTests;

public class PmScheduleTests
{
    [Theory]
    [InlineData(PmFrequency.Daily, 1)]
    [InlineData(PmFrequency.Weekly, 7)]
    public void AdvanceToNextRun_adds_the_right_number_of_days(PmFrequency frequency, int expectedDays)
    {
        var schedule = new PmSchedule { Frequency = frequency, NextRunAtUtc = DateTime.UtcNow };
        var from = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        schedule.AdvanceToNextRun(from);

        schedule.NextRunAtUtc.Should().Be(from.AddDays(expectedDays));
        schedule.LastRunAtUtc.Should().Be(from);
    }

    [Fact]
    public void AdvanceToNextRun_handles_monthly_frequency()
    {
        var schedule = new PmSchedule { Frequency = PmFrequency.Monthly };
        var from = new DateTime(2026, 1, 31, 0, 0, 0, DateTimeKind.Utc);

        schedule.AdvanceToNextRun(from);

        schedule.NextRunAtUtc.Should().Be(from.AddMonths(1));
    }

    [Fact]
    public void Deactivate_sets_is_active_false()
    {
        var schedule = new PmSchedule { IsActive = true };

        schedule.Deactivate();

        schedule.IsActive.Should().BeFalse();
    }
}

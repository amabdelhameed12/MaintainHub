namespace MaintainHub.Application.DTOs.Dashboard;

public record DashboardSummaryDto(
    int OpenWorkOrders,
    int OverdueWorkOrders,
    int CompletedThisMonth,
    int OperationalAssets,
    int UnderMaintenanceAssets,
    int OutOfServiceAssets,
    List<StatusCountDto> ByStatus,
    List<PriorityCountDto> ByPriority,
    List<MonthlyTrendDto> CompletedByMonth);

public record StatusCountDto(string Status, int Count);

public record PriorityCountDto(string Priority, int Count);

public record MonthlyTrendDto(string Month, int Count);

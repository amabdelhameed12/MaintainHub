// Maps domain values to the badge colour classes defined in styles.scss so
// every page shows the same status in the same colour.

export function workOrderStatusClass(status: string): string {
  switch (status) {
    case 'New':
      return 'badge status-purple';
    case 'Assigned':
      return 'badge status-info';
    case 'InProgress':
      return 'badge status-warn';
    case 'OnHold':
      return 'badge status-default';
    case 'Completed':
    case 'Closed':
      return 'badge status-ok';
    case 'Rejected':
    case 'Cancelled':
      return 'badge status-danger';
    default:
      return 'badge status-default';
  }
}

export function priorityClass(priority: string): string {
  switch (priority) {
    case 'Critical':
      return 'badge status-danger';
    case 'High':
      return 'badge status-warn';
    case 'Medium':
      return 'badge status-info';
    default:
      return 'badge status-default';
  }
}

export function assetStatusClass(status: string): string {
  switch (status) {
    case 'Operational':
      return 'badge status-ok';
    case 'UnderMaintenance':
      return 'badge status-warn';
    case 'OutOfService':
      return 'badge status-danger';
    default:
      return 'badge status-default';
  }
}

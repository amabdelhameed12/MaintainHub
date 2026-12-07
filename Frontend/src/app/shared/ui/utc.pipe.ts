import { Pipe, PipeTransform } from '@angular/core';

// The API stores times in UTC but SQL Server hands them back without a zone
// marker, so the browser would read them as local time. This pipe treats a
// value with no zone as UTC before it reaches the date pipe.
@Pipe({ name: 'utc', standalone: true })
export class UtcPipe implements PipeTransform {
  transform(value: string | null | undefined): Date | null {
    if (!value) return null;
    const hasZone = /([zZ]|[+-]\d{2}:?\d{2})$/.test(value);
    return new Date(hasZone ? value : `${value}Z`);
  }
}

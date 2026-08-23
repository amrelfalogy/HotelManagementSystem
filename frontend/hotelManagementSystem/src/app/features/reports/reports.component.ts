import { Component } from '@angular/core';
import { CommonModule, CurrencyPipe } from '@angular/common';
import {
  FormBuilder,
  FormControl,
  FormGroup,
  ReactiveFormsModule,
  Validators,
} from '@angular/forms';
import { finalize, forkJoin, Subscription } from 'rxjs';
import {
  OccupancyRoom,
  RevenueReport,
  TopRoom,
} from '../../core/models/report';
import { ReportService } from '../../core/services/report.service';
import { HotelHubService } from '../../core/services/hotel-hub.service';

@Component({
  selector: 'app-reports',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, CurrencyPipe],
  templateUrl: './reports.component.html',
  styleUrl: './reports.component.css',
})
export class ReportsComponent {
  isLoading = false;
  errorMessage = '';
  readonly take = 5;

  topRooms: TopRoom[] = [];
  revenueReport: RevenueReport | null = null;
  occupancyRooms: OccupancyRoom[] = [];

  readonly filterForm: FormGroup<{
    from: FormControl<string>;
    to: FormControl<string>;
  }>;
  private readonly subscriptions = new Subscription();

  constructor(
    private formBuilder: FormBuilder,
    private reportService: ReportService,
    private hotelHubService: HotelHubService,
  ) {
    const today = new Date();
    const monthStart = new Date(today.getFullYear(), today.getMonth(), 1);
    const monthEnd = new Date(today.getFullYear(), today.getMonth() + 1, 0);

    this.filterForm = this.formBuilder.nonNullable.group({
      from: [this.toInputDate(monthStart), Validators.required],
      to: [this.toInputDate(monthEnd), Validators.required],
    });
  }

  ngOnInit(): void {
    this.loadReports();
    this.subscriptions.add(
      this.hotelHubService.events$.subscribe((event) => {
        if (event.name.startsWith('Reservation')) {
          this.loadReports();
        }
      }),
    );
  }

  ngOnDestroy(): void {
    this.subscriptions.unsubscribe();
  }

  loadReports(): void {
    this.errorMessage = '';
    if (this.filterForm.invalid) {
      this.filterForm.markAllAsTouched();
      return;
    }

    const { from, to } = this.filterForm.getRawValue();
    if (to <= from) {
      this.errorMessage = 'The to date must be after the from date.';
      return;
    }

    this.isLoading = true;
    forkJoin({
      topRooms: this.reportService.getTopRooms(this.take),
      revenue: this.reportService.getRevenue(from, to),
      occupancy: this.reportService.getOccupancy(from, to),
    })
      .pipe(finalize(() => (this.isLoading = false)))
      .subscribe({
        next: ({ topRooms, revenue, occupancy }) => {
          this.topRooms = topRooms;
          this.revenueReport = revenue;
          this.occupancyRooms = occupancy;
        },
        error: (error: { error?: { message?: string }; status?: number }) => {
          this.errorMessage = this.getErrorMessage(error);
        },
      });
  }

  private toInputDate(value: Date): string {
    return value.toISOString().slice(0, 10);
  }

  private getErrorMessage(error: {
    error?: { message?: string };
    status?: number;
  }): string {
    return (
      error.error?.message ||
      (error.status === 0
        ? 'The server is unavailable.'
        : 'Could not load reports.')
    );
  }
}

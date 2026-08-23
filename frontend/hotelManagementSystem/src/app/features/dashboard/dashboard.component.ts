import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { RoomService } from '../../core/services/room.service';
import { ReservationService } from '../../core/services/reservation.service';
import { HotelHubService } from '../../core/services/hotel-hub.service';
import { finalize, Subscription } from 'rxjs';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.css',
})
export class DashboardComponent {
  roomCount = 0;
  availableRoomCount = 0;
  reservationCount = 0;
  isLoading = false;
  errorMessage = '';
  private subscriptions = new Subscription();

  constructor(
    private roomService: RoomService,
    private reservationService: ReservationService,
    private hotelHubService: HotelHubService,
  ) {}

  ngOnInit(): void {
    this.loadCounts();
    this.subscriptions.add(
      this.hotelHubService.events$.subscribe(() => this.loadCounts()),
    );
  }

  ngOnDestroy(): void {
    this.subscriptions.unsubscribe();
  }

  private loadCounts(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.roomService.getRooms().subscribe({
      next: (rooms) => (this.roomCount = rooms.length),
      error: (error) => (this.errorMessage = this.getErrorMessage(error)),
    });
    this.roomService.getAvailableRooms().subscribe({
      next: (rooms) => (this.availableRoomCount = rooms.length),
      error: (error) => (this.errorMessage = this.getErrorMessage(error)),
    });
    this.reservationService
      .getReservations()
      .pipe(finalize(() => (this.isLoading = false)))
      .subscribe({
        next: (reservations) => (this.reservationCount = reservations.length),
        error: (error) => (this.errorMessage = this.getErrorMessage(error)),
      });
  }

  private getErrorMessage(error: {
    error?: { message?: string };
    status?: number;
  }): string {
    return (
      error.error?.message ||
      (error.status === 0
        ? 'The server is unavailable.'
        : 'Could not load dashboard data.')
    );
  }
}

import { CurrencyPipe, DatePipe } from '@angular/common';
import { Component } from '@angular/core';
import { FormBuilder, FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { finalize } from 'rxjs';
import { Reservation, ReservationFilters } from '../../core/models/reservation';
import { Room } from '../../core/models/room';
import { ReservationService } from '../../core/services/reservation.service';
import { RoomService } from '../../core/services/room.service';

@Component({ selector: 'app-reservations', standalone: true, imports: [ReactiveFormsModule, CurrencyPipe, DatePipe], templateUrl: './reservations.component.html', styleUrl: './reservations.component.css' })
export class ReservationsComponent {
  reservations: Reservation[] = [];
  rooms: Room[] = [];
  isLoading = false;
  isSaving = false;
  errorMessage = '';
  successMessage = '';
  readonly filtersForm: FormGroup<{ guestName: FormControl<string>; roomNumber: FormControl<string>; checkInDate: FormControl<string>; checkOutDate: FormControl<string>; status: FormControl<string> }>;
  readonly reservationForm: FormGroup<{ roomId: FormControl<number>; guestName: FormControl<string>; checkInDate: FormControl<string>; checkOutDate: FormControl<string> }>;

  constructor(private formBuilder: FormBuilder, private reservationService: ReservationService, private roomService: RoomService) {
    this.filtersForm = this.formBuilder.nonNullable.group({ guestName: [''], roomNumber: [''], checkInDate: [''], checkOutDate: [''], status: [''] });
    this.reservationForm = this.formBuilder.nonNullable.group({ roomId: [0, [Validators.required, Validators.min(1)]], guestName: ['', Validators.required], checkInDate: ['', Validators.required], checkOutDate: ['', Validators.required] });
    this.loadReservations();
    this.loadRooms();
  }
  loadReservations(): void { this.isLoading = true; this.reservationService.getReservations(this.filtersForm.getRawValue() as ReservationFilters).pipe(finalize(() => this.isLoading = false)).subscribe({ next: reservations => this.reservations = reservations, error: error => this.errorMessage = this.getError(error) }); }
  loadRooms(): void { this.roomService.getAvailableRooms().subscribe({ next: rooms => this.rooms = rooms }); }
  create(): void { if (this.reservationForm.invalid) { this.reservationForm.markAllAsTouched(); return; } this.isSaving = true; this.errorMessage = ''; this.reservationService.createReservation(this.reservationForm.getRawValue()).pipe(finalize(() => this.isSaving = false)).subscribe({ next: () => { this.successMessage = 'Reservation created successfully.'; this.reservationForm.reset({ roomId: 0, guestName: '', checkInDate: '', checkOutDate: '' }); this.loadReservations(); this.loadRooms(); }, error: error => this.errorMessage = this.getError(error) }); }
  cancel(reservation: Reservation): void { if (reservation.status === 'Cancelled' || !confirm(`Cancel reservation for ${reservation.guestName}?`)) return; this.reservationService.cancelReservation(reservation.id).subscribe({ next: () => { this.successMessage = 'Reservation cancelled.'; this.loadReservations(); this.loadRooms(); }, error: error => this.errorMessage = this.getError(error) }); }
  private getError(error: { error?: { message?: string }; status?: number }): string { return error.error?.message || (error.status === 0 ? 'The server is unavailable.' : 'The reservation operation failed.'); }
}

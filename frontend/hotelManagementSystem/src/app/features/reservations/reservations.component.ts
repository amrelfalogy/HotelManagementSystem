import { CurrencyPipe, DatePipe } from '@angular/common';
import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  AbstractControl,
  FormBuilder,
  FormControl,
  FormGroup,
  ReactiveFormsModule,
  ValidationErrors,
  Validators,
} from '@angular/forms';
import { finalize, Subscription } from 'rxjs';
import { Reservation, ReservationFilters } from '../../core/models/reservation';
import { Room } from '../../core/models/room';
import { HotelHubService } from '../../core/services/hotel-hub.service';
import { ReservationService } from '../../core/services/reservation.service';
import { RoomService } from '../../core/services/room.service';

@Component({
  selector: 'app-reservations',
  standalone: true,
  imports: [ReactiveFormsModule, CurrencyPipe, DatePipe, CommonModule],
  templateUrl: './reservations.component.html',
  styleUrl: './reservations.component.css',
})
export class ReservationsComponent {
  reservations: Reservation[] = [];
  rooms: Room[] = [];
  isLoading = false;
  isLoadingRooms = false;
  isSaving = false;
  errorMessage = '';
  successMessage = '';
  today = new Date().toISOString().slice(0, 10);

  filtersForm: FormGroup<{
    guestName: FormControl<string>;
    roomNumber: FormControl<string>;
    checkInDate: FormControl<string>;
    checkOutDate: FormControl<string>;
    status: FormControl<string>;
  }>;

  reservationForm: FormGroup<{
    roomId: FormControl<number>;
    guestName: FormControl<string>;
    checkInDate: FormControl<string>;
    checkOutDate: FormControl<string>;
  }>;

  private subscriptions = new Subscription();

  constructor(
    private formBuilder: FormBuilder,
    private reservationService: ReservationService,
    private roomService: RoomService,
    private hotelHubService: HotelHubService,
  ) {
    this.filtersForm = this.formBuilder.nonNullable.group({
      guestName: [''],
      roomNumber: [''],
      checkInDate: [''],
      checkOutDate: [''],
      status: [''],
    });

    this.reservationForm = this.formBuilder.nonNullable.group(
      {
        roomId: [
          { value: 0, disabled: true },
          [Validators.required, Validators.min(1)],
        ],
        guestName: ['', Validators.required],
        checkInDate: [
          '',
          [Validators.required, ReservationsComponent.notPastValidator],
        ],
        checkOutDate: ['', Validators.required],
      },
      { validators: this.dateRangeValidator },
    );
  }

  ngOnInit(): void {
    this.loadReservations();

    this.subscriptions.add(
      this.reservationForm.controls.checkInDate.valueChanges.subscribe(() =>
        this.onDatesChanged(),
      ),
    );
    this.subscriptions.add(
      this.reservationForm.controls.checkOutDate.valueChanges.subscribe(() =>
        this.onDatesChanged(),
      ),
    );
    this.subscriptions.add(
      this.hotelHubService.events$.subscribe((event) => {
        if (
          event.name.startsWith('Reservation') ||
          event.name.startsWith('Room')
        ) {
          this.loadReservations();
          this.loadAvailableRooms();
        }
      }),
    );
  }

  ngOnDestroy(): void {
    this.subscriptions.unsubscribe();
  }

  loadReservations(): void {
    this.isLoading = true;
    this.reservationService
      .getReservations(this.filtersForm.getRawValue() as ReservationFilters)
      .pipe(finalize(() => (this.isLoading = false)))
      .subscribe({
        next: (reservations) => (this.reservations = reservations),
        error: (error) => (this.errorMessage = this.getError(error)),
      });
  }

  loadAvailableRooms(): void {
    const { checkInDate, checkOutDate } = this.reservationForm.getRawValue();

    if (
      !checkInDate ||
      !checkOutDate ||
      this.reservationForm.controls.checkInDate.invalid ||
      this.reservationForm.controls.checkOutDate.invalid ||
      this.reservationForm.errors
    ) {
      this.rooms = [];
      return;
    }

    this.isLoadingRooms = true;
    this.roomService
      .getAvailableRooms({ from: checkInDate, to: checkOutDate })
      .pipe(finalize(() => (this.isLoadingRooms = false)))
      .subscribe({
        next: (rooms) => (this.rooms = rooms),
        error: (error) => (this.errorMessage = this.getError(error)),
      });
  }

  create(): void {
    if (this.reservationForm.invalid) {
      this.reservationForm.markAllAsTouched();
      return;
    }

    this.isSaving = true;
    this.errorMessage = '';
    this.reservationService
      .createReservation(this.reservationForm.getRawValue())
      .pipe(finalize(() => (this.isSaving = false)))
      .subscribe({
        next: () => {
          this.successMessage = 'Reservation created successfully.';
          this.reservationForm.reset({
            roomId: 0,
            guestName: '',
            checkInDate: '',
            checkOutDate: '',
          });
          this.rooms = [];
          this.loadReservations();
        },
        error: (error) => (this.errorMessage = this.getError(error)),
      });
  }

  cancel(reservation: Reservation): void {
    if (
      reservation.status === 'Cancelled' ||
      !confirm(`Cancel reservation for ${reservation.guestName}?`)
    ) {
      return;
    }

    this.reservationService.cancelReservation(reservation.id).subscribe({
      next: () => {
        this.successMessage = 'Reservation cancelled.';
        this.loadReservations();
        this.loadAvailableRooms();
      },
      error: (error) => (this.errorMessage = this.getError(error)),
    });
  }

  private onDatesChanged(): void {
    this.reservationForm.updateValueAndValidity({ emitEvent: false });

    this.reservationForm.controls.roomId.setValue(0, { emitEvent: false });
    if (
      this.reservationForm.controls.checkInDate.valid &&
      this.reservationForm.controls.checkOutDate.valid &&
      !this.reservationForm.errors
    ) {
      this.reservationForm.controls.roomId.enable({ emitEvent: false });
    } else {
      this.reservationForm.controls.roomId.disable({ emitEvent: false });
    }

    this.loadAvailableRooms();
  }

  private static notPastValidator(
    control: AbstractControl,
  ): ValidationErrors | null {
    const value = control.value as string;
    const today = new Date().toISOString().slice(0, 10);
    return value && value < today ? { checkInPast: true } : null;
  }

  private dateRangeValidator(
    control: AbstractControl,
  ): ValidationErrors | null {
    const checkInDate = control.get('checkInDate')?.value as string;
    const checkOutDate = control.get('checkOutDate')?.value as string;

    if (!checkInDate || !checkOutDate) {
      return null;
    }

    const errors: ValidationErrors = {};

    if (checkOutDate <= checkInDate) {
      errors['invalidDateRange'] = true;
    }

    return Object.keys(errors).length ? errors : null;
  }

  private getError(error: {
    error?: { message?: string };
    status?: number;
  }): string {
    return (
      error.error?.message ||
      (error.status === 0
        ? 'The server is unavailable.'
        : 'The reservation operation failed.')
    );
  }
}

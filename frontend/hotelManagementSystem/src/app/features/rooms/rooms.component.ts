import { CurrencyPipe } from '@angular/common';
import { Component } from '@angular/core';
import {
  FormBuilder,
  FormControl,
  FormGroup,
  ReactiveFormsModule,
  Validators,
} from '@angular/forms';
import { finalize, Observable, Subscription } from 'rxjs';
import { HotelHubService } from '../../core/services/hotel-hub.service';
import { RoomService } from '../../core/services/room.service';
import { Room } from '../../core/models/room';

@Component({
  selector: 'app-rooms',
  standalone: true,
  imports: [ReactiveFormsModule, CurrencyPipe],
  templateUrl: './rooms.component.html',
  styleUrl: './rooms.component.css',
})
export class RoomsComponent {
  rooms: Room[] = [];
  isLoading = false;
  isSaving = false;
  errorMessage = '';
  successMessage = '';
  editingRoomId: number | null = null;
  readonly roomTypes = ['Single', 'Double', 'Suite'];
  readonly roomForm: FormGroup<{
    roomNumber: FormControl<string>;
    roomType: FormControl<string>;
    pricePerNight: FormControl<number>;
  }>;
  readonly searchForm: FormGroup<{
    roomType: FormControl<string>;
    minPrice: FormControl<number | null>;
    maxPrice: FormControl<number | null>;
  }>;
  private readonly subscriptions = new Subscription();

  constructor(
    private formBuilder: FormBuilder,
    private roomService: RoomService,
    private hotelHubService: HotelHubService,
  ) {
    this.roomForm = this.formBuilder.nonNullable.group({
      roomNumber: ['', Validators.required],
      roomType: ['Single', Validators.required],
      pricePerNight: [0, [Validators.required, Validators.min(0.01)]],
    });
    this.searchForm = this.formBuilder.nonNullable.group({
      roomType: [''],
      minPrice: [null as number | null],
      maxPrice: [null as number | null],
    });
  }

  ngOnInit(): void {
    this.loadRooms();
    this.subscriptions.add(
      this.hotelHubService.events$.subscribe((event) => {
        if (event.name.startsWith('Room')) {
          this.loadRooms();
        }
      }),
    );
  }

  ngOnDestroy(): void {
    this.subscriptions.unsubscribe();
  }

  loadRooms(): void {
    this.isLoading = true;
    this.errorMessage = '';
    this.roomService
      .getRooms()
      .pipe(finalize(() => (this.isLoading = false)))
      .subscribe({
        next: (rooms) => (this.rooms = rooms),
        error: (error) => (this.errorMessage = this.getError(error)),
      });
  }
  search(): void {
    const filters = this.searchForm.getRawValue();
    this.isLoading = true;
    this.roomService
      .getAvailableRooms({
        roomType: filters.roomType || undefined,
        minPrice: filters.minPrice ?? undefined,
        maxPrice: filters.maxPrice ?? undefined,
      })
      .pipe(finalize(() => (this.isLoading = false)))
      .subscribe({
        next: (rooms) => (this.rooms = rooms),
        error: (error) => (this.errorMessage = this.getError(error)),
      });
  }
  resetSearch(): void {
    this.searchForm.reset({ roomType: '', minPrice: null, maxPrice: null });
    this.loadRooms();
  }
  edit(room: Room): void {
    this.editingRoomId = room.id;
    this.roomForm.setValue({
      roomNumber: room.roomNumber,
      roomType: room.roomType,
      pricePerNight: room.pricePerNight,
    });
  }
  cancelEdit(): void {
    this.editingRoomId = null;
    this.roomForm.reset({
      roomNumber: '',
      roomType: 'Single',
      pricePerNight: 0,
    });
  }
  save(): void {
    if (this.roomForm.invalid) {
      this.roomForm.markAllAsTouched();
      return;
    }
    this.isSaving = true;
    this.errorMessage = '';
    const request = this.roomForm.getRawValue();
    const operation: Observable<unknown> =
      this.editingRoomId === null
        ? this.roomService.createRoom(request)
        : this.roomService.updateRoom(this.editingRoomId, request);
    operation.pipe(finalize(() => (this.isSaving = false))).subscribe({
      next: () => {
        this.successMessage =
          this.editingRoomId === null
            ? 'Room created successfully.'
            : 'Room updated successfully.';
        this.cancelEdit();
        this.loadRooms();
      },
      error: (error: { error?: { message?: string }; status?: number }) =>
        (this.errorMessage = this.getError(error)),
    });
  }
  remove(room: Room): void {
    if (!confirm(`Delete room ${room.roomNumber}?`)) return;
    this.roomService.deleteRoom(room.id).subscribe({
      next: () => this.loadRooms(),
      error: (error) => (this.errorMessage = this.getError(error)),
    });
  }
  private getError(error: {
    error?: { message?: string };
    status?: number;
  }): string {
    return (
      error.error?.message ||
      (error.status === 0
        ? 'The server is unavailable.'
        : 'The room operation failed.')
    );
  }
}

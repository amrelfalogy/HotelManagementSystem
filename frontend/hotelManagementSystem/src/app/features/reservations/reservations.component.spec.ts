import { of, Subject } from 'rxjs';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { HotelHubService } from '../../core/services/hotel-hub.service';
import { ReservationService } from '../../core/services/reservation.service';
import { RoomService } from '../../core/services/room.service';
import { ReservationsComponent } from './reservations.component';

describe('ReservationsComponent availability', () => {
  let component: ReservationsComponent;
  let fixture: ComponentFixture<ReservationsComponent>;
  let roomService: jasmine.SpyObj<RoomService>;
  let reservationService: jasmine.SpyObj<ReservationService>;
  let hotelEvents: Subject<{ name: 'ReservationCreated' | 'ReservationCancelled' | 'RoomUpdated'; userId: number }>;

  beforeEach(async () => {
    roomService = jasmine.createSpyObj<RoomService>('RoomService', ['getAvailableRooms']);
    roomService.getAvailableRooms.and.returnValue(of([]));
    reservationService = jasmine.createSpyObj<ReservationService>('ReservationService', ['getReservations']);
    reservationService.getReservations.and.returnValue(of([]));
    hotelEvents = new Subject();

    await TestBed.configureTestingModule({
      imports: [ReservationsComponent],
      providers: [
        { provide: RoomService, useValue: roomService },
        { provide: ReservationService, useValue: reservationService },
        { provide: HotelHubService, useValue: { events$: hotelEvents.asObservable() } },
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(ReservationsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('loads available rooms with the selected dates', () => {
    component.reservationForm.patchValue({
      checkInDate: '2026-08-25',
      checkOutDate: '2026-08-28',
    });

    expect(roomService.getAvailableRooms).toHaveBeenCalledWith({
      from: '2026-08-25',
      to: '2026-08-28',
    });
  });

  it('rejects same-day dates and does not load rooms', () => {
    roomService.getAvailableRooms.calls.reset();

    component.reservationForm.patchValue({
      checkInDate: '2026-08-25',
      checkOutDate: '2026-08-25',
    });

    expect(component.reservationForm.hasError('invalidDateRange')).toBeTrue();
    expect(roomService.getAvailableRooms).not.toHaveBeenCalled();
  });

  it('reloads date-based availability after a reservation event', () => {
    component.reservationForm.patchValue({
      checkInDate: '2026-08-25',
      checkOutDate: '2026-08-28',
    });
    roomService.getAvailableRooms.calls.reset();

    hotelEvents.next({ name: 'ReservationCancelled', userId: 2 });

    expect(roomService.getAvailableRooms).toHaveBeenCalledWith({
      from: '2026-08-25',
      to: '2026-08-28',
    });
  });
});

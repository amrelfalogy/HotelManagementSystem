import { HttpClientTestingModule, HttpTestingController } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { RoomService } from './room.service';

describe('RoomService availability', () => {
  let service: RoomService;
  let httpTestingController: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [HttpClientTestingModule],
    });
    service = TestBed.inject(RoomService);
    httpTestingController = TestBed.inject(HttpTestingController);
  });

  afterEach(() => httpTestingController.verify());

  it('sends the selected date range to the availability endpoint', () => {
    service.getAvailableRooms({ from: '2026-08-25', to: '2026-08-28' }).subscribe();

    const request = httpTestingController.expectOne(
      request => request.url.includes('/api/rooms/available'),
    );

    expect(request.request.params.get('from')).toBe('2026-08-25');
    expect(request.request.params.get('to')).toBe('2026-08-28');
    request.flush([]);
  });
});

import { of } from 'rxjs';
import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ReportService } from '../../core/services/report.service';
import { HotelHubService } from '../../core/services/hotel-hub.service';
import { ReportsComponent } from './reports.component';

describe('ReportsComponent', () => {
  let component: ReportsComponent;
  let fixture: ComponentFixture<ReportsComponent>;
  let reportService: jasmine.SpyObj<ReportService>;
  const hotelHubService = { events$: of() };

  beforeEach(async () => {
    reportService = jasmine.createSpyObj<ReportService>('ReportService', [
      'getTopRooms',
      'getRevenue',
      'getOccupancy',
    ]);
    reportService.getTopRooms.and.returnValue(
      of([
        {
          roomNumber: '101',
          roomType: 'Single',
          reservationCount: 5,
          totalRevenue: 3500,
        },
      ]),
    );
    reportService.getRevenue.and.returnValue(
      of({
        from: '2026-08-01',
        to: '2026-08-31',
        totalReservations: 12,
        totalNights: 30,
        totalRevenue: 3500,
        byRoomType: [
          {
            roomType: 'Single',
            reservationCount: 5,
            totalNights: 10,
            totalRevenue: 1500,
          },
        ],
      }),
    );
    reportService.getOccupancy.and.returnValue(
      of([
        {
          roomId: 1,
          roomNumber: '101',
          roomType: 'Single',
          bookedNights: 15,
          availableNights: 30,
          occupancyPercentage: 50,
        },
      ]),
    );

    await TestBed.configureTestingModule({
      imports: [ReportsComponent],
      providers: [
        { provide: ReportService, useValue: reportService },
        { provide: HotelHubService, useValue: hotelHubService },
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(ReportsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should load reports on initialization', () => {
    expect(reportService.getTopRooms).toHaveBeenCalled();
    expect(reportService.getRevenue).toHaveBeenCalled();
    expect(reportService.getOccupancy).toHaveBeenCalled();
  });
});

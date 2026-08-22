import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { RoomService } from '../../core/services/room.service';
import { ReservationService } from '../../core/services/reservation.service';
import { HotelHubService } from '../../core/services/hotel-hub.service';
import { Subscription } from 'rxjs';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [RouterLink],
  template: `
    <section class="page-header"><p class="eyebrow">Overview</p><h1>Dashboard</h1><p>Manage today’s hotel operations from one place.</p></section>
    <div class="stats-grid"><article><span>Rooms</span><strong>{{ roomCount }}</strong></article><article><span>Available rooms</span><strong>{{ availableRoomCount }}</strong></article><article><span>Reservations</span><strong>{{ reservationCount }}</strong></article></div>
    <section class="quick-actions"><h2>Quick actions</h2><a routerLink="/app/rooms">Manage rooms</a><a routerLink="/app/reservations">Manage reservations</a></section>
  `,
  styles: [`
    .page-header p { color: #667384; } .eyebrow { margin: 0; color: #1f4d5f !important; font-size: .75rem; font-weight: 700; text-transform: uppercase; letter-spacing: .08em; } h1 { margin: .35rem 0; color: #16212b; } .stats-grid { display: grid; grid-template-columns: repeat(3, 1fr); gap: 1rem; margin: 2rem 0; } article { padding: 1.4rem; background: #fff; border: 1px solid #e4e9f0; border-radius: 7px; } article span, article strong { display: block; } article span { color: #667384; } article strong { margin-top: .5rem; color: #173b4a; font-size: 2rem; } .quick-actions { padding: 1.4rem; background: #fff; border: 1px solid #e4e9f0; border-radius: 7px; } .quick-actions h2 { margin-top: 0; font-size: 1.1rem; } .quick-actions a { display: inline-block; margin-right: 1rem; color: #1f4d5f; font-weight: 700; } @media(max-width:700px) { .stats-grid { grid-template-columns: 1fr; } }
  `],
})
export class DashboardComponent {
  roomCount = 0;
  availableRoomCount = 0;
  reservationCount = 0;
  private readonly subscriptions = new Subscription();

  constructor(private roomService: RoomService, private reservationService: ReservationService, private hotelHubService: HotelHubService) {
  }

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
    this.roomService.getRooms().subscribe({ next: rooms => this.roomCount = rooms.length });
    this.roomService.getAvailableRooms().subscribe({ next: rooms => this.availableRoomCount = rooms.length });
    this.reservationService.getReservations().subscribe({ next: reservations => this.reservationCount = reservations.length });
  }
}

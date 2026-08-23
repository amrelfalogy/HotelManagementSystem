import { Component } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { Subscription } from 'rxjs';
import { AuthService } from '../../core/services/auth.service';
import { HotelEvent } from '../../core/models/hotel-event';
import { HotelHubService } from '../../core/services/hotel-hub.service';
import { ToastService } from '../../core/services/toast.service';

@Component({
  selector: 'app-shell',
  standalone: true,
  imports: [RouterLink, RouterLinkActive, RouterOutlet],
  templateUrl: './app-shell.component.html',
  styleUrl: './app-shell.component.css',
})
export class AppShellComponent {
  isMenuOpen = false;
  toastMessage = '';
  private subscriptions = new Subscription();

  constructor(
    public authService: AuthService,
    private hotelHubService: HotelHubService,
    private toastService: ToastService,
  ) {}

  ngOnInit(): void {
    this.hotelHubService.start();
    this.subscriptions.add(
      this.hotelHubService.events$.subscribe((event) =>
        this.showEventMessage(event),
      ),
    );
    this.subscriptions.add(
      this.toastService.messages$.subscribe((message) =>
        this.showToast(message),
      ),
    );
  }

  ngOnDestroy(): void {
    this.subscriptions.unsubscribe();
    this.hotelHubService.stop();
  }

  closeMenu(): void {
    this.isMenuOpen = false;
  }

  private showEventMessage(event: HotelEvent): void {
    if (event.userId === this.authService.getCurrentUser()?.id) {
      return;
    }

    const messages: Record<HotelEvent['name'], string> = {
      RoomCreated: 'A room was created.',
      RoomUpdated: 'A room was updated.',
      RoomDeleted: 'A room was deleted.',
      ReservationCreated: 'A reservation was created.',
      ReservationCancelled: 'A reservation was cancelled.',
    };
    this.showToast(messages[event.name]);
  }

  private showToast(message: string): void {
    this.toastMessage = message;
    window.setTimeout(() => {
      this.toastMessage = '';
    }, 4000);
  }
}

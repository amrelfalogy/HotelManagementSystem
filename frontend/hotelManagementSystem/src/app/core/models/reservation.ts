export type ReservationStatus = 'Confirmed' | 'Cancelled' | string;

export interface Reservation {
  id: number;
  roomId: number;
  roomNumber?: string;
  room?: {
    roomNumber: string;
    roomType: string;
    pricePerNight: number;
  };
  guestName: string;
  checkInDate: string;
  checkOutDate: string;
  totalAmount: number;
  status: ReservationStatus;
  createdAt?: string;
}

export interface CreateReservationRequest {
  roomId: number;
  guestName: string;
  checkInDate: string;
  checkOutDate: string;
}

export interface ReservationFilters {
  guestName?: string;
  roomNumber?: string;
  checkInDate?: string;
  checkOutDate?: string;
  status?: string;
}

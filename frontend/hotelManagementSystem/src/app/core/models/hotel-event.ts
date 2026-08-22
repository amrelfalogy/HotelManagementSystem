export type HotelEventName =
  | 'RoomCreated'
  | 'RoomUpdated'
  | 'RoomDeleted'
  | 'ReservationCreated'
  | 'ReservationCancelled';

export interface HotelEvent {
  name: HotelEventName;
  roomId?: number;
  reservationId?: number;
  userId: number;
}

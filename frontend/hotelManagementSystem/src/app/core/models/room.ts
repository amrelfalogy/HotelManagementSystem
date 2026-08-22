export interface Room {
  id: number;
  roomNumber: string;
  roomType: 'Single' | 'Double' | 'Suite' | string;
  pricePerNight: number;
  isAvailable: boolean;
  createdAt?: string;
}

export interface RoomRequest {
  roomNumber: string;
  roomType: string;
  pricePerNight: number;
}

export interface AvailableRoomFilters {
  roomType?: string;
  minPrice?: number;
  maxPrice?: number;
  from?: string;
  to?: string;
}

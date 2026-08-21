export interface TopRoom {
  roomNumber: string;
  roomType: string;
  reservationCount: number;
  totalRevenue: number;
}

export interface RoomTypeRevenueReport {
  roomType: string;
  reservationCount: number;
  totalNights: number;
  totalRevenue: number;
}

export interface RevenueReport {
  from: string;
  to: string;
  totalReservations: number;
  totalNights: number;
  totalRevenue: number;
  byRoomType: RoomTypeRevenueReport[];
}

export interface OccupancyRoom {
  roomId: number;
  roomNumber: string;
  roomType: string;
  bookedNights: number;
  availableNights: number;
  occupancyPercentage: number;
}

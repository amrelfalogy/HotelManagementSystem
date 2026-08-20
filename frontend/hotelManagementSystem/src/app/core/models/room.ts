export interface Room {
    id: number;
    roomNumber: string;
    roomType: 'Single' | 'Double';
    pricePerNight: number;  
    isAvaiable: boolean;
    createdAt: string;

}

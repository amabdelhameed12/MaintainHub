export type AssetStatus = 'Operational' | 'UnderMaintenance' | 'OutOfService' | 'Retired';

export interface Asset {
  id: number;
  name: string;
  code: string;
  manufacturer: string | null;
  modelNumber: string | null;
  serialNumber: string | null;
  purchaseDate: string | null;
  status: AssetStatus;
  qrToken: string;
  locationId: number;
  locationName: string;
  siteId: number;
  siteName: string;
  assetCategoryId: number;
  categoryName: string;
}

export interface CreateAssetRequest {
  name: string;
  code: string;
  manufacturer: string | null;
  modelNumber: string | null;
  serialNumber: string | null;
  purchaseDate: string | null;
  locationId: number;
  assetCategoryId: number;
}

export interface UpdateAssetRequest {
  name: string;
  manufacturer: string | null;
  modelNumber: string | null;
  serialNumber: string | null;
  purchaseDate: string | null;
  status: AssetStatus;
  locationId: number;
  assetCategoryId: number;
}

export interface PublicAssetInfo {
  assetName: string;
  code: string;
  locationName: string;
  siteName: string;
  status: AssetStatus;
}

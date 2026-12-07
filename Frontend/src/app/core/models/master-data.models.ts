export interface Site {
  id: number;
  name: string;
  address: string | null;
  locationCount: number;
}

export interface CreateSiteRequest {
  name: string;
  address: string | null;
}

export interface Location {
  id: number;
  name: string;
  floor: string | null;
  siteId: number;
  siteName: string;
  assetCount: number;
}

export interface CreateLocationRequest {
  name: string;
  floor: string | null;
  siteId: number;
}

export interface AssetCategory {
  id: number;
  name: string;
  assetCount: number;
}

export interface CreateAssetCategoryRequest {
  name: string;
}

// ===== CREATE OPERATIONS =====
export interface PersonDisplayCreateResponse {
  generatedAt: string;
  defaultName: string;
}

export interface PersonCreateRequest {
  name: string;
  birthDate?: string;
  deathDate?: string;
  birthPlace?: string;
  biography?: string;
  photoUrl?: string;
}

export interface PersonCreateResponse {
  id: number;
  name: string;
  createdAt: string;
  success: boolean;
  message: string;
}

// ===== UPDATE OPERATIONS =====
export interface PersonDisplayUpdateRequest {
  id: number;
}

export interface PersonDisplayUpdateResponse {
  id: number;
  name: string;
  birthDate?: string;
  deathDate?: string;
  birthPlace?: string;
  biography?: string;
  photoUrl?: string;
  retrievedAt: string;
}

export interface PersonUpdateRequest {
  id: number;
  name: string;
  birthDate?: string;
  deathDate?: string;
  birthPlace?: string;
  biography?: string;
  photoUrl?: string;
}

export interface PersonUpdateResponse {
  id: number;
  name: string;
  updatedAt: string;
  success: boolean;
  message: string;
}

// ===== DELETE OPERATIONS =====
export interface PersonDisplayDeleteRequest {
  id: number;
}

export interface PersonDisplayDeleteResponse {
  id: number;
  name: string;
  birthDate?: string;
  deathDate?: string;
  birthPlace?: string;
  retrievedAt: string;
  warningMessage: string;
}

export interface PersonDeleteRequest {
  id: number;
}

export interface PersonDeleteResponse {
  id: number;
  success: boolean;
  message: string;
  deletedAt: string;
}

// ===== INFO OPERATIONS =====
export interface PersonDisplayInfoRequest {
  id: number;
}

export interface PersonDisplayInfoResponse {
  id: number;
  name: string;
  birthDate?: string;
  deathDate?: string;
  birthPlace?: string;
  biography?: string;
  photoUrl?: string;
  retrievedAt: string;
  age?: number;
}

// ===== LIST OPERATIONS =====
export interface PersonDisplayListModel {
  id: number;
  name: string;
  birthDate?: string;
  deathDate?: string;
  birthPlace?: string;
  photoUrl?: string;
  displayName: string;
}

export interface PersonDisplayListResponse {
  persons: PersonDisplayListModel[];
  totalCount: number;
  retrievedAt: string;
}

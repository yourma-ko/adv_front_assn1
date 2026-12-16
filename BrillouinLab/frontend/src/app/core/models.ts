export interface Profile {
  id: string;
  displayName: string;
  email: string;
  researchArea: string;
  role: string;
}

export interface Login {
  accessToken: string;
  expiresAtUtc: string;
  user: Profile;
}

export interface Method {
  id: string;
  name: string;
  category: string;
  description: string;
  tags: string[];
  supportedDimensions: number[];
  supportedNoiseTypes: string[];
}

export interface Rating {
  methodId: string;
  name: string;
  category: string;
  rating: number;
  updatedAt: string;
}

export interface Interaction {
  methodId: string;
  rating: number;
  createdAt: string;
}

export interface Suggestion {
  methodId: string;
  name: string;
  category: string;
  score: number;
  reason: string;
  communityRatings: number;
  isPersonalized: boolean;
  basedOn: {name: string; yourRating: number; similarity: number; influence: number; sharedResearchers: number}[];
}

export interface Ranking {
  items: Suggestion[];
  algorithm: string;
  availableMethods: number;
  trainingRatings: number;
}
export interface Page<T> { items: T[]; totalCount: number; }

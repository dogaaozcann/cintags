export interface User {
  userId: string;
  firstName: string;
  lastName: string;
  username: string;
  email: string;
  profileColor: string;
  createdAt: string;
  reviewCount: number;
  watchedCount: number;
}

export interface AuthResponse {
  token: string;
  expiresAt: string;
  user: User;
}

export interface RegisterDto {
  firstName: string;
  lastName: string;
  username: string;
  email: string;
  password: string;
}

export interface LoginDto {
  usernameOrEmail: string;
  password: string;
}

export interface Film {
  filmId: string;
  title: string;
  description: string;
  filmYear: string;
  genre: string;
  filmType: string;
  duration: number;
  episode: number;
  posterUrl: string;
  averageRating: number;
  createdAt: string;
  tags: string[];
  reviewCount: number;
}

export interface Review {
  reviewId: string;
  userId: string;
  username: string;
  filmId: string;
  filmTitle: string;
  rating: number;
  reviewText: string;
  createdAt: string;
  updatedAt: string;
  tags: string[];
  likeCount: number;
  isLikedByCurrentUser: boolean;
}

export interface CreateReviewDto {
  filmId: string;
  rating: number;
  reviewText: string;
  tags: string[];
}

export interface Tag {
  tagId: string;
  tagName: string;
  createdAt: string;
  usageCount: number;
}
import { Navbar } from "@/components/layout/navbar";
import { MovieCard } from "@/components/ui/movie-card";
import { Link } from "wouter";
import { Tag } from "lucide-react";
import { ScrollArea, ScrollBar } from "@/components/ui/scroll-area";
import { useEffect, useState } from "react";
import api from "@/lib/api";

interface Film {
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

interface TagType {
  tagId: string;
  tagName: string;
  createdAt: string;
  usageCount: number;
}

interface Review {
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

export default function Home() {
  const [popularFilms, setPopularFilms] = useState<Film[]>([]);
  const [popularTags, setPopularTags] = useState<TagType[]>([]);
  const [popularReviews, setPopularReviews] = useState<Review[]>([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    loadHomeData();
  }, []);

  const loadHomeData = async () => {
    setLoading(true);
    
    // Load popular films
    try {
      const filmsResponse = await api.get('/film/popular?count=10');
      console.log('Films response:', filmsResponse.data);
      
      if (Array.isArray(filmsResponse.data)) {
        setPopularFilms(filmsResponse.data);
      } else {
        setPopularFilms([]);
      }
    } catch (err) {
      console.error('Error loading films:', err);
      setPopularFilms([]);
    }

    // Load popular tags
    try {
      const tagsResponse = await api.get('/tag/popular?count=20');
      console.log('Tags response:', tagsResponse.data);
      
      if (Array.isArray(tagsResponse.data)) {
        setPopularTags(tagsResponse.data);
      } else {
        setPopularTags([]);
      }
    } catch (err) {
      console.error('Error loading tags:', err);
      setPopularTags([]);
    }


// Load recent reviews
    try {
      const reviewsResponse = await api.get('/review/top?count=4');
      console.log('Reviews response:', reviewsResponse.data);
      
      if (Array.isArray(reviewsResponse.data)) {
        setPopularReviews(reviewsResponse.data);
      } else {
        setPopularReviews([]);
      }
    } catch (err) {
      console.error('Error loading reviews:', err);
      setPopularReviews([]);
    }
    setLoading(false);
  };

  if (loading) {
    return (
      <div className="min-h-screen bg-background">
        <Navbar />
        <div className="flex items-center justify-center h-96">
          <div className="text-xl text-muted-foreground">Loading...</div>
        </div>
      </div>
    );
  }

  return (
    <div className="min-h-screen bg-background pb-20">
      <Navbar />

      <main className="container mx-auto px-4 py-8 space-y-12">
        
        {/* Hero / Popular Movies Section */}
        <section className="space-y-4">
          <div className="flex items-center justify-between">
            <h2 className="text-2xl font-heading font-bold text-foreground">Popular Now</h2>
          </div>
          
          {Array.isArray(popularFilms) && popularFilms.length > 0 ? (
            <ScrollArea className="w-full whitespace-nowrap rounded-xl">
              <div className="flex w-max space-x-4 pb-4 px-1">
                {popularFilms.map((film) => {
                  const filmYear = film.filmYear ? new Date(film.filmYear).getFullYear().toString() : '2024';
                  const tags = Array.isArray(film.tags) ? film.tags.slice(0, 3) : [];
                  
                  return (
                    <div key={film.filmId} className="w-[180px] sm:w-[220px]">
                      <MovieCard movie={{
                        id: film.filmId,
                        title: film.title || 'Untitled',
                        year: filmYear,
                        image: film.posterUrl || '/placeholder-movie.jpg',
                        rating: film.averageRating || 0,
                        tags: tags
                      }} />
                    </div>
                  );
                })}
              </div>
              <ScrollBar orientation="horizontal" className="hidden" />
            </ScrollArea>
          ) : (
            <div className="text-center py-12 text-muted-foreground bg-white/50 rounded-2xl border border-dashed">
              No popular films yet. Add some movies to get started!
            </div>
          )}
        </section>

        {/* Popular Tags Section */}
        <section className="space-y-4">
          <h2 className="text-2xl font-heading font-bold text-foreground">Popular Tags</h2>
          {Array.isArray(popularTags) && popularTags.length > 0 ? (
            <div className="flex flex-wrap gap-3">
              {popularTags.map((tag, i) => (
                <Link key={tag.tagId} href={`/search?tag=${encodeURIComponent(tag.tagName)}`}>
                  <div 
                    className={`
                      px-4 py-2 rounded-full cursor-pointer transition-transform hover:-translate-y-0.5 shadow-sm border border-transparent hover:border-primary/20
                      ${i % 3 === 0 ? 'bg-primary/20 text-primary-foreground hover:bg-primary/30' : 
                        i % 3 === 1 ? 'bg-secondary/20 text-secondary-foreground hover:bg-secondary/30' : 
                        'bg-accent/30 text-accent-foreground hover:bg-accent/40'}
                    `}
                  >
                    <span className="font-medium text-sm flex items-center gap-2">
                      <Tag className="h-3 w-3 opacity-70" />
                      {tag.tagName} ({tag.usageCount})
                    </span>
                  </div>
                </Link>
              ))}
            </div>
          ) : (
            <div className="text-center py-12 text-muted-foreground bg-white/50 rounded-2xl border border-dashed">
              No tags yet. Add reviews with tags to see them here!
            </div>
          )}
        </section>

        {/* Popular Reviews Section */}
        <section className="space-y-4">
          <h2 className="text-2xl font-heading font-bold text-foreground">Community Picks</h2>
          {Array.isArray(popularReviews) && popularReviews.length > 0 ? (
            <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
              {popularReviews.map((review) => (
                <Link key={review.reviewId} href={`/movie/${review.filmId}`}>
                  <div className="bg-white rounded-2xl p-6 shadow-sm border border-border/50 hover:shadow-md transition-shadow cursor-pointer">
                    <div className="space-y-2">
                      <div className="flex items-center justify-between">
                        <h3 className="font-heading font-semibold text-lg">{review.filmTitle || 'Unknown Film'}</h3>
                        <div className="bg-yellow-50 text-yellow-600 px-2 py-1 rounded-full font-bold text-sm">
                          {review.rating || 0}/100
                        </div>
                      </div>
                      {review.tags && review.tags.length > 0 && (
                        <div className="flex flex-wrap gap-2">
                          {review.tags.map((tag, idx) => (
                            <span key={idx} className="inline-flex items-center gap-1 px-2 py-0.5 rounded-full bg-primary/10 text-primary text-xs">
                              <Tag className="h-3 w-3" />
                              {tag}
                            </span>
                          ))}
                        </div>
                      )}
                      <p className="text-muted-foreground text-sm line-clamp-2">"{review.reviewText || 'No review text'}"</p>
                      <div className="flex items-center gap-2 mt-2 pt-2 border-t border-dashed">
                        <div className="h-6 w-6 rounded-full bg-primary flex items-center justify-center text-[10px] text-primary-foreground font-bold">
                          {review.username && review.username.length > 0 ? review.username[0].toUpperCase() : 'U'}
                        </div>
                        <span className="text-xs font-medium text-muted-foreground">
                          Review by <span className="text-foreground">{review.username || 'Unknown'}</span>
                        </span>
                        <span className="ml-auto text-xs text-muted-foreground">
                          ❤️ {review.likeCount || 0}
                        </span>
                      </div>
                    </div>
                  </div>
                </Link>
              ))}
            </div>
          ) : (
            <div className="text-center py-12 text-muted-foreground bg-white/50 rounded-2xl border border-dashed">
              No reviews yet. Be the first to review a film!
            </div>
          )}
        </section>

      </main>
    </div>
  );
}
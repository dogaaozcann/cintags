import { Navbar } from "@/components/layout/navbar";
import { Link, useRoute, useLocation } from "wouter";
import { Button } from "@/components/ui/button";
import { Badge } from "@/components/ui/badge";
import { Avatar, AvatarFallback } from "@/components/ui/avatar";
import { Clock, Calendar, Star, Plus, Heart, Tag } from "lucide-react";
import { useAuth } from "@/lib/auth";
import { useEffect, useState } from "react";
import api from "@/lib/api";
import { Film, Review } from "@/lib/types";

export default function MovieDetail() {
  const [match, params] = useRoute("/movie/:id");
  const [, setLocation] = useLocation();
  const { user, isAuthenticated } = useAuth();
  
  const [film, setFilm] = useState<Film | null>(null);
  const [reviews, setReviews] = useState<Review[]>([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    if (params?.id) {
      loadMovieData(params.id);
    }
  }, [params?.id]);

  const loadMovieData = async (filmId: string) => {
    try {
      setLoading(true);
      
      // Load film details
      const filmResponse = await api.get<Film>(`/film/${filmId}`);
      setFilm(filmResponse.data);

      // Load reviews
      const reviewsResponse = await api.get<Review[]>(`/review/film/${filmId}`);
      setReviews(reviewsResponse.data);
      
    } catch (error) {
      console.error('Error loading movie:', error);
    } finally {
      setLoading(false);
    }
  };

  const handleLike = async (reviewId: string) => {
    if (!isAuthenticated) {
      setLocation('/auth?mode=login');
      return;
    }
    
    try {
      await api.post(`/review/${reviewId}/like`);
      // Reload reviews to update like count and status
      if (params?.id) {
        loadMovieData(params.id);
      }
    } catch (error) {
      console.error('Error liking review:', error);
    }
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

  if (!film) {
    return (
      <div className="min-h-screen bg-background">
        <Navbar />
        <div className="flex flex-col items-center justify-center h-96">
          <div className="text-xl text-muted-foreground mb-4">Movie not found</div>
          <Button onClick={() => setLocation('/')}>Go Home</Button>
        </div>
      </div>
    );
  }

  const filmYear = new Date(film.filmYear).getFullYear();

  return (
    <div className="min-h-screen bg-background pb-20">
      <Navbar />

      {/* Header Section */}
      <div className="relative bg-white border-b border-border/50">
         {/* Background blur effect */}
         <div 
           className="absolute inset-0 opacity-10 pointer-events-none"
           style={{ 
             backgroundImage: `url(${film.posterUrl})`, 
             backgroundSize: 'cover', 
             backgroundPosition: 'center', 
             filter: 'blur(20px)' 
           }}
         />

        <div className="container mx-auto px-4 py-8 relative z-10">
          <div className="flex flex-col md:flex-row gap-8">
            {/* Poster */}
            <div className="shrink-0 mx-auto md:mx-0">
              <div className="w-[200px] sm:w-[260px] aspect-[2/3] rounded-xl overflow-hidden shadow-xl border-4 border-white">
                <img 
                  src={film.posterUrl || '/placeholder-movie.jpg'} 
                  alt={film.title} 
                  className="w-full h-full object-cover" 
                />
              </div>
            </div>

            {/* Info */}
            <div className="flex-1 space-y-6 text-center md:text-left">
              <div className="space-y-2">
                <h1 className="text-4xl sm:text-5xl font-heading font-bold text-foreground">{film.title}</h1>
                <div className="flex flex-wrap items-center justify-center md:justify-start gap-4 text-muted-foreground text-sm font-medium">
                  <span className="flex items-center gap-1">
                    <Calendar className="h-4 w-4" /> {filmYear}
                  </span>
                  <span className="flex items-center gap-1">
                    <Clock className="h-4 w-4" /> {film.duration} min
                  </span>
                  <div className="flex items-center gap-1 text-yellow-500 font-bold bg-yellow-50 px-2 py-0.5 rounded-full">
                    <Star className="h-4 w-4 fill-current" />
                    {film.averageRating}/100
                  </div>
                </div>
              </div>

              <p className="text-lg leading-relaxed max-w-2xl text-foreground/80">
                {film.description}
              </p>

              <div className="flex flex-wrap justify-center md:justify-start gap-2">
                {film.tags.map(tag => (
                  <Badge 
                    key={tag} 
                    variant="secondary" 
                    className="bg-white/50 hover:bg-white text-foreground border border-border/50 shadow-sm px-3 py-1 text-sm font-normal rounded-full"
                  >
                    {tag}
                  </Badge>
                ))}
              </div>
            </div>
          </div>
        </div>
      </div>

      {/* Actions Section */}
      <div className="container mx-auto px-4 py-8">
        <div className="flex justify-center mb-12">
          {isAuthenticated ? (
            <Link href={`/review/${film.filmId}`}>
              <Button size="lg" className="rounded-full bg-gradient-to-r from-primary to-secondary text-primary-foreground shadow-lg hover:shadow-xl hover:-translate-y-1 transition-all px-8 text-lg h-12">
                <Plus className="mr-2 h-5 w-5" />
                Add Review
              </Button>
            </Link>
          ) : (
             <div className="text-center p-4 bg-muted/50 rounded-xl">
               <p className="text-muted-foreground mb-2">Login to add a review</p>
               <Link href="/auth?mode=login">
                 <Button variant="outline" className="rounded-full">Login</Button>
               </Link>
             </div>
          )}
        </div>

        <div className="grid md:grid-cols-[1fr_300px] gap-12">
          {/* Reviews List */}
          <div className="space-y-6">
            <h3 className="text-2xl font-heading font-bold">Reviews ({reviews.length})</h3>
            
            <div className="space-y-4">
              {reviews.length > 0 ? (
                reviews.map(review => (
                  <div key={review.reviewId} className="bg-white rounded-2xl p-6 shadow-sm border border-border/50">
                    <div className="flex items-center justify-between mb-4">
                      <div className="flex items-center gap-3">
                        <Avatar className="h-10 w-10">
                           <AvatarFallback className="bg-secondary/20 text-secondary-foreground">
                             {review.username[0].toUpperCase()}
                           </AvatarFallback>
                        </Avatar>
                        <div>
                          <div className="font-semibold">{review.username}</div>
                          <div className="text-xs text-muted-foreground">
                            {new Date(review.createdAt).toLocaleDateString()}
                          </div>
                        </div>
                      </div>
                      <div className="bg-yellow-50 text-yellow-600 px-3 py-1 rounded-full font-bold text-sm flex items-center gap-1">
                        <Star className="h-3 w-3 fill-current" />
                        {review.rating}
                      </div>
                    </div>
                    {review.tags && review.tags.length > 0 && (
                      <div className="flex flex-wrap gap-2 mb-3">
                        {review.tags.map((tag, idx) => (
                          <span key={idx} className="inline-flex items-center gap-1 px-2 py-0.5 rounded-full bg-primary/10 text-primary text-xs">
                            <Tag className="h-3 w-3" />
                            {tag}
                          </span>
                        ))}
                      </div>
                    )}
                    <p className="text-foreground/90 leading-relaxed mb-4">
                      {review.reviewText}
                    </p>
                    <div className="flex items-center gap-2 pt-3 border-t border-dashed">
                      <Button
                        variant="ghost"
                        size="sm"
                        onClick={() => handleLike(review.reviewId)}
                        className={`rounded-full h-8 px-3 ${review.isLikedByCurrentUser ? 'text-red-500' : 'text-muted-foreground'}`}
                      >
                        <Heart className={`h-4 w-4 mr-1 ${review.isLikedByCurrentUser ? 'fill-current' : ''}`} />
                        {review.likeCount || 0}
                      </Button>
                    </div>
                  </div>
                ))
              ) : (
                <div className="text-center py-12 text-muted-foreground bg-white/50 rounded-2xl border border-dashed">
                  No reviews yet. Be the first to share your thoughts!
                </div>
              )}
            </div>
          </div>

          {/* Community Tags Sidebar */}
          <div className="space-y-6">
             <h3 className="text-xl font-heading font-bold">Community Tags</h3>
             <div className="bg-white rounded-2xl p-6 shadow-sm border border-border/50">
               <div className="flex flex-wrap gap-2">
                 {(() => {
                   // Count tag usage from reviews
                   const tagCounts = reviews.reduce((acc, review) => {
                     review.tags.forEach(tag => {
                       acc[tag] = (acc[tag] || 0) + 1;
                     });
                     return acc;
                   }, {} as Record<string, number>);
                   
                   // Sort tags by usage count (descending)
                   return Object.entries(tagCounts)
                     .sort(([, a], [, b]) => b - a)
                     .map(([tag, count]) => (
                       <Link key={tag} href={`/search?tag=${encodeURIComponent(tag)}`}>
                         <div className="px-3 py-1.5 bg-primary/10 text-primary rounded-full text-xs font-medium border border-transparent hover:border-primary/30 cursor-pointer flex items-center gap-1.5">
                           <Tag className="h-3 w-3" />
                           {tag} ({count})
                         </div>
                       </Link>
                     ));
                 })()}
               </div>
             </div>
          </div>
        </div>
      </div>
    </div>
  );
}
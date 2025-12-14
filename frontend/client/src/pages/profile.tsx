import { Navbar } from "@/components/layout/navbar";
import { Avatar, AvatarFallback } from "@/components/ui/avatar";
import { Tabs, TabsContent, TabsList, TabsTrigger } from "@/components/ui/tabs";
import { MovieCard } from "@/components/ui/movie-card";
import { Calendar, Star, Palette, Tag } from "lucide-react";
import { useAuth } from "@/lib/auth";
import { useLocation } from "wouter";
import { useEffect, useState } from "react";
import api from "@/lib/api";
import { Film, Review, User } from "@/lib/types";
import { Button } from "@/components/ui/button";
import { Dialog, DialogContent, DialogHeader, DialogTitle, DialogTrigger } from "@/components/ui/dialog";
import { useToast } from "@/hooks/use-toast";

const PRESET_COLORS = [
  '#6366f1', // Indigo
  '#ec4899', // Pink
  '#8b5cf6', // Purple
  '#f59e0b', // Amber
  '#10b981', // Emerald
  '#3b82f6', // Blue
  '#ef4444', // Red
  '#14b8a6', // Teal
];

export default function Profile() {
  const { user, isAuthenticated, updateUser } = useAuth();
  const [, setLocation] = useLocation();
  const { toast } = useToast();
  
  const [watchedFilms, setWatchedFilms] = useState<Film[]>([]);
  const [userReviews, setUserReviews] = useState<Review[]>([]);
  const [likedReviews, setLikedReviews] = useState<Review[]>([]);
  const [loading, setLoading] = useState(true);
  const [colorDialogOpen, setColorDialogOpen] = useState(false);
  const [selectedColor, setSelectedColor] = useState(user?.profileColor || '#6366f1');

  useEffect(() => {
    if (!isAuthenticated) {
      setLocation("/auth?mode=login");
      return;
    }

    if (user) {
      loadProfileData();
    }
  }, [isAuthenticated, user]);

  const loadProfileData = async () => {
    if (!user) return;

    try {
      setLoading(true);
      
      // Load user's reviews
      const reviewsResponse = await api.get<Review[]>(`/review/user/${user.userId}`);
      setUserReviews(reviewsResponse.data);

      // ✅ FIXED: Correct endpoint with userId parameter
      const likedResponse = await api.get<Review[]>(`/review/user/${user.userId}/liked`);
      setLikedReviews(likedResponse.data);

      // Load watched films (films the user has reviewed)
      const filmIds = Array.from(new Set(reviewsResponse.data.map(r => r.filmId)));
      const filmsPromises = filmIds.map(id => api.get<Film>(`/film/${id}`));
      const filmsResponses = await Promise.all(filmsPromises);
      setWatchedFilms(filmsResponses.map(r => r.data));
      
    } catch (error) {
      console.error('Error loading profile:', error);
    } finally {
      setLoading(false);
    }
  };

  const handleColorChange = async (color: string) => {
    if (!user) return;

    try {
      const response = await api.put<User>(`/user/${user.userId}`, {
        profileColor: color
      });

      updateUser(response.data);
      setSelectedColor(color);
      setColorDialogOpen(false);

      toast({
        title: "Profile Updated",
        description: "Your profile color has been changed",
        className: "bg-green-50 border-green-200"
      });
    } catch (error: any) {
      toast({
        title: "Error",
        description: error.response?.data?.message || "Could not update color",
        variant: "destructive"
      });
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

  if (!user) return null;

  return (
    <div className="min-h-screen bg-background pb-20">
      <Navbar />

      <main className="container mx-auto px-4 py-8 max-w-5xl">
        {/* Profile Header */}
        <div className="flex flex-col items-center justify-center space-y-6 mb-12">
          <div className="relative">
            <Avatar className="h-32 w-32 border-4 border-white shadow-lg">
              <AvatarFallback 
                className="text-4xl text-primary-foreground"
                style={{ backgroundColor: user.profileColor }}
              >
                {user.username[0].toUpperCase()}
              </AvatarFallback>
            </Avatar>
            
            <Dialog open={colorDialogOpen} onOpenChange={setColorDialogOpen}>
              <DialogTrigger asChild>
                <Button 
                  size="sm" 
                  className="absolute -bottom-2 -right-2 rounded-full h-10 w-10 p-0"
                  variant="secondary"
                >
                  <Palette className="h-4 w-4" />
                </Button>
              </DialogTrigger>
              <DialogContent>
                <DialogHeader>
                  <DialogTitle>Choose Profile Color</DialogTitle>
                </DialogHeader>
                <div className="grid grid-cols-4 gap-4 py-4">
                  {PRESET_COLORS.map(color => (
                    <button
                      key={color}
                      className="h-16 w-16 rounded-full border-4 border-transparent hover:border-gray-300 transition-all hover:scale-110"
                      style={{ backgroundColor: color }}
                      onClick={() => handleColorChange(color)}
                    />
                  ))}
                </div>
              </DialogContent>
            </Dialog>
          </div>
          
          <div className="text-center space-y-2">
            <h1 className="text-4xl font-heading font-bold text-foreground">{user.username}</h1>
            <p className="text-muted-foreground flex items-center justify-center gap-2">
              <Calendar className="h-4 w-4" /> Member since {new Date(user.createdAt).toLocaleDateString()}
            </p>
          </div>

          <div className="grid grid-cols-2 gap-8 w-full max-w-sm">
             <div className="bg-white rounded-2xl p-4 text-center shadow-sm border border-secondary/20">
               <div className="text-3xl font-bold text-secondary-foreground">{user.reviewCount}</div>
               <div className="text-sm text-muted-foreground font-medium uppercase tracking-wide">Reviews</div>
             </div>
             <div className="bg-white rounded-2xl p-4 text-center shadow-sm border border-primary/20">
               <div className="text-3xl font-bold text-primary-foreground">{user.watchedCount}</div>
               <div className="text-sm text-muted-foreground font-medium uppercase tracking-wide">Watched</div>
             </div>
          </div>
        </div>

        {/* Content Tabs */}
        <Tabs defaultValue="watched" className="w-full">
          <TabsList className="w-full justify-center bg-transparent border-b border-border h-auto p-0 gap-8 rounded-none mb-8">
            <TabsTrigger 
              value="watched" 
              className="rounded-none border-b-2 border-transparent data-[state=active]:border-primary data-[state=active]:text-primary-foreground px-4 py-3 text-lg bg-transparent shadow-none"
            >
              Watched Movies
            </TabsTrigger>
            <TabsTrigger 
              value="reviews" 
              className="rounded-none border-b-2 border-transparent data-[state=active]:border-secondary data-[state=active]:text-secondary-foreground px-4 py-3 text-lg bg-transparent shadow-none"
            >
              My Reviews
            </TabsTrigger>
            <TabsTrigger 
              value="liked" 
              className="rounded-none border-b-2 border-transparent data-[state=active]:border-accent data-[state=active]:text-accent-foreground px-4 py-3 text-lg bg-transparent shadow-none"
            >
              Liked Reviews
            </TabsTrigger>
          </TabsList>
          
          <TabsContent value="watched" className="mt-0">
            <div className="grid grid-cols-2 sm:grid-cols-3 md:grid-cols-4 lg:grid-cols-5 gap-6">
              {watchedFilms.length > 0 ? (
                watchedFilms.map((film) => (
                  <MovieCard 
                    key={film.filmId} 
                    movie={{
                      id: film.filmId,
                      title: film.title,
                      year: new Date(film.filmYear).getFullYear().toString(),
                      image: film.posterUrl,
                      rating: film.averageRating,
                      tags: film.tags.slice(0, 2)
                    }} 
                  />
                ))
              ) : (
                <div className="col-span-full text-center py-12 text-muted-foreground">
                  No watched movies yet. Start reviewing!
                </div>
              )}
            </div>
          </TabsContent>
          
          <TabsContent value="reviews" className="mt-0 max-w-3xl mx-auto space-y-6">
            {userReviews.length > 0 ? (
              userReviews.map((review) => (
                <div key={review.reviewId} className="bg-white rounded-xl p-6 shadow-sm border border-border/50 flex gap-6">
                  <div className="shrink-0 w-24 aspect-[2/3] rounded-lg overflow-hidden bg-muted">
                    {watchedFilms.find(f => f.filmId === review.filmId)?.posterUrl && (
                      <img 
                        src={watchedFilms.find(f => f.filmId === review.filmId)?.posterUrl} 
                        className="w-full h-full object-cover" 
                        alt={review.filmTitle}
                      />
                    )}
                  </div>
                  <div className="flex-1 space-y-2">
                    {review.tags && review.tags.length > 0 && (
                      <div className="flex flex-wrap gap-2 mb-2">
                        {review.tags.map((tag, idx) => (
                          <span key={idx} className="inline-flex items-center gap-1 px-2 py-0.5 rounded-full bg-primary/10 text-primary text-xs">
                            <Tag className="h-3 w-3" />
                            {tag}
                          </span>
                        ))}
                      </div>
                    )}
                    <div className="flex justify-between items-start">
                      <h3 className="font-heading font-semibold text-lg">
                        {review.filmTitle}
                      </h3>
                      <div className="flex items-center gap-1 bg-yellow-50 px-2 py-1 rounded-md text-yellow-600 font-bold text-sm">
                        <Star className="h-3 w-3 fill-current" />
                        {review.rating}
                      </div>
                    </div>
                    <p className="text-muted-foreground text-sm">
                      {new Date(review.createdAt).toLocaleDateString()}
                    </p>
                    <p className="text-foreground leading-relaxed mt-2">"{review.reviewText}"</p>
                  </div>
                </div>
              ))
            ) : (
              <div className="text-center py-12 text-muted-foreground">
                No reviews yet. Start reviewing films!
              </div>
            )}
          </TabsContent>

          <TabsContent value="liked" className="mt-0 max-w-3xl mx-auto space-y-6">
            {likedReviews.length > 0 ? (
              likedReviews.map((review) => (
                <div key={review.reviewId} className="bg-white rounded-xl p-6 shadow-sm border border-border/50 flex gap-6">
                  <div className="flex-1 space-y-2">
                    <div className="flex justify-between items-start mb-2">
                      <h3 className="font-heading font-semibold text-lg">
                        {review.filmTitle}
                      </h3>
                      <div className="flex items-center gap-1 bg-yellow-50 px-2 py-1 rounded-md text-yellow-600 font-bold text-sm">
                        <Star className="h-3 w-3 fill-current" />
                        {review.rating}
                      </div>
                    </div>
                    <p className="text-muted-foreground text-sm">
                      By {review.username} · {new Date(review.createdAt).toLocaleDateString()}
                    </p>
                    {review.tags && review.tags.length > 0 && (
                      <div className="flex flex-wrap gap-2 mb-2">
                        {review.tags.map((tag, idx) => (
                          <span key={idx} className="inline-flex items-center gap-1 px-2 py-0.5 rounded-full bg-primary/10 text-primary text-xs">
                            <Tag className="h-3 w-3" />
                            {tag}
                          </span>
                        ))}
                      </div>
                    )}
                    <p className="text-foreground leading-relaxed mt-2">"{review.reviewText}"</p>
                  </div>
                </div>
              ))
            ) : (
              <div className="text-center py-12 text-muted-foreground">
                No liked reviews yet. Like reviews to see them here!
              </div>
            )}
          </TabsContent>
        </Tabs>
      </main>
    </div>
  );
}
import { Navbar } from "@/components/layout/navbar";
import { useLocation, useRoute } from "wouter";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Textarea } from "@/components/ui/textarea";
import { Label } from "@/components/ui/label";
import { useEffect, useState } from "react";
import { Star, X } from "lucide-react";
import { Slider } from "@/components/ui/slider";
import { useToast } from "@/hooks/use-toast";
import { useAuth } from "@/lib/auth";
import api from "@/lib/api";
import { Film } from "@/lib/types";

export default function Review() {
  const [match, params] = useRoute("/review/:id");
  const [location, setLocation] = useLocation();
  const { toast } = useToast();
  const { user, isAuthenticated } = useAuth();
  
  const [film, setFilm] = useState<Film | null>(null);
  const [rating, setRating] = useState([75]);
  const [reviewText, setReviewText] = useState("");
  const [tagInput, setTagInput] = useState("");
  const [tags, setTags] = useState<string[]>([]);
  const [loading, setLoading] = useState(true);
  const [submitting, setSubmitting] = useState(false);

  useEffect(() => {
    if (!isAuthenticated) {
      setLocation("/auth?mode=login");
      return;
    }

    if (params?.id) {
      loadFilm(params.id);
    }
  }, [params?.id, isAuthenticated]);

  const loadFilm = async (filmId: string) => {
    try {
      setLoading(true);
      const response = await api.get<Film>(`/film/${filmId}`);
      setFilm(response.data);
    } catch (error) {
      console.error('Error loading film:', error);
      toast({
        title: "Error",
        description: "Could not load film details",
        variant: "destructive"
      });
    } finally {
      setLoading(false);
    }
  };

  const handleAddTag = (e: React.KeyboardEvent) => {
    if (e.key === 'Enter' && tagInput.trim()) {
      e.preventDefault();
      if (!tags.includes(tagInput.trim())) {
        setTags([...tags, tagInput.trim()]);
      }
      setTagInput("");
    }
  };

  const removeTag = (tagToRemove: string) => {
    setTags(tags.filter(tag => tag !== tagToRemove));
  };

  const handleSubmit = async () => {
    if (!film || !user) return;

    if (!reviewText.trim()) {
      toast({
        title: "Error",
        description: "Please write a review",
        variant: "destructive"
      });
      return;
    }

    setSubmitting(true);
    try {
      await api.post('/review', {
        filmId: film.filmId,
        rating: rating[0],
        reviewText: reviewText,
        tags: tags
      });

      toast({
        title: "Review Submitted!",
        description: "Thanks for sharing your thoughts.",
        className: "bg-green-50 border-green-200 text-green-900"
      });

      setTimeout(() => {
        setLocation(`/movie/${film.filmId}`);
      }, 1000);
    } catch (error: any) {
      toast({
        title: "Error",
        description: error.response?.data?.message || "Could not submit review",
        variant: "destructive"
      });
    } finally {
      setSubmitting(false);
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
          <div className="text-xl text-muted-foreground mb-4">Film not found</div>
          <Button onClick={() => setLocation('/')}>Go Home</Button>
        </div>
      </div>
    );
  }

  const filmYear = new Date(film.filmYear).getFullYear();

  return (
    <div className="min-h-screen bg-background pb-20">
      <Navbar />

      <main className="container mx-auto px-4 py-8 max-w-6xl">
        <h1 className="text-3xl font-heading font-bold mb-8">Write a Review</h1>
        
        <div className="grid lg:grid-cols-2 gap-12">
          {/* Left: Form */}
          <div className="space-y-8">
            {/* Movie Small Card */}
            <div className="flex gap-4 bg-white p-4 rounded-xl shadow-sm border border-border/50">
              <div className="w-16 h-24 shrink-0 rounded-md overflow-hidden bg-muted">
                <img src={film.posterUrl} alt={film.title} className="w-full h-full object-cover" />
              </div>
              <div>
                <h3 className="font-heading font-bold text-lg">{film.title}</h3>
                <p className="text-muted-foreground text-sm">{filmYear} • {film.duration} min</p>
              </div>
            </div>

            <div className="space-y-6">
              <div className="space-y-3">
                <div className="flex justify-between">
                  <Label className="text-lg font-medium">Rating</Label>
                  <span className="text-2xl font-bold text-primary">
                    {rating[0]}
                    <span className="text-sm text-muted-foreground font-normal">/100</span>
                  </span>
                </div>
                <Slider 
                  value={rating} 
                  onValueChange={setRating} 
                  max={100} 
                  step={1} 
                  className="py-4"
                />
              </div>

              <div className="space-y-2">
                <Label htmlFor="tags">Tags</Label>
                <div className="flex flex-wrap gap-2 mb-2">
                  {tags.map(tag => (
                  <span key={tag} className="bg-primary/10 text-primary-foreground px-3 py-1 rounded-full text-sm flex items-center gap-1 border border-primary/20">
                  {tag}
                  <X className="h-3 w-3 cursor-pointer hover:text-destructive" onClick={() => removeTag(tag)} />
                  </span>
                ))}
              </div>
            <Input
        id="tags"
        placeholder="Type a tag and press Enter (e.g. 'Slow Burn')"
        value={tagInput}
        onChange={(e) => setTagInput(e.target.value)}
        onKeyDown={handleAddTag}
        className="rounded-lg"
        />
      </div>
      <div className="space-y-2">
            <Label htmlFor="review">Your Review</Label>
            <Textarea 
              id="review" 
              placeholder="What did you think about this movie?" 
              className="min-h-[200px] rounded-xl resize-none p-4 text-base"
              value={reviewText}
              onChange={(e) => setReviewText(e.target.value)}
            />
          </div>

          <Button 
            onClick={handleSubmit}
            disabled={submitting}
            className="w-full rounded-full bg-gradient-to-r from-primary to-secondary text-primary-foreground h-12 text-lg font-medium shadow-lg hover:shadow-xl transition-all"
          >
            {submitting ? 'Submitting...' : 'Submit Review'}
          </Button>
        </div>
      </div>

      {/* Right: Preview */}
      <div className="hidden lg:block space-y-4">
         <Label className="text-lg font-medium text-muted-foreground">Live Preview</Label>
         <div className="bg-white rounded-2xl p-8 shadow-md border border-border/50 sticky top-24">
           <div className="flex items-center justify-between mb-6">
              <div className="flex items-center gap-3">
                <div 
                  className="h-10 w-10 rounded-full flex items-center justify-center text-primary-foreground font-bold"
                  style={{ backgroundColor: user?.profileColor || '#6366f1' }}
                >
                   {user?.username[0].toUpperCase()}
                </div>
                <div>
                  <div className="font-semibold">{user?.username}</div>
                  <div className="text-xs text-muted-foreground">Just now</div>
                </div>
              </div>
              <div className="bg-yellow-50 text-yellow-600 px-3 py-1 rounded-full font-bold text-sm flex items-center gap-1">
                <Star className="h-3 w-3 fill-current" />
                {rating[0]}
              </div>
           </div>
           
           <div className="space-y-4">
             <p className="text-foreground/90 leading-relaxed min-h-[100px] whitespace-pre-wrap">
               {reviewText || <span className="text-muted-foreground italic">Start typing to preview your review...</span>}
             </p>
             
             {tags.length > 0 && (
               <div className="flex flex-wrap gap-2 pt-4 border-t border-dashed">
                 {tags.map(tag => (
                   <span key={tag} className="text-xs font-medium text-muted-foreground bg-muted px-2 py-1 rounded-md">
                     #{tag}
                   </span>
                 ))}
               </div>
             )}
           </div>
         </div>
      </div>
    </div>
  </main>
</div>
);
}
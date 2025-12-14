import { Navbar } from "@/components/layout/navbar";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from "@/components/ui/select";
import { MovieCard } from "@/components/ui/movie-card";
import { Search as SearchIcon, X } from "lucide-react";
import { useEffect, useState } from "react";
import { useSearch } from "wouter";
import api from "@/lib/api";
import { useToast } from "@/hooks/use-toast";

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

interface Tag {
  tagId: string;
  tagName: string;
  createdAt: string;
  usageCount: number;
}

export default function Search() {
  const search = useSearch();
  const searchParams = new URLSearchParams(search);
  const initialQuery = searchParams.get("q") || "";
  const initialTag = searchParams.get("tag");
  const { toast } = useToast();

  const [query, setQuery] = useState(initialQuery);
  const [selectedTags, setSelectedTags] = useState<string[]>(initialTag ? [initialTag] : []);
  const [tagInput, setTagInput] = useState("");
  const [genre, setGenre] = useState("all");
  const [results, setResults] = useState<Film[]>([]);
  const [allTags, setAllTags] = useState<Tag[]>([]);
  const [loading, setLoading] = useState(false);
  const [searching, setSearching] = useState(false);

  useEffect(() => {
    loadTags();
    if (initialQuery || initialTag) {
      performSearch();
    }
  }, []);

  const loadTags = async () => {
    try {
      const response = await api.get<Tag[]>('/tag/popular?count=30');
      console.log('Tags loaded:', response.data);
      
      if (Array.isArray(response.data)) {
        setAllTags(response.data);
      } else {
        setAllTags([]);
      }
    } catch (error) {
      console.error('Error loading tags:', error);
      setAllTags([]);
    }
  };

  const fetchFromOmdb = async (title: string): Promise<Film | null> => {
    try {
      console.log('Fetching from OMDb:', title);
      const response = await api.post<Film>('/film/fetch-omdb', {
        title: title
      });
      
      toast({
        title: "Movie Added!",
        description: `"${response.data.title}" has been added from OMDb.`,
        className: "bg-green-50 border-green-200"
      });
      
      return response.data;
    } catch (error: any) {
      console.error('Error fetching from OMDb:', error);
      console.error('Response data:', error.response?.data);
      
      // Don't show error toast for 404 (movie not found in OMDb)
      if (error.response?.status !== 404) {
        const errorMessage = error.response?.data?.message || 
                            error.response?.data?.error || 
                            'Could not fetch movie from OMDb';
        
        toast({
          title: "Error",
          description: errorMessage,
          variant: "destructive"
        });
      }
      
      return null;
    }
  };

  const performSearch = async () => {
    try {
      setSearching(true);
      
      // If there are tags, search by tags
      if (selectedTags.length > 0) {
        console.log('Searching by tags:', selectedTags);
        
        // ✅ FIXED: Send tags as JSON array directly
        const response = await api.post<Film[]>('/film/search-by-tags', selectedTags, {
          params: { pageNumber: 1, pageSize: 50 },
          headers: {
            'Content-Type': 'application/json'
          }
        });
        
        console.log('Tag search response:', response.data);
        let films = Array.isArray(response.data) ? response.data : [];

        // Filter by title if query exists
        if (query) {
          films = films.filter(f => f.title.toLowerCase().includes(query.toLowerCase()));
        }

        // Filter by genre if selected
        if (genre !== "all") {
          films = films.filter(f => f.genre && f.genre.toLowerCase().includes(genre.toLowerCase()));
        }

        setResults(films);
      } 
      // Otherwise search by title
      else if (query) {
        const response = await api.get<Film[]>('/film/search', {
          params: { title: query, pageNumber: 1, pageSize: 50 }
        });
        let films = Array.isArray(response.data) ? response.data : [];

        // If no results found, automatically try fetching from OMDb
        if (films.length === 0) {
          console.log('No results in database, trying OMDb...');
          const omdbFilm = await fetchFromOmdb(query);
          if (omdbFilm) {
            films = [omdbFilm];
          }
        }

        // Filter by genre if selected
        if (genre !== "all") {
          films = films.filter(f => f.genre && f.genre.toLowerCase().includes(genre.toLowerCase()));
        }

        setResults(films);
      }
      // Load all films if no filters
      else {
        const response = await api.get<Film[]>('/film', {
          params: { pageNumber: 1, pageSize: 50 }
        });
        let films = Array.isArray(response.data) ? response.data : [];

        // Filter by genre if selected
        if (genre !== "all") {
          films = films.filter(f => f.genre && f.genre.toLowerCase().includes(genre.toLowerCase()));
        }

        setResults(films);
      }
    } catch (error) {
      console.error('Error searching:', error);
      toast({
        title: "Search Error",
        description: "Could not perform search. Please try again.",
        variant: "destructive"
      });
      setResults([]);
    } finally {
      setSearching(false);
    }
  };

  const toggleTag = (tag: string) => {
    if (selectedTags.includes(tag)) {
      setSelectedTags(selectedTags.filter(t => t !== tag));
    } else {
      setSelectedTags([...selectedTags, tag]);
    }
  };

  const handleAddTag = (e: React.KeyboardEvent) => {
    if (e.key === 'Enter' && tagInput.trim()) {
      e.preventDefault();
      if (!selectedTags.includes(tagInput.trim())) {
        setSelectedTags([...selectedTags, tagInput.trim()]);
      }
      setTagInput("");
    }
  };

  const removeTag = (tagToRemove: string) => {
    setSelectedTags(selectedTags.filter(tag => tag !== tagToRemove));
  };

  return (
    <div className="min-h-screen bg-background pb-20">
      <Navbar />

      <main className="container mx-auto px-4 py-8">
        <div className="max-w-4xl mx-auto space-y-8">
          <div className="text-center space-y-2">
            <h1 className="text-3xl font-heading font-bold">Advanced Search</h1>
            <p className="text-muted-foreground">Find your next favorite movie with specific criteria.</p>
          </div>

          <div className="bg-white rounded-2xl p-6 shadow-md border border-border/50 space-y-6">
            <div className="grid md:grid-cols-2 gap-6">
              <div className="space-y-2">
                <Label>Title or Keyword</Label>
                <div className="relative">
                  <SearchIcon className="absolute left-3 top-1/2 -translate-y-1/2 h-4 w-4 text-muted-foreground" />
                  <Input 
                    placeholder="e.g. Inception" 
                    className="pl-9 rounded-lg" 
                    value={query}
                    onChange={(e) => setQuery(e.target.value)}
                    onKeyDown={(e) => e.key === 'Enter' && performSearch()}
                  />
                </div>
              </div>

              <div className="space-y-2">
                <Label>Genre</Label>
                <Select value={genre} onValueChange={setGenre}>
                  <SelectTrigger className="rounded-lg">
                    <SelectValue placeholder="Select Genre" />
                  </SelectTrigger>
                  <SelectContent>
                    <SelectItem value="all">All Genres</SelectItem>
                    <SelectItem value="action">Action</SelectItem>
                    <SelectItem value="sci-fi">Sci-Fi</SelectItem>
                    <SelectItem value="romance">Romance</SelectItem>
                    <SelectItem value="fantasy">Fantasy</SelectItem>
                    <SelectItem value="thriller">Thriller</SelectItem>
                    <SelectItem value="comedy">Comedy</SelectItem>
                    <SelectItem value="drama">Drama</SelectItem>
                    <SelectItem value="horror">Horror</SelectItem>
                  </SelectContent>
                </Select>
              </div>
            </div>

            <div className="space-y-2">
              <Label>Tags (Films must contain all selected tags)</Label>
              <div className="flex flex-wrap gap-2 mb-2">
                  {selectedTags.map(tag => (
                    <span key={tag} className="bg-primary/10 text-primary-foreground px-3 py-1 rounded-full text-sm flex items-center gap-1 border border-primary/20">
                      {tag}
                      <X className="h-3 w-3 cursor-pointer hover:text-destructive" onClick={() => removeTag(tag)} />
                    </span>
                  ))}
              </div>
              <Input 
                  placeholder="Type a custom tag and press Enter" 
                  value={tagInput}
                  onChange={(e) => setTagInput(e.target.value)}
                  onKeyDown={handleAddTag}
                  className="rounded-lg mb-4"
              />
              <Label className="text-xs text-muted-foreground mt-4 block mb-2">Popular Tags</Label>
              <div className="flex flex-wrap gap-2">
                {Array.isArray(allTags) && allTags.length > 0 ? (
                  allTags.map(tag => (
                    <div 
                      key={tag.tagId}
                      onClick={() => toggleTag(tag.tagName)}
                      className={`
                        cursor-pointer px-3 py-1 rounded-full text-sm border transition-all
                        ${selectedTags.includes(tag.tagName)
                          ? 'bg-primary text-primary-foreground border-primary shadow-sm' 
                          : 'bg-muted text-muted-foreground border-transparent hover:bg-muted/80'}
                      `}
                    >
                      {tag.tagName} ({tag.usageCount})
                    </div>
                  ))
                ) : (
                  <div className="text-sm text-muted-foreground">No tags available yet</div>
                )}
              </div>
            </div>
            
            <div className="pt-2 flex justify-end">
              <Button 
                size="lg" 
                onClick={performSearch}
                disabled={searching}
                className="w-full md:w-auto rounded-full bg-secondary text-secondary-foreground hover:bg-secondary/90 px-8"
              >
                {searching ? 'Searching...' : `Search (${results.length} results)`}
              </Button>
            </div>
          </div>

          {/* Results */}
          <div className="space-y-4">
             <h2 className="text-xl font-heading font-semibold">Results</h2>
             {results.length > 0 ? (
               <div className="grid grid-cols-2 sm:grid-cols-3 md:grid-cols-4 gap-6">
                 {results.map(film => (
                   <MovieCard 
                     key={film.filmId} 
                     movie={{
                       id: film.filmId,
                       title: film.title,
                       year: new Date(film.filmYear).getFullYear().toString(),
                       image: film.posterUrl,
                       rating: film.averageRating,
                       tags: Array.isArray(film.tags) ? film.tags.slice(0, 2) : []
                     }}
                   />
                 ))}
               </div>
             ) : (
               <div className="text-center py-12 text-muted-foreground bg-white/50 rounded-2xl border border-dashed">
                 {searching ? 'Searching...' : 'No movies found. Try a different search.'}
               </div>
             )}
          </div>
        </div>
      </main>
    </div>
  );
}
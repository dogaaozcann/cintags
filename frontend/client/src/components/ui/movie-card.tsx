import { Movie } from "@/lib/mockData";
import { Link } from "wouter";
import { Star } from "lucide-react";
import { cn } from "@/lib/utils";

interface MovieCardProps {
  movie: Movie;
  className?: string;
}

export function MovieCard({ movie, className }: MovieCardProps) {
  return (
    <Link href={`/movie/${movie.id}`}>
      <div 
        className={cn(
          "group relative flex flex-col gap-2 cursor-pointer transition-transform hover:-translate-y-1",
          className
        )}
      >
        <div className="relative aspect-[2/3] overflow-hidden rounded-xl shadow-md bg-muted">
          <img 
            src={movie.image} 
            alt={movie.title} 
            className="h-full w-full object-cover transition-transform duration-500 group-hover:scale-105"
          />
          <div className="absolute inset-0 bg-gradient-to-t from-black/40 to-transparent opacity-0 group-hover:opacity-100 transition-opacity" />
          
          <div className="absolute top-2 right-2 bg-white/90 backdrop-blur-sm px-2 py-1 rounded-full flex items-center gap-1 shadow-sm">
            <Star className="h-3 w-3 fill-yellow-400 text-yellow-400" />
            <span className="text-xs font-bold text-foreground">{movie.rating}</span>
          </div>
        </div>
        
        <div className="space-y-1">
          <h3 className="font-heading font-semibold text-lg leading-tight text-foreground group-hover:text-secondary-foreground transition-colors">
            {movie.title}
          </h3>
          <p className="text-sm text-muted-foreground">{movie.year}</p>
        </div>
      </div>
    </Link>
  );
}

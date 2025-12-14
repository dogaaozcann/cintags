import { Link, useLocation } from "wouter";
import { Button } from "@/components/ui/button";
import { Film, Search, User, LogOut } from "lucide-react";
import { useAuth } from "@/lib/auth";
import { Avatar, AvatarFallback } from "@/components/ui/avatar";

export function Navbar() {
  const [location] = useLocation();
  const { user, isAuthenticated } = useAuth();

  return (
    <nav className="sticky top-0 z-50 w-full border-b border-border/40 bg-background/95 backdrop-blur supports-[backdrop-filter]:bg-background/60">
      <div className="container mx-auto flex h-16 items-center justify-between px-4">
        <Link href="/">
          <div className="flex items-center gap-2 cursor-pointer">
            <div className="flex items-center justify-center w-10 h-10 rounded-lg bg-gradient-to-br from-primary to-secondary">
              <Film className="h-6 w-6 text-primary-foreground" />
            </div>
            <span className="text-2xl font-heading font-bold bg-gradient-to-r from-primary to-secondary bg-clip-text text-transparent">
              CinTags
            </span>
          </div>
        </Link>

        <div className="flex items-center gap-4">
          <Link href="/search">
            <Button
              variant={location === "/search" ? "default" : "ghost"}
              size="sm"
              className="gap-2 rounded-full"
            >
              <Search className="h-4 w-4" />
              <span className="hidden sm:inline">Search</span>
            </Button>
          </Link>

          {isAuthenticated && user ? (
            <>
              <Link href="/profile">
                <Button
                  variant={location === "/profile" ? "default" : "ghost"}
                  size="sm"
                  className="gap-2 rounded-full"
                >
                  <Avatar className="h-6 w-6">
                    <AvatarFallback 
                      className="text-xs text-primary-foreground"
                      style={{ backgroundColor: user.profileColor }}
                    >
                      {user.username[0].toUpperCase()}
                    </AvatarFallback>
                  </Avatar>
                  <span className="hidden sm:inline">{user.username}</span>
                </Button>
              </Link>

              <Link href="/auth?mode=logout">
                <Button
                  variant="ghost"
                  size="sm"
                  className="gap-2 rounded-full text-destructive hover:text-destructive"
                >
                  <LogOut className="h-4 w-4" />
                  <span className="hidden sm:inline">Logout</span>
                </Button>
              </Link>
            </>
          ) : (
            <Link href="/auth?mode=login">
              <Button
                size="sm"
                className="gap-2 rounded-full bg-gradient-to-r from-primary to-secondary"
              >
                <User className="h-4 w-4" />
                <span>Login</span>
              </Button>
            </Link>
          )}
        </div>
      </div>
    </nav>
  );
}
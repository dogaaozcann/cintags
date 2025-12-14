import React, { useEffect, useRef, useState } from "react";
import { useNavigate } from "react-router-dom";

type OmdbMovie = {
  Title: string;
  Year: string;
  imdbID: string;
  Type: string;
  Poster: string;
};

type ReviewItem = {
  reviewId: string;
  username: string;
  rating: number;
  text: string;
  imdbID?: string;
};

const OMDB_KEY = "30cd49a7"; // verdiğin anahtar
const OMDB_BY_ID = (id: string) => `https://www.omdbapi.com/?i=${id}&apikey=${OMDB_KEY}`;
const OMDB_SEARCH = (q: string) => `https://www.omdbapi.com/?apikey=${OMDB_KEY}&s=${encodeURIComponent(q)}`;

const POPULAR_IMDB_IDS = [
  "tt0111161", // Shawshank
  "tt0068646", // Godfather
  "tt0468569", // Dark Knight
  "tt1375666", // Inception
  "tt0137523", // Fight Club
  "tt0120815", // Saving Private Ryan
  "tt0109830", // Forrest Gump
  "tt0133093", // Matrix
  "tt0110912", // Pulp Fiction
  "tt0816692"  // Interstellar
];

export default function Home() {
  const navigate = useNavigate();
  const token = localStorage.getItem("token");
  const [menuOpen, setMenuOpen] = useState(false);

  // filmler, etiketler, yorumlar
  const [popularFilms, setPopularFilms] = useState<OmdbMovie[]>([]);
  const [popularTags, setPopularTags] = useState<string[]>([
    "college", "romance", "action", "thriller", "drama", "comedy",
    "only-one-bed", "shooting", "collage", "revenge", "vampire", "werewolf"
  ]);
  const [popularReviews, setPopularReviews] = useState<ReviewItem[]>([
    { reviewId: "r1", username: "berre", rating: 94, text: "O kadar uzundu ki çok etkilendim, anlatılmaz yaşanır...", imdbID: "tt0111161" },
    { reviewId: "r2", username: "zehra", rating: 88, text: "Görsel şölen. Hikaye bazen dağınık ama oyunculuk muazzam.", imdbID: "tt0468569" },
    { reviewId: "r3", username: "mert", rating: 72, text: "Beklentimin altında kaldı. Tempo düşüyor arada.", imdbID: "tt1375666" },
    { reviewId: "r4", username: "özlem", rating: 95, text: "Tekrar tekrar izlemek isteyeceğim filmlerden.", imdbID: "tt0110912" },
    { reviewId: "r5", username: "tuna", rating: 82, text: "Müzikler ve kurgu çok iyiydi, bayıldım uzun sahnelere.", imdbID: "tt0133093" },
    { reviewId: "r6", username: "ufuk", rating: 78, text: "Küçük ayrıntılar olmasa daha iyi olurdu ama genel olarak seviyorum.", imdbID: "tt0109830" },
  ]);

  // refs for scrolling
  const filmsRef = useRef<HTMLDivElement | null>(null);

  // search state
  const [searchQuery, setSearchQuery] = useState("");

  useEffect(() => {
    loadPopularFilms();
  }, []);

  async function loadPopularFilms() {
    try {
      const promises = POPULAR_IMDB_IDS.map(id =>
        fetch(OMDB_BY_ID(id)).then(r => r.json())
      );
      const results = await Promise.all(promises);
      // OMDb returns different property names; normalize to OmdbMovie
      const movies: OmdbMovie[] = results.map((r: any) => ({
        Title: r.Title,
        Year: r.Year,
        imdbID: r.imdbID || r.imdbID || r.imdbID, // safe
        Type: r.Type || "movie",
        Poster: r.Poster === "N/A" ? "" : r.Poster
      }));
      setPopularFilms(movies);
    } catch (err) {
      console.error("OMDb fetch fail", err);
    }
  }

  // horizontal scroll handlers (step by card width)
  const scrollFilms = (direction: "left" | "right") => {
    const el = filmsRef.current;
    if (!el) return;
    const cardWidth = 260; // card width + gap
    const delta = direction === "left" ? -cardWidth * 3 : cardWidth * 3;
    el.scrollBy({ left: delta, behavior: "smooth" });
  };

  // search submit (basic - redirect to search page with query param)
  const handleSearch = (e?: React.FormEvent) => {
    e?.preventDefault();
    if (!searchQuery.trim()) return;
    navigate(`/search?q=${encodeURIComponent(searchQuery.trim())}`);
  };

  // styles (typed correctly)
  const S: { [k: string]: React.CSSProperties } = {
    page: {
      minHeight: "100vh",
      padding: "30px",
      boxSizing: "border-box",
      background: "linear-gradient(135deg, #ffafbd 0%, #ffc3a0 50%, #ff758c 100%)",
      fontFamily: "'Inter', Arial, sans-serif",
      color: "#222"
    },
    topRow: {
      display: "flex",
      alignItems: "center",
      justifyContent: "center",
      position: "relative",
      marginBottom: 24
    },
    logo: {
      fontSize: 42,
      fontWeight: 900,
      letterSpacing: 2,
      color: "#fff",
      textShadow: "0 6px 18px rgba(0,0,0,0.25)",
      padding: "8px 22px",
      borderRadius: 12,
      background: "linear-gradient(90deg, rgba(255,255,255,0.06), rgba(255,255,255,0.02))"
    },
    profileBox: {
      position: "absolute",
      right: 12,
      top: -8,
      background: "#fff",
      color: "#222",
      padding: "12px 14px",
      borderRadius: 12,
      boxShadow: "0 8px 24px rgba(0,0,0,0.15)",
      minWidth: 160,
      textAlign: "left"
    },
    profileTrigger: {
      position: "absolute",
      left: 12,
      top: 2,
      cursor: "pointer",
      fontSize: 22,
      color: "#fff",
      background: "rgba(0,0,0,0.05)",
      padding: 8,
      borderRadius: 10
    },
    profileMenu: {
      marginTop: 8,
      display: "flex",
      flexDirection: "column",
      gap: 8
    },
    searchRow: {
      display: "flex",
      justifyContent: "center",
      alignItems: "center",
      gap: 12,
      marginBottom: 18
    },
    detailedBtn: {
      background: "#fff",
      color: "#ff758c",
      border: "none",
      padding: "10px 14px",
      borderRadius: 10,
      fontWeight: 700,
      cursor: "pointer",
      boxShadow: "0 6px 18px rgba(0,0,0,0.12)"
    },
    searchInput: {
      width: 520,
      maxWidth: "80vw",
      padding: "12px 18px",
      borderRadius: 999,
      border: "none",
      boxShadow: "0 10px 30px rgba(0,0,0,0.12)",
      fontSize: 16
    },
    sectionTitle: {
      marginTop: 18,
      marginBottom: 12,
      fontSize: 20,
      fontWeight: 800,
      color: "#fff",
      textShadow: "0 4px 10px rgba(0,0,0,0.18)"
    },

    // film carousel
    filmsWrap: {
      display: "flex",
      alignItems: "center",
      gap: 10,
      marginBottom: 22
    },
    arrowBtn: {
      width: 44,
      height: 44,
      borderRadius: 10,
      border: "none",
      background: "rgba(255,255,255,0.9)",
      boxShadow: "0 6px 18px rgba(0,0,0,0.12)",
      cursor: "pointer",
      fontSize: 18
    },
    filmsScroller: {
      display: "flex",
      gap: 14,
      overflowX: "hidden",
      scrollBehavior: "smooth",
      padding: "8px 6px",
      alignItems: "stretch"
    },
    filmCard: {
      minWidth: 260,
      width: 260,
      borderRadius: 12,
      overflow: "hidden",
      background: "#fff",
      boxShadow: "0 10px 30px rgba(0,0,0,0.12)",
      cursor: "pointer",
      display: "flex",
      flexDirection: "column",
      alignItems: "stretch"
    },
    filmPoster: {
      width: "100%",
      height: 380,
      objectFit: "cover",
      background: "#ddd"
    },
    filmBody: {
      padding: 12
    },

    // tags area
    tagsWrap: {
      display: "flex",
      gap: 10,
      flexWrap: "wrap",
      marginBottom: 22
    },
    tagPill: {
      background: "#fff",
      padding: "8px 12px",
      borderRadius: 999,
      cursor: "pointer",
      boxShadow: "0 8px 20px rgba(0,0,0,0.08)",
      fontWeight: 700
    },

    // reviews grid
    reviewsGrid: {
      display: "grid",
      gridTemplateColumns: "repeat(auto-fill, minmax(340px, 1fr))",
      gap: 16
    },
    reviewCard: {
      background: "#fff",
      borderRadius: 12,
      padding: 14,
      boxShadow: "0 10px 30px rgba(0,0,0,0.12)",
      minHeight: 160,
      display: "flex",
      flexDirection: "column",
      justifyContent: "space-between",
      cursor: "pointer"
    },
    reviewHeader: {
      display: "flex",
      justifyContent: "space-between",
      alignItems: "center",
      marginBottom: 8
    },
    ratingPill: {
      background: "#ff758c",
      color: "#fff",
      padding: "6px 8px",
      borderRadius: 8,
      fontWeight: 800
    }
  };

  return (
    <div style={S.page}>
      <div style={S.topRow}>
        <div style={S.profileTrigger} onClick={() => setMenuOpen(!menuOpen)}>
          👤
        </div>

        <div style={S.logo}>CINTAGS</div>

        {/* profile box on the right */}
        <div style={S.profileBox}>
          <div style={{ fontWeight: 800, marginBottom: 6 }}>Profil</div>
          {token ? (
            <>
              <div style={{ color: "#666", marginBottom: 10 }}>Hoş geldin</div>
              <div style={S.profileMenu}>
                <button onClick={() => navigate("/profile")} style={{ padding: 8, borderRadius: 8 }}>Profile</button>
                <button onClick={() => navigate("/my-reviews")} style={{ padding: 8, borderRadius: 8 }}>My Reviews</button>
                <button onClick={() => { localStorage.removeItem("token"); navigate("/"); }} style={{ padding: 8, borderRadius: 8 }}>Logout</button>
              </div>
            </>
          ) : (
            <>
              <div style={{ color: "#666", marginBottom: 10 }}>Giriş yap veya kayıt ol</div>
              <div style={S.profileMenu}>
                <button onClick={() => navigate("/login")} style={{ padding: 8, borderRadius: 8 }}>Login</button>
                <button onClick={() => navigate("/register")} style={{ padding: 8, borderRadius: 8 }}>Register</button>
              </div>
            </>
          )}
        </div>

        {/* optional small dropdown menu (left) */}
        {menuOpen && (
          <div style={{ position: "absolute", left: 12, top: 56, background: "#fff", padding: 10, borderRadius: 8, boxShadow: "0 10px 20px rgba(0,0,0,0.12)" }}>
            {!token ? (
              <>
                <div style={{ padding: 8, cursor: "pointer" }} onClick={() => navigate("/login")}>Login</div>
                <div style={{ padding: 8, cursor: "pointer" }} onClick={() => navigate("/register")}>Register</div>
              </>
            ) : (
              <>
                <div style={{ padding: 8, cursor: "pointer" }} onClick={() => navigate("/profile")}>Profile</div>
                <div style={{ padding: 8, cursor: "pointer" }} onClick={() => navigate("/my-reviews")}>My Reviews</div>
                <div style={{ padding: 8, cursor: "pointer" }} onClick={() => { localStorage.removeItem("token"); navigate("/"); }}>Logout</div>
              </>
            )}
          </div>
        )}
      </div>

      {/* SEARCH */}
      <form onSubmit={handleSearch} style={S.searchRow}>
        <button type="button" style={S.detailedBtn} onClick={() => navigate("/detailed-search")}>Detailed Search</button>
        <input
          style={S.searchInput}
          placeholder="Search movies, series, tags, users..."
          value={searchQuery}
          onChange={(e) => setSearchQuery(e.target.value)}
        />
        <button type="submit" style={{ ...S.detailedBtn, background: "#fff", color: "#ff758c" }}>Search</button>
      </form>

      {/* POPULAR FILMS */}
      <div style={S.sectionTitle}>Popular Films</div>
      <div style={S.filmsWrap}>
        <button aria-label="left" style={S.arrowBtn} onClick={() => scrollFilms("left")}>◀</button>
        <div style={{ flex: 1, overflow: "hidden" }}>
          <div style={S.filmsScroller} ref={filmsRef}>
            {popularFilms.map((m) => (
              <div key={m.imdbID} style={S.filmCard} onClick={() => navigate(`/film/${m.imdbID}`)}>
                {m.Poster ? (
                  // eslint-disable-next-line @next/next/no-img-element
                  <img src={m.Poster} alt={m.Title} style={S.filmPoster} />
                ) : (
                  <div style={{ ...S.filmPoster, display: "flex", alignItems: "center", justifyContent: "center", color: "#999" }}>No Image</div>
                )}
                <div style={S.filmBody}>
                  <div style={{ fontWeight: 800 }}>{m.Title}</div>
                  <div style={{ color: "#666", marginTop: 6 }}>{m.Year} • {m.Type}</div>
                </div>
              </div>
            ))}
          </div>
        </div>
        <button aria-label="right" style={S.arrowBtn} onClick={() => scrollFilms("right")}>▶</button>
      </div>

      {/* POPULAR TAGS */}
      <div style={S.sectionTitle}>Popular Tags</div>
      <div style={S.tagsWrap}>
        {popularTags.map((t) => (
          <div key={t} style={S.tagPill} onClick={() => navigate(`/search?tag=${encodeURIComponent(t)}`)}>
            #{t}
          </div>
        ))}
      </div>

      {/* POPULAR REVIEWS */}
      <div style={S.sectionTitle}>Popular Reviews</div>
      <div style={S.reviewsGrid}>
        {popularReviews.map((r) => (
          <div key={r.reviewId} style={S.reviewCard} onClick={() => r.imdbID && navigate(`/film/${r.imdbID}`)}>
            <div style={S.reviewHeader}>
              <div style={{ fontWeight: 800 }}>{r.username}</div>
              <div style={S.ratingPill}>{r.rating}</div>
            </div>
            <div style={{ color: "#444", lineHeight: 1.4, marginBottom: 8 }}>{r.text}</div>
            <div style={{ color: "#888", fontSize: 12 }}>{/* footer: date or short */}</div>
          </div>
        ))}
      </div>
    </div>
  );
}

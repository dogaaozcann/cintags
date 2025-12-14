import { Navbar } from "@/components/layout/navbar";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { useLocation, useSearch } from "wouter";
import { useEffect, useState } from "react";
import { Tabs, TabsContent, TabsList, TabsTrigger } from "@/components/ui/tabs";
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "@/components/ui/card";
import { useAuth } from "@/lib/auth";
import { useToast } from "@/hooks/use-toast";

export default function Auth() {
  const [location, setLocation] = useLocation();
  const search = useSearch();
  const searchParams = new URLSearchParams(search);
  const mode = searchParams.get("mode") || "login";
  
  const { login, register, logout, isAuthenticated } = useAuth();
  const { toast } = useToast();
  
  const [activeTab, setActiveTab] = useState(mode === "logout" ? "login" : mode);
  const [loading, setLoading] = useState(false);

  // Login form state
  const [loginData, setLoginData] = useState({
    usernameOrEmail: '',
    password: ''
  });

  // Register form state
  const [registerData, setRegisterData] = useState({
    firstName: '',
    lastName: '',
    username: '',
    email: '',
    password: '',
    confirmPassword: ''
  });

  useEffect(() => {
    if (mode === "logout") {
      // stay on logout view
    } else {
      setActiveTab(mode);
    }
  }, [mode]);

  const handleLogin = async () => {
    if (!loginData.usernameOrEmail || !loginData.password) {
      toast({
        title: "Error",
        description: "Please fill in all fields",
        variant: "destructive"
      });
      return;
    }

    setLoading(true);
    try {
      await login({
        usernameOrEmail: loginData.usernameOrEmail,
        password: loginData.password
      });
      
      toast({
        title: "Welcome back!",
        description: "You have successfully logged in.",
        className: "bg-primary/20 border-primary text-primary-foreground"
      });
      
      setTimeout(() => setLocation("/"), 500);
    } catch (error: any) {
      toast({
        title: "Login Failed",
        description: error.message || "Invalid credentials",
        variant: "destructive"
      });
    } finally {
      setLoading(false);
    }
  };

  const handleRegister = async () => {
    // Validation
    if (!registerData.firstName || !registerData.lastName || !registerData.username || 
        !registerData.email || !registerData.password) {
      toast({
        title: "Error",
        description: "Please fill in all fields",
        variant: "destructive"
      });
      return;
    }

    if (registerData.password !== registerData.confirmPassword) {
      toast({
        title: "Error",
        description: "Passwords do not match",
        variant: "destructive"
      });
      return;
    }

    if (registerData.password.length < 6) {
      toast({
        title: "Error",
        description: "Password must be at least 6 characters",
        variant: "destructive"
      });
      return;
    }

    setLoading(true);
    try {
      await register({
        firstName: registerData.firstName,
        lastName: registerData.lastName,
        username: registerData.username,
        email: registerData.email,
        password: registerData.password
      });
      
      toast({
        title: "Welcome to CinTags!",
        description: "Your account has been created.",
        className: "bg-secondary/20 border-secondary text-secondary-foreground"
      });
      
      setTimeout(() => setLocation("/"), 500);
    } catch (error: any) {
      toast({
        title: "Registration Failed",
        description: error.message || "Could not create account",
        variant: "destructive"
      });
    } finally {
      setLoading(false);
    }
  };

  const handleLogout = () => {
    logout();
    toast({
      title: "Logged out",
      description: "See you next time!",
    });
    setLocation("/");
  };

  if (mode === "logout") {
    return (
      <div className="min-h-screen bg-background flex flex-col">
        <Navbar />
        <div className="flex-1 flex items-center justify-center px-4">
          <Card className="w-full max-w-md text-center py-8 shadow-lg border-2 border-primary/20">
             <CardHeader>
               <CardTitle className="text-2xl font-heading">Do you want to logout?</CardTitle>
               <CardDescription>We'll miss you!</CardDescription>
             </CardHeader>
             <CardContent className="flex gap-4 justify-center">
               <Button 
                 className="w-32 rounded-full bg-primary hover:bg-primary/90 text-primary-foreground"
                 onClick={handleLogout}
               >
                 Yes
               </Button>
               <Button 
                 variant="outline" 
                 className="w-32 rounded-full border-secondary text-secondary-foreground hover:bg-secondary/10"
                 onClick={() => setLocation("/")}
               >
                 No
               </Button>
             </CardContent>
          </Card>
        </div>
      </div>
    );
  }

  return (
    <div className="min-h-screen bg-background flex flex-col">
      <Navbar />
      <div className="flex-1 flex items-center justify-center px-4 py-10">
        <Tabs value={activeTab} onValueChange={(val) => setLocation(`/auth?mode=${val}`)} className="w-full max-w-md">
          <TabsList className="grid w-full grid-cols-2 rounded-full p-1 bg-muted h-12">
            <TabsTrigger value="login" className="rounded-full data-[state=active]:bg-white data-[state=active]:shadow-sm">Login</TabsTrigger>
            <TabsTrigger value="register" className="rounded-full data-[state=active]:bg-white data-[state=active]:shadow-sm">Register</TabsTrigger>
          </TabsList>
          
          <TabsContent value="login">
            <Card className="border-none shadow-xl bg-white/50 backdrop-blur-sm mt-4">
            <CardHeader className="space-y-1">
                <CardTitle className="text-2xl font-heading text-center text-primary-foreground">Login to CinTags</CardTitle>
                <CardDescription className="text-center">
                  Welcome back! Enter your details below.
                </CardDescription>
              </CardHeader>
              <CardContent className="space-y-4">
                <div className="space-y-2">
                  <Label htmlFor="username">Username or Email</Label>
                  <Input 
                    id="username" 
                    placeholder="jess_day or email@example.com" 
                    className="rounded-lg"
                    value={loginData.usernameOrEmail}
                    onChange={(e) => setLoginData({ ...loginData, usernameOrEmail: e.target.value })}
                    onKeyDown={(e) => e.key === 'Enter' && handleLogin()}
                  />
                </div>
                <div className="space-y-2">
                  <Label htmlFor="password">Password</Label>
                  <Input 
                    id="password" 
                    type="password" 
                    className="rounded-lg"
                    value={loginData.password}
                    onChange={(e) => setLoginData({ ...loginData, password: e.target.value })}
                    onKeyDown={(e) => e.key === 'Enter' && handleLogin()}
                  />
                </div>
                <Button 
                  onClick={handleLogin}
                  disabled={loading}
                  className="w-full rounded-full bg-primary hover:bg-primary/90 text-primary-foreground mt-4 h-11 text-lg font-medium"
                >
                  {loading ? 'Logging in...' : 'Login'}
                </Button>
                <div className="text-center text-sm text-muted-foreground mt-4">
                  Don't have an account? <span className="text-secondary-foreground font-semibold cursor-pointer" onClick={() => setLocation("/auth?mode=register")}>Register</span>
                </div>
              </CardContent>
            </Card>
          </TabsContent>
          <TabsContent value="register">
         <Card className="border-none shadow-xl bg-white/50 backdrop-blur-sm mt-4">
          <CardHeader className="space-y-1">
            <CardTitle className="text-2xl font-heading text-center text-secondary-foreground">Welcome to CinTags!</CardTitle>
            <CardDescription className="text-center">
              Create an account to start tracking your movies.
            </CardDescription>
          </CardHeader>
          <CardContent className="space-y-4">
            <div className="grid grid-cols-2 gap-4">
              <div className="space-y-2">
                <Label htmlFor="firstName">First Name</Label>
               <Input 
                 id="firstName" 
                 placeholder="Jessica" 
                 className="rounded-lg"
                 value={registerData.firstName}
                 onChange={(e) => setRegisterData({ ...registerData, firstName: e.target.value })}
               />
              </div>
              <div className="space-y-2">
                <Label htmlFor="lastName">Last Name</Label>
                <Input 
                  id="lastName" 
                  placeholder="Day" 
                  className="rounded-lg"
                  value={registerData.lastName}
                  onChange={(e) => setRegisterData({ ...registerData, lastName: e.target.value })}
                />
              </div>
            </div>
            <div className="space-y-2">
              <Label htmlFor="reg-username">Username</Label>
              <Input 
                id="reg-username" 
                placeholder="jess_day" 
                className="rounded-lg"
                value={registerData.username}
                onChange={(e) => setRegisterData({ ...registerData, username: e.target.value })}
              />
            </div>
            <div className="space-y-2">
              <Label htmlFor="email">Email</Label>
              <Input 
                id="email" 
                type="email" 
                placeholder="jess@example.com" 
                className="rounded-lg"
                value={registerData.email}
                onChange={(e) => setRegisterData({ ...registerData, email: e.target.value })}
              />
            </div>
            <div className="grid grid-cols-2 gap-4">
              <div className="space-y-2">
                <Label htmlFor="reg-password">Password</Label>
                <Input 
                  id="reg-password" 
                  type="password" 
                  className="rounded-lg"
                  value={registerData.password}
                  onChange={(e) => setRegisterData({ ...registerData, password: e.target.value })}
                />
              </div>
              <div className="space-y-2">
                <Label htmlFor="confirm-password">Confirm</Label>
                <Input 
                  id="confirm-password" 
                  type="password" 
                  className="rounded-lg"
                  value={registerData.confirmPassword}
                  onChange={(e) => setRegisterData({ ...registerData, confirmPassword: e.target.value })}
                />
              </div>
            </div>
            <Button 
              onClick={handleRegister}
              disabled={loading}
              className="w-full rounded-full bg-gradient-to-r from-primary to-secondary hover:opacity-90 text-primary-foreground mt-4 h-11 text-lg font-medium"
            >
              {loading ? 'Creating Account...' : 'Create Account'}
            </Button>
             <div className="text-center text-sm text-muted-foreground mt-4">
              Already have an account? <span className="text-primary-foreground font-semibold cursor-pointer" onClick={() => setLocation("/auth?mode=login")}>Login</span>
            </div>
          </CardContent>
        </Card>
      </TabsContent>
    </Tabs>
  </div>
</div>
);
}
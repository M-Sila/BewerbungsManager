import { useState } from "react";
import { useQuery, useQueryClient } from "@tanstack/react-query";
import { getProfile, getGetProfileQueryOptions, useUpdateProfile, useChangePassword } from "@workspace/api-client-react";
import { useAuth } from "@/contexts/AuthContext";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "@/components/ui/card";
import { Alert, AlertDescription } from "@/components/ui/alert";
import { Separator } from "@/components/ui/separator";
import { Loader2, User, Shield, Key } from "lucide-react";

export default function ProfilePage() {
  const { user } = useAuth();
  const queryClient = useQueryClient();

  const { data: profile, isLoading } = useQuery(getGetProfileQueryOptions());

  const updateProfileMutation = useUpdateProfile();
  const changePasswordMutation = useChangePassword();

  const [profileForm, setProfileForm] = useState<{ firstName: string; lastName: string; language: string } | null>(null);
  const [profileError, setProfileError] = useState<string | null>(null);
  const [profileSuccess, setProfileSuccess] = useState(false);

  const [oldPassword, setOldPassword] = useState("");
  const [newPassword, setNewPassword] = useState("");
  const [confirmPassword, setConfirmPassword] = useState("");
  const [passwordError, setPasswordError] = useState<string | null>(null);
  const [passwordSuccess, setPasswordSuccess] = useState(false);

  if (isLoading) {
    return (
      <div className="flex h-64 items-center justify-center">
        <Loader2 className="h-8 w-8 animate-spin text-primary" />
      </div>
    );
  }

  const currentProfile = profileForm ?? {
    firstName: profile?.firstName ?? "",
    lastName: profile?.lastName ?? "",
    language: profile?.language ?? "de",
  };

  const handleProfileSave = async () => {
    setProfileError(null);
    try {
      await updateProfileMutation.mutateAsync({ data: currentProfile });
      setProfileSuccess(true);
      await queryClient.invalidateQueries({ queryKey: ["getProfile"] });
      setTimeout(() => setProfileSuccess(false), 3000);
    } catch (err: unknown) {
      setProfileError(err instanceof Error ? err.message : "Fehler beim Speichern");
    }
  };

  const handlePasswordChange = async (e: React.FormEvent) => {
    e.preventDefault();
    setPasswordError(null);
    if (newPassword !== confirmPassword) {
      setPasswordError("Passwörter stimmen nicht überein");
      return;
    }
    if (newPassword.length < 6) {
      setPasswordError("Passwort muss mindestens 6 Zeichen lang sein");
      return;
    }
    try {
      await changePasswordMutation.mutateAsync({ data: { oldPassword, newPassword } });
      setPasswordSuccess(true);
      setOldPassword("");
      setNewPassword("");
      setConfirmPassword("");
      setTimeout(() => setPasswordSuccess(false), 3000);
    } catch (err: unknown) {
      setPasswordError(err instanceof Error ? err.message : "Fehler beim Ändern des Passworts");
    }
  };

  return (
    <div className="space-y-6 max-w-2xl">
      <div>
        <h1 className="text-2xl font-bold">Profil</h1>
        <p className="text-sm text-muted-foreground">Verwalte deine Kontodaten</p>
      </div>

      <Card>
        <CardHeader>
          <div className="flex items-center gap-2">
            <User className="h-4 w-4 text-muted-foreground" />
            <CardTitle className="text-base">Persönliche Daten</CardTitle>
          </div>
          <CardDescription>Aktualisiere deinen Namen</CardDescription>
        </CardHeader>
        <CardContent className="space-y-4">
          {profileError && (
            <Alert variant="destructive">
              <AlertDescription>{profileError}</AlertDescription>
            </Alert>
          )}
          {profileSuccess && (
            <Alert className="border-green-200 bg-green-50 text-green-800">
              <AlertDescription>Profil erfolgreich gespeichert!</AlertDescription>
            </Alert>
          )}
          <div className="grid grid-cols-2 gap-3">
            <div className="space-y-2">
              <Label>Vorname</Label>
              <Input
                value={currentProfile.firstName}
                onChange={(e) =>
                  setProfileForm({ ...currentProfile, firstName: e.target.value })
                }
              />
            </div>
            <div className="space-y-2">
              <Label>Nachname</Label>
              <Input
                value={currentProfile.lastName}
                onChange={(e) =>
                  setProfileForm({ ...currentProfile, lastName: e.target.value })
                }
              />
            </div>
          </div>
          <div className="space-y-2">
            <Label>E-Mail</Label>
            <Input value={profile?.email ?? ""} disabled className="bg-muted" />
            <p className="text-xs text-muted-foreground">E-Mail kann nicht geändert werden</p>
          </div>
          <div className="flex items-center justify-between">
            <div className="flex items-center gap-2">
              <Shield className="h-4 w-4 text-muted-foreground" />
              <span className="text-sm text-muted-foreground">
                Rolle: <span className="font-medium text-foreground">{user?.role}</span>
              </span>
            </div>
            <Button onClick={handleProfileSave} disabled={updateProfileMutation.isPending} size="sm">
              {updateProfileMutation.isPending && (
                <Loader2 className="mr-2 h-4 w-4 animate-spin" />
              )}
              Speichern
            </Button>
          </div>
        </CardContent>
      </Card>

      <Card>
        <CardHeader>
          <div className="flex items-center gap-2">
            <Key className="h-4 w-4 text-muted-foreground" />
            <CardTitle className="text-base">Passwort ändern</CardTitle>
          </div>
          <CardDescription>Wähle ein sicheres Passwort</CardDescription>
        </CardHeader>
        <CardContent>
          <form onSubmit={handlePasswordChange} className="space-y-4">
            {passwordError && (
              <Alert variant="destructive">
                <AlertDescription>{passwordError}</AlertDescription>
              </Alert>
            )}
            {passwordSuccess && (
              <Alert className="border-green-200 bg-green-50 text-green-800">
                <AlertDescription>Passwort erfolgreich geändert!</AlertDescription>
              </Alert>
            )}
            <div className="space-y-2">
              <Label>Aktuelles Passwort</Label>
              <Input
                type="password"
                value={oldPassword}
                onChange={(e) => setOldPassword(e.target.value)}
                required
              />
            </div>
            <Separator />
            <div className="space-y-2">
              <Label>Neues Passwort</Label>
              <Input
                type="password"
                value={newPassword}
                onChange={(e) => setNewPassword(e.target.value)}
                required
                minLength={6}
              />
            </div>
            <div className="space-y-2">
              <Label>Neues Passwort bestätigen</Label>
              <Input
                type="password"
                value={confirmPassword}
                onChange={(e) => setConfirmPassword(e.target.value)}
                required
              />
            </div>
            <Button type="submit" size="sm" disabled={changePasswordMutation.isPending}>
              {changePasswordMutation.isPending && (
                <Loader2 className="mr-2 h-4 w-4 animate-spin" />
              )}
              Passwort ändern
            </Button>
          </form>
        </CardContent>
      </Card>

      <Card>
        <CardHeader>
          <CardTitle className="text-base">Kontoinfo</CardTitle>
        </CardHeader>
        <CardContent>
          <div className="space-y-2 text-sm text-muted-foreground">
            <div className="flex justify-between">
              <span>Mitglied seit</span>
              <span className="text-foreground">
                {profile?.createdAt
                  ? new Date(profile.createdAt).toLocaleDateString("de-DE")
                  : "–"}
              </span>
            </div>
            <div className="flex justify-between">
              <span>Letzter Login</span>
              <span className="text-foreground">
                {profile?.lastLoginAt
                  ? new Date(profile.lastLoginAt).toLocaleString("de-DE")
                  : "–"}
              </span>
            </div>
          </div>
        </CardContent>
      </Card>
    </div>
  );
}

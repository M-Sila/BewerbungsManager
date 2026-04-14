import { useQuery, useQueryClient } from "@tanstack/react-query";
import { useParams } from "wouter";
import {
  getGetAdminUserQueryOptions,
  getGetAdminUserQueryKey,
  getListAdminUsersQueryKey,
  useToggleUserActive,
  useChangeUserRole,
} from "@workspace/api-client-react";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { Button } from "@/components/ui/button";
import { Badge } from "@/components/ui/badge";
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";
import {
  Tooltip,
  TooltipContent,
  TooltipTrigger,
} from "@/components/ui/tooltip";
import {
  ArrowLeft,
  Loader2,
  UserCheck,
  UserX,
  Pencil,
  Trash2,
  LogIn,
  ShieldCheck,
  Mail,
  Calendar,
  Clock,
  FileText,
  File,
  Globe,
} from "lucide-react";
import { Link } from "wouter";
import { useAuth } from "@/contexts/AuthContext";

export default function AdminUserDetailPage() {
  const { id } = useParams<{ id: string }>();
  const { user: currentUser } = useAuth();
  const queryClient = useQueryClient();

  const { data: adminUser, isLoading } = useQuery(getGetAdminUserQueryOptions(id!));
  const toggleActiveMutation = useToggleUserActive();
  const changeRoleMutation = useChangeUserRole();

  const handleToggleActive = async () => {
    await toggleActiveMutation.mutateAsync({ id: id! });
    await queryClient.invalidateQueries({ queryKey: getGetAdminUserQueryKey(id!) });
    await queryClient.invalidateQueries({ queryKey: getListAdminUsersQueryKey() });
  };

  const handleRoleChange = async (role: string) => {
    await changeRoleMutation.mutateAsync({ id: id!, data: { role } });
    await queryClient.invalidateQueries({ queryKey: getGetAdminUserQueryKey(id!) });
    await queryClient.invalidateQueries({ queryKey: getListAdminUsersQueryKey() });
  };

  if (isLoading) {
    return (
      <div className="flex h-64 items-center justify-center">
        <Loader2 className="h-8 w-8 animate-spin text-primary" />
      </div>
    );
  }

  if (!adminUser) {
    return (
      <div className="flex flex-col items-center gap-4 py-16">
        <p className="text-lg font-medium">Benutzer nicht gefunden</p>
        <Link href="/admin">
          <Button variant="outline">Zurück zur Übersicht</Button>
        </Link>
      </div>
    );
  }

  const isSelf = adminUser.id === currentUser?.id;

  return (
    <div className="space-y-6">
      <div className="flex items-center justify-between gap-4">
        <div className="flex items-center gap-3">
          <Link href="/admin">
            <Button variant="ghost" size="icon">
              <ArrowLeft className="h-4 w-4" />
            </Button>
          </Link>
          <div>
            <h1 className="text-2xl font-bold leading-tight">
              {adminUser.firstName} {adminUser.lastName}
            </h1>
            <p className="text-sm text-muted-foreground">{adminUser.email}</p>
          </div>
        </div>

        <div className="flex items-center gap-2">
          <Tooltip>
            <TooltipTrigger asChild>
              <span>
                <Button variant="outline" size="sm" disabled className="gap-1.5 text-xs">
                  <Pencil className="h-3.5 w-3.5" />
                  Bearbeiten
                </Button>
              </span>
            </TooltipTrigger>
            <TooltipContent>Kommt bald</TooltipContent>
          </Tooltip>

          <Tooltip>
            <TooltipTrigger asChild>
              <span>
                <Button variant="outline" size="sm" disabled className="gap-1.5 text-xs text-blue-600 border-blue-200 hover:bg-blue-50">
                  <LogIn className="h-3.5 w-3.5" />
                  Impersonieren
                </Button>
              </span>
            </TooltipTrigger>
            <TooltipContent>Kommt bald – Als Benutzer einloggen</TooltipContent>
          </Tooltip>

          <Tooltip>
            <TooltipTrigger asChild>
              <span>
                <Button variant="outline" size="sm" disabled className="gap-1.5 text-xs text-red-600 border-red-200 hover:bg-red-50">
                  <Trash2 className="h-3.5 w-3.5" />
                  Löschen
                </Button>
              </span>
            </TooltipTrigger>
            <TooltipContent>Kommt bald</TooltipContent>
          </Tooltip>
        </div>
      </div>

      <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-4">
        <Card>
          <CardHeader className="flex flex-row items-center justify-between pb-2">
            <CardTitle className="text-sm font-medium text-muted-foreground">Status</CardTitle>
            {adminUser.isActive
              ? <UserCheck className="h-4 w-4 text-green-500" />
              : <UserX className="h-4 w-4 text-red-500" />}
          </CardHeader>
          <CardContent>
            <Badge
              variant="outline"
              className={
                adminUser.isActive
                  ? "border-green-200 bg-green-50 text-green-700"
                  : "border-red-200 bg-red-50 text-red-700"
              }
            >
              {adminUser.isActive ? "Aktiv" : "Gesperrt"}
            </Badge>
          </CardContent>
        </Card>

        <Card>
          <CardHeader className="flex flex-row items-center justify-between pb-2">
            <CardTitle className="text-sm font-medium text-muted-foreground">Bewerbungen</CardTitle>
            <FileText className="h-4 w-4 text-muted-foreground" />
          </CardHeader>
          <CardContent>
            <div className="text-3xl font-bold">{adminUser.applicationCount}</div>
          </CardContent>
        </Card>

        <Card>
          <CardHeader className="flex flex-row items-center justify-between pb-2">
            <CardTitle className="text-sm font-medium text-muted-foreground">Dokumente</CardTitle>
            <File className="h-4 w-4 text-muted-foreground" />
          </CardHeader>
          <CardContent>
            <div className="text-3xl font-bold">{adminUser.documentCount}</div>
          </CardContent>
        </Card>

        <Card>
          <CardHeader className="flex flex-row items-center justify-between pb-2">
            <CardTitle className="text-sm font-medium text-muted-foreground">Rolle</CardTitle>
            <ShieldCheck className="h-4 w-4 text-muted-foreground" />
          </CardHeader>
          <CardContent>
            <Badge variant="secondary">{adminUser.role}</Badge>
          </CardContent>
        </Card>
      </div>

      <div className="grid gap-6 lg:grid-cols-2">
        <Card>
          <CardHeader>
            <CardTitle className="text-base">Benutzerinformationen</CardTitle>
          </CardHeader>
          <CardContent className="space-y-4">
            <div className="flex items-center gap-3 text-sm">
              <Mail className="h-4 w-4 text-muted-foreground shrink-0" />
              <div>
                <p className="text-xs text-muted-foreground">E-Mail</p>
                <p className="font-medium">{adminUser.email}</p>
              </div>
            </div>

            <div className="flex items-center gap-3 text-sm">
              <Globe className="h-4 w-4 text-muted-foreground shrink-0" />
              <div>
                <p className="text-xs text-muted-foreground">Sprache</p>
                <p className="font-medium">{adminUser.language ?? "de"}</p>
              </div>
            </div>

            <div className="flex items-center gap-3 text-sm">
              <Calendar className="h-4 w-4 text-muted-foreground shrink-0" />
              <div>
                <p className="text-xs text-muted-foreground">Registriert am</p>
                <p className="font-medium">
                  {new Date(adminUser.createdAt).toLocaleDateString("de-DE", {
                    day: "2-digit",
                    month: "long",
                    year: "numeric",
                  })}
                </p>
              </div>
            </div>

            <div className="flex items-center gap-3 text-sm">
              <Clock className="h-4 w-4 text-muted-foreground shrink-0" />
              <div>
                <p className="text-xs text-muted-foreground">Letzter Login</p>
                <p className="font-medium">
                  {adminUser.lastLoginAt
                    ? new Date(adminUser.lastLoginAt).toLocaleDateString("de-DE", {
                        day: "2-digit",
                        month: "long",
                        year: "numeric",
                        hour: "2-digit",
                        minute: "2-digit",
                      })
                    : "Noch nie"}
                </p>
              </div>
            </div>
          </CardContent>
        </Card>

        <Card>
          <CardHeader>
            <CardTitle className="text-base">Verwaltung</CardTitle>
          </CardHeader>
          <CardContent className="space-y-6">
            <div className="space-y-2">
              <p className="text-sm font-medium">Rolle ändern</p>
              <Select
                value={adminUser.role}
                onValueChange={handleRoleChange}
                disabled={isSelf || changeRoleMutation.isPending}
              >
                <SelectTrigger className="w-40">
                  <SelectValue />
                </SelectTrigger>
                <SelectContent>
                  <SelectItem value="User">User</SelectItem>
                  <SelectItem value="Admin">Admin</SelectItem>
                </SelectContent>
              </Select>
              {isSelf && (
                <p className="text-xs text-muted-foreground">Eigene Rolle kann nicht geändert werden</p>
              )}
            </div>

            <div className="space-y-2">
              <p className="text-sm font-medium">Konto-Status</p>
              {isSelf ? (
                <p className="text-xs text-muted-foreground">Eigenes Konto kann nicht gesperrt werden</p>
              ) : (
                <Button
                  variant={adminUser.isActive ? "outline" : "default"}
                  size="sm"
                  className={`gap-2 ${adminUser.isActive ? "border-red-200 text-red-700 hover:bg-red-50" : "bg-green-600 hover:bg-green-700"}`}
                  onClick={handleToggleActive}
                  disabled={toggleActiveMutation.isPending}
                >
                  {toggleActiveMutation.isPending ? (
                    <Loader2 className="h-3.5 w-3.5 animate-spin" />
                  ) : adminUser.isActive ? (
                    <>
                      <UserX className="h-3.5 w-3.5" />
                      Konto sperren
                    </>
                  ) : (
                    <>
                      <UserCheck className="h-3.5 w-3.5" />
                      Konto aktivieren
                    </>
                  )}
                </Button>
              )}
            </div>
          </CardContent>
        </Card>
      </div>
    </div>
  );
}

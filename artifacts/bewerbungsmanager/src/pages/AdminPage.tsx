import { useState } from "react";
import { useQuery, useQueryClient } from "@tanstack/react-query";
import {
  getAdminStats,
  listAdminUsers,
  getListAdminUsersQueryKey,
  useToggleUserActive,
  useChangeUserRole,
} from "@workspace/api-client-react";
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "@/components/ui/card";
import { Button } from "@/components/ui/button";
import { Badge } from "@/components/ui/badge";
import { Input } from "@/components/ui/input";
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table";
import { Loader2, Users, UserCheck, ShieldCheck, Search, ToggleLeft, ToggleRight } from "lucide-react";
import { useAuth } from "@/contexts/AuthContext";

export default function AdminPage() {
  const { user } = useAuth();
  const queryClient = useQueryClient();
  const [search, setSearch] = useState("");
  const [page, setPage] = useState(1);

  const toggleActiveMutation = useToggleUserActive();
  const changeRoleMutation = useChangeUserRole();

  const { data: stats, isLoading: statsLoading } = useQuery({
    queryKey: ["adminStats"],
    queryFn: () => getAdminStats(),
  });

  const { data: usersData, isLoading: usersLoading } = useQuery({
    queryKey: getListAdminUsersQueryKey({ page, pageSize: 20, search: search || undefined }),
    queryFn: () => listAdminUsers({ page, pageSize: 20, search: search || undefined }),
  });

  if (user?.role !== "Admin") {
    return (
      <div className="flex h-64 flex-col items-center justify-center gap-3 text-center">
        <ShieldCheck className="h-10 w-10 text-muted-foreground/40" />
        <p className="font-medium">Zugriff verweigert</p>
        <p className="text-sm text-muted-foreground">
          Nur Administratoren können diesen Bereich sehen
        </p>
      </div>
    );
  }

  const handleToggleActive = async (userId: string) => {
    await toggleActiveMutation.mutateAsync({ id: userId });
    await queryClient.invalidateQueries({ queryKey: getListAdminUsersQueryKey() });
  };

  const handleRoleChange = async (userId: string, role: string) => {
    await changeRoleMutation.mutateAsync({ id: userId, data: { role } });
    await queryClient.invalidateQueries({ queryKey: getListAdminUsersQueryKey() });
  };

  return (
    <div className="space-y-6">
      <div>
        <h1 className="text-2xl font-bold">Admin-Panel</h1>
        <p className="text-sm text-muted-foreground">Systemverwaltung und Benutzerübersicht</p>
      </div>

      <div className="grid gap-4 sm:grid-cols-3">
        <Card>
          <CardHeader className="flex flex-row items-center justify-between pb-2">
            <CardTitle className="text-sm font-medium text-muted-foreground">
              Benutzer gesamt
            </CardTitle>
            <Users className="h-4 w-4 text-muted-foreground" />
          </CardHeader>
          <CardContent>
            <div className="text-3xl font-bold">
              {statsLoading ? <Loader2 className="h-5 w-5 animate-spin" /> : stats?.totalUsers ?? 0}
            </div>
          </CardContent>
        </Card>
        <Card>
          <CardHeader className="flex flex-row items-center justify-between pb-2">
            <CardTitle className="text-sm font-medium text-muted-foreground">
              Aktive Benutzer
            </CardTitle>
            <UserCheck className="h-4 w-4 text-green-500" />
          </CardHeader>
          <CardContent>
            <div className="text-3xl font-bold text-green-600">
              {statsLoading ? <Loader2 className="h-5 w-5 animate-spin" /> : stats?.activeUsers ?? 0}
            </div>
          </CardContent>
        </Card>
        <Card>
          <CardHeader className="flex flex-row items-center justify-between pb-2">
            <CardTitle className="text-sm font-medium text-muted-foreground">
              Bewerbungen
            </CardTitle>
            <ShieldCheck className="h-4 w-4 text-blue-500" />
          </CardHeader>
          <CardContent>
            <div className="text-3xl font-bold text-blue-600">
              {statsLoading ? <Loader2 className="h-5 w-5 animate-spin" /> : stats?.totalApplications ?? 0}
            </div>
          </CardContent>
        </Card>
      </div>

      <Card>
        <CardHeader>
          <CardTitle className="text-base">Benutzerverwaltung</CardTitle>
          <CardDescription>Alle registrierten Benutzer</CardDescription>
        </CardHeader>
        <CardContent className="space-y-4">
          <div className="relative">
            <Search className="absolute left-3 top-1/2 h-4 w-4 -translate-y-1/2 text-muted-foreground" />
            <Input
              placeholder="Benutzer suchen..."
              className="pl-9"
              value={search}
              onChange={(e) => {
                setSearch(e.target.value);
                setPage(1);
              }}
            />
          </div>

          {usersLoading ? (
            <div className="flex h-40 items-center justify-center">
              <Loader2 className="h-6 w-6 animate-spin text-primary" />
            </div>
          ) : (
            <div className="rounded-md border overflow-x-auto">
              <Table>
                <TableHeader>
                  <TableRow>
                    <TableHead>Name</TableHead>
                    <TableHead>E-Mail</TableHead>
                    <TableHead>Rolle</TableHead>
                    <TableHead>Status</TableHead>
                    <TableHead>Bewerbungen</TableHead>
                    <TableHead className="text-right">Aktionen</TableHead>
                  </TableRow>
                </TableHeader>
                <TableBody>
                  {usersData?.items?.map((u) => (
                    <TableRow key={u.id}>
                      <TableCell className="font-medium">
                        {u.firstName} {u.lastName}
                      </TableCell>
                      <TableCell className="text-muted-foreground text-sm">
                        {u.email}
                      </TableCell>
                      <TableCell>
                        <Select
                          value={u.role ?? "User"}
                          onValueChange={(role) => handleRoleChange(u.id!, role)}
                          disabled={u.id === user?.id}
                        >
                          <SelectTrigger className="h-8 w-24 text-xs">
                            <SelectValue />
                          </SelectTrigger>
                          <SelectContent>
                            <SelectItem value="User">User</SelectItem>
                            <SelectItem value="Admin">Admin</SelectItem>
                          </SelectContent>
                        </Select>
                      </TableCell>
                      <TableCell>
                        <span
                          className={`inline-flex items-center rounded-full px-2 py-0.5 text-xs font-medium ${
                            u.isActive
                              ? "bg-green-100 text-green-700"
                              : "bg-red-100 text-red-700"
                          }`}
                        >
                          {u.isActive ? "Aktiv" : "Gesperrt"}
                        </span>
                      </TableCell>
                      <TableCell className="text-muted-foreground text-sm">
                        {u.applicationCount ?? 0}
                      </TableCell>
                      <TableCell className="text-right">
                        {u.id !== user?.id && (
                          <Button
                            size="sm"
                            variant="ghost"
                            className="h-8 gap-1 text-xs"
                            onClick={() => handleToggleActive(u.id!)}
                            disabled={toggleActiveMutation.isPending}
                          >
                            {u.isActive ? (
                              <>
                                <ToggleLeft className="h-3.5 w-3.5" />
                                Sperren
                              </>
                            ) : (
                              <>
                                <ToggleRight className="h-3.5 w-3.5" />
                                Aktivieren
                              </>
                            )}
                          </Button>
                        )}
                      </TableCell>
                    </TableRow>
                  ))}
                </TableBody>
              </Table>
            </div>
          )}

          {(usersData?.totalPages ?? 1) > 1 && (
            <div className="flex items-center justify-center gap-2">
              <Button
                variant="outline"
                size="sm"
                onClick={() => setPage((p) => Math.max(1, p - 1))}
                disabled={page === 1}
              >
                Zurück
              </Button>
              <span className="text-sm text-muted-foreground">
                Seite {page} von {usersData?.totalPages ?? 1}
              </span>
              <Button
                variant="outline"
                size="sm"
                onClick={() => setPage((p) => p + 1)}
                disabled={page >= (usersData?.totalPages ?? 1)}
              >
                Weiter
              </Button>
            </div>
          )}
        </CardContent>
      </Card>
    </div>
  );
}

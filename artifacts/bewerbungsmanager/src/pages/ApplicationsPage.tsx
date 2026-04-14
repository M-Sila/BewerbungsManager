import { useState } from "react";
import { useQuery } from "@tanstack/react-query";
import { listApplications, getListApplicationsQueryKey, useDeleteApplication } from "@workspace/api-client-react";
import { Card, CardContent } from "@/components/ui/card";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Badge } from "@/components/ui/badge";
import { Link } from "wouter";
import {
  Plus,
  Search,
  FileText,
  Trash2,
  Eye,
  Loader2,
  Building2,
  Calendar,
  MapPin,
} from "lucide-react";
import {
  AlertDialog,
  AlertDialogAction,
  AlertDialogCancel,
  AlertDialogContent,
  AlertDialogDescription,
  AlertDialogFooter,
  AlertDialogHeader,
  AlertDialogTitle,
} from "@/components/ui/alert-dialog";
import { useQueryClient } from "@tanstack/react-query";

const statusColors: Record<string, string> = {
  Draft: "bg-gray-100 text-gray-700 border-gray-200",
  Sent: "bg-blue-100 text-blue-700 border-blue-200",
  "Under Review": "bg-yellow-100 text-yellow-700 border-yellow-200",
  Interview: "bg-purple-100 text-purple-700 border-purple-200",
  Offer: "bg-green-100 text-green-700 border-green-200",
  Rejected: "bg-red-100 text-red-700 border-red-200",
  Withdrawn: "bg-gray-100 text-gray-500 border-gray-200",
};

const statusLabels: Record<string, string> = {
  Draft: "Entwurf",
  Sent: "Gesendet",
  "Under Review": "In Prüfung",
  Interview: "Gespräch",
  Offer: "Angebot",
  Rejected: "Abgelehnt",
  Withdrawn: "Zurückgezogen",
};

export default function ApplicationsPage() {
  const [search, setSearch] = useState("");
  const [deleteId, setDeleteId] = useState<string | null>(null);
  const queryClient = useQueryClient();
  const deleteMutation = useDeleteApplication();

  const { data, isLoading } = useQuery({
    queryKey: getListApplicationsQueryKey({ search: search || undefined }),
    queryFn: () => listApplications({ search: search || undefined }),
  });

  const applications = data?.items ?? [];

  const handleDelete = async () => {
    if (!deleteId) return;
    await deleteMutation.mutateAsync({ id: deleteId });
    setDeleteId(null);
    await queryClient.invalidateQueries({ queryKey: getListApplicationsQueryKey() });
  };

  return (
    <div className="space-y-5">
      <div className="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
        <div>
          <h1 className="text-2xl font-bold">Bewerbungen</h1>
          <p className="text-sm text-muted-foreground">
            {data?.total ?? 0} Bewerbung{(data?.total ?? 0) !== 1 ? "en" : ""} gesamt
          </p>
        </div>
        <Link href="/applications/new">
          <Button className="gap-2">
            <Plus className="h-4 w-4" />
            Neue Bewerbung
          </Button>
        </Link>
      </div>

      <div className="relative">
        <Search className="absolute left-3 top-1/2 h-4 w-4 -translate-y-1/2 text-muted-foreground" />
        <Input
          placeholder="Suche nach Unternehmen, Stelle..."
          className="pl-9"
          value={search}
          onChange={(e) => setSearch(e.target.value)}
        />
      </div>

      {isLoading ? (
        <div className="flex h-40 items-center justify-center">
          <Loader2 className="h-6 w-6 animate-spin text-primary" />
        </div>
      ) : applications.length === 0 ? (
        <Card>
          <CardContent className="flex flex-col items-center gap-3 py-16 text-center">
            <FileText className="h-12 w-12 text-muted-foreground/40" />
            <div>
              <p className="font-medium text-foreground">Noch keine Bewerbungen</p>
              <p className="text-sm text-muted-foreground">
                {search
                  ? "Keine Ergebnisse für deine Suche"
                  : "Lege deine erste Bewerbung an"}
              </p>
            </div>
            {!search && (
              <Link href="/applications/new">
                <Button variant="outline" className="mt-2 gap-2">
                  <Plus className="h-4 w-4" />
                  Erste Bewerbung anlegen
                </Button>
              </Link>
            )}
          </CardContent>
        </Card>
      ) : (
        <div className="grid gap-3">
          {applications.map((app) => (
            <Card
              key={app.id}
              className="hover:shadow-md transition-shadow group"
            >
              <CardContent className="flex items-center gap-4 py-4 px-5">
                <div className="flex h-10 w-10 shrink-0 items-center justify-center rounded-full bg-primary/10">
                  <Building2 className="h-5 w-5 text-primary" />
                </div>
                <div className="flex-1 min-w-0">
                  <div className="flex flex-wrap items-center gap-2">
                    <p className="font-semibold text-foreground truncate">{app.company}</p>
                    <span
                      className={`inline-flex items-center rounded-full border px-2 py-0.5 text-xs font-medium ${statusColors[app.status ?? "Draft"] ?? "bg-gray-100"}`}
                    >
                      {statusLabels[app.status ?? "Draft"] ?? app.status}
                    </span>
                  </div>
                  <p className="text-sm text-muted-foreground truncate">{app.jobTitle}</p>
                  <div className="flex flex-wrap gap-3 mt-1">
                    {app.location && (
                      <span className="flex items-center gap-1 text-xs text-muted-foreground">
                        <MapPin className="h-3 w-3" />
                        {app.location}
                      </span>
                    )}
                    {app.applicationDate && (
                      <span className="flex items-center gap-1 text-xs text-muted-foreground">
                        <Calendar className="h-3 w-3" />
                        {new Date(app.applicationDate).toLocaleDateString("de-DE")}
                      </span>
                    )}
                  </div>
                </div>
                <div className="flex shrink-0 gap-2 opacity-0 group-hover:opacity-100 transition-opacity">
                  <Link href={`/applications/${app.id}`}>
                    <Button size="sm" variant="outline" className="gap-1">
                      <Eye className="h-3.5 w-3.5" />
                      Details
                    </Button>
                  </Link>
                  <Button
                    size="sm"
                    variant="ghost"
                    className="text-destructive hover:text-destructive hover:bg-destructive/10"
                    onClick={() => setDeleteId(app.id!)}
                  >
                    <Trash2 className="h-3.5 w-3.5" />
                  </Button>
                </div>
              </CardContent>
            </Card>
          ))}
        </div>
      )}

      <AlertDialog open={!!deleteId} onOpenChange={() => setDeleteId(null)}>
        <AlertDialogContent>
          <AlertDialogHeader>
            <AlertDialogTitle>Bewerbung löschen?</AlertDialogTitle>
            <AlertDialogDescription>
              Diese Aktion kann nicht rückgängig gemacht werden. Die Bewerbung wird
              endgültig gelöscht.
            </AlertDialogDescription>
          </AlertDialogHeader>
          <AlertDialogFooter>
            <AlertDialogCancel>Abbrechen</AlertDialogCancel>
            <AlertDialogAction
              className="bg-destructive text-destructive-foreground hover:bg-destructive/90"
              onClick={handleDelete}
            >
              Löschen
            </AlertDialogAction>
          </AlertDialogFooter>
        </AlertDialogContent>
      </AlertDialog>
    </div>
  );
}

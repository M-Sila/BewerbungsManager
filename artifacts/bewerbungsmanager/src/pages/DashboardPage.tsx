import { useQuery } from "@tanstack/react-query";
import { getDashboardSummary, getGetDashboardSummaryQueryOptions } from "@workspace/api-client-react";
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "@/components/ui/card";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Link } from "wouter";
import {
  FileText,
  TrendingUp,
  Clock,
  CheckCircle,
  XCircle,
  Plus,
  Loader2,
  CalendarDays,
} from "lucide-react";
import { useAuth } from "@/contexts/AuthContext";

const statusColors: Record<string, string> = {
  Draft: "bg-gray-100 text-gray-700",
  Sent: "bg-blue-100 text-blue-700",
  "Under Review": "bg-yellow-100 text-yellow-700",
  Interview: "bg-purple-100 text-purple-700",
  Offer: "bg-green-100 text-green-700",
  Rejected: "bg-red-100 text-red-700",
  Withdrawn: "bg-gray-100 text-gray-500",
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

export default function DashboardPage() {
  const { user } = useAuth();
  const { data, isLoading } = useQuery(getGetDashboardSummaryQueryOptions());

  if (isLoading) {
    return (
      <div className="flex h-64 items-center justify-center">
        <Loader2 className="h-8 w-8 animate-spin text-primary" />
      </div>
    );
  }

  const summary = data;
  const statusEntries = Object.entries(summary?.applicationsByStatus ?? {});

  return (
    <div className="space-y-6">
      <div className="flex flex-col gap-1 sm:flex-row sm:items-center sm:justify-between">
        <div>
          <h1 className="text-2xl font-bold text-foreground">
            Willkommen, {user?.firstName}!
          </h1>
          <p className="text-sm text-muted-foreground">
            Hier ist eine Übersicht deiner Bewerbungsaktivitäten
          </p>
        </div>
        <Link href="/applications/new">
          <Button className="gap-2">
            <Plus className="h-4 w-4" />
            Neue Bewerbung
          </Button>
        </Link>
      </div>

      <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-4">
        <Card>
          <CardHeader className="flex flex-row items-center justify-between pb-2">
            <CardTitle className="text-sm font-medium text-muted-foreground">
              Gesamt
            </CardTitle>
            <FileText className="h-4 w-4 text-muted-foreground" />
          </CardHeader>
          <CardContent>
            <div className="text-3xl font-bold">{summary?.totalApplications ?? 0}</div>
            <p className="text-xs text-muted-foreground mt-1">Bewerbungen insgesamt</p>
          </CardContent>
        </Card>

        <Card>
          <CardHeader className="flex flex-row items-center justify-between pb-2">
            <CardTitle className="text-sm font-medium text-muted-foreground">
              Aktiv
            </CardTitle>
            <TrendingUp className="h-4 w-4 text-blue-500" />
          </CardHeader>
          <CardContent>
            <div className="text-3xl font-bold text-blue-600">
              {summary?.activeApplications ?? 0}
            </div>
            <p className="text-xs text-muted-foreground mt-1">Laufende Bewerbungen</p>
          </CardContent>
        </Card>

        <Card>
          <CardHeader className="flex flex-row items-center justify-between pb-2">
            <CardTitle className="text-sm font-medium text-muted-foreground">
              Gespräche
            </CardTitle>
            <Clock className="h-4 w-4 text-purple-500" />
          </CardHeader>
          <CardContent>
            <div className="text-3xl font-bold text-purple-600">
              {summary?.interviewCount ?? 0}
            </div>
            <p className="text-xs text-muted-foreground mt-1">Vorstellungsgespräche</p>
          </CardContent>
        </Card>

        <Card>
          <CardHeader className="flex flex-row items-center justify-between pb-2">
            <CardTitle className="text-sm font-medium text-muted-foreground">
              Erfolgsquote
            </CardTitle>
            <CheckCircle className="h-4 w-4 text-green-500" />
          </CardHeader>
          <CardContent>
            <div className="text-3xl font-bold text-green-600">
              {summary?.successRate?.toFixed(0) ?? 0}%
            </div>
            <p className="text-xs text-muted-foreground mt-1">Angebote / Gesamt</p>
          </CardContent>
        </Card>
      </div>

      <div className="grid gap-4 lg:grid-cols-2">
        <Card>
          <CardHeader>
            <CardTitle className="text-base">Status-Übersicht</CardTitle>
            <CardDescription>Verteilung deiner Bewerbungen</CardDescription>
          </CardHeader>
          <CardContent>
            {statusEntries.length > 0 ? (
              <div className="space-y-3">
                {statusEntries.map(([status, count]) => (
                  <div key={status} className="flex items-center justify-between">
                    <div className="flex items-center gap-2">
                      <span
                        className={`inline-flex items-center rounded-full px-2.5 py-0.5 text-xs font-medium ${statusColors[status] ?? "bg-gray-100 text-gray-700"}`}
                      >
                        {statusLabels[status] ?? status}
                      </span>
                    </div>
                    <span className="text-sm font-semibold">{count as number}</span>
                  </div>
                ))}
              </div>
            ) : (
              <div className="flex flex-col items-center gap-2 py-8 text-center">
                <FileText className="h-8 w-8 text-muted-foreground/50" />
                <p className="text-sm text-muted-foreground">Noch keine Bewerbungen</p>
                <p className="text-xs text-muted-foreground">
                  Statistiken erscheinen, sobald Bewerbungen mit Status vorhanden sind.
                </p>
                <Link href="/applications/new">
                  <Button size="sm" variant="outline">
                    Erste Bewerbung anlegen
                  </Button>
                </Link>
              </div>
            )}
          </CardContent>
        </Card>

        <Card>
          <CardHeader>
            <CardTitle className="text-base">Letzte Bewerbungen</CardTitle>
            <CardDescription>Deine neuesten Aktivitäten</CardDescription>
          </CardHeader>
          <CardContent>
            {summary?.recentApplications && summary.recentApplications.length > 0 ? (
              <div className="space-y-3">
                {summary.recentApplications.slice(0, 5).map((app) => (
                  <Link key={app.id} href={`/applications/${app.id}`}>
                    <div className="flex items-center gap-3 rounded-lg p-2 hover:bg-muted/50 transition-colors cursor-pointer">
                      <div className="flex h-9 w-9 shrink-0 items-center justify-center rounded-full bg-primary/10">
                        <FileText className="h-4 w-4 text-primary" />
                      </div>
                      <div className="flex-1 min-w-0">
                        <p className="text-sm font-medium truncate">{app.company}</p>
                        <p className="text-xs text-muted-foreground truncate">{app.jobTitle}</p>
                      </div>
                      <span
                        className={`shrink-0 inline-flex items-center rounded-full px-2 py-0.5 text-xs font-medium ${statusColors[app.status ?? "Draft"] ?? "bg-gray-100"}`}
                      >
                        {statusLabels[app.status ?? "Draft"] ?? app.status}
                      </span>
                    </div>
                  </Link>
                ))}
              </div>
            ) : (
              <div className="flex flex-col items-center gap-2 py-8 text-center">
                <CalendarDays className="h-8 w-8 text-muted-foreground/50" />
                <p className="text-sm text-muted-foreground">Keine Aktivitäten</p>
              </div>
            )}
          </CardContent>
        </Card>
      </div>

      {(summary?.rejectedCount ?? 0) > 0 && (
        <Card className="border-orange-200 bg-orange-50/50">
          <CardContent className="flex items-center gap-3 pt-4">
            <XCircle className="h-5 w-5 text-orange-500 shrink-0" />
            <div>
              <p className="text-sm font-medium">
                {summary?.rejectedCount} Absage{summary?.rejectedCount !== 1 ? "n" : ""}
              </p>
              <p className="text-xs text-muted-foreground">
                Nicht entmutigen lassen – der richtige Job kommt!
              </p>
            </div>
          </CardContent>
        </Card>
      )}
    </div>
  );
}

import { useQuery } from "@tanstack/react-query";
import { getGetDashboardSummaryQueryOptions } from "@workspace/api-client-react";
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "@/components/ui/card";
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
  Eye,
} from "lucide-react";
import { useAuth } from "@/contexts/AuthContext";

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
  const applications = summary?.applications ?? [];
  const kpis = summary?.kpis;
  const total = kpis?.totalApplications ?? 0;
  const interviews = kpis?.interviews ?? 0;
  const rejections = kpis?.rejections ?? 0;
  const offers = kpis?.offers ?? 0;
  const accepted = kpis?.accepted ?? 0;
  const drafts = kpis?.drafts ?? 0;
  const sent = kpis?.sent ?? 0;
  const successRate = total > 0 ? Math.round((offers / total) * 100) : 0;

  const chartData = [
    { name: "Gesendet", value: sent, color: "#2563eb" },
    { name: "Gespräch", value: interviews, color: "#8b5cf6" },
    { name: "Angebot", value: offers, color: "#eab308" },
    { name: "Angenommen", value: accepted, color: "#10b981" },
    { name: "Absagen", value: rejections, color: "#f97316" },
    { name: "Entwurf", value: drafts, color: "#94a3b8" },
  ].filter((item) => item.value > 0);

  return (
    <div className="space-y-6">
      <div className="flex flex-col gap-1 sm:flex-row sm:items-center sm:justify-between">
        <div>
          <h1 className="text-2xl font-bold text-foreground">Willkommen, {user?.firstName}!</h1>
          <p className="text-sm text-muted-foreground">Hier ist eine Übersicht deiner Bewerbungsaktivitäten</p>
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
            <CardTitle className="text-sm font-medium text-muted-foreground">Gesamt</CardTitle>
            <FileText className="h-4 w-4 text-muted-foreground" />
          </CardHeader>
          <CardContent>
            <div className="text-3xl font-bold">{total}</div>
            <p className="text-xs text-muted-foreground mt-1">Bewerbungen insgesamt</p>
          </CardContent>
        </Card>

        <Card>
          <CardHeader className="flex flex-row items-center justify-between pb-2">
            <CardTitle className="text-sm font-medium text-muted-foreground">Aktiv</CardTitle>
            <TrendingUp className="h-4 w-4 text-blue-500" />
          </CardHeader>
          <CardContent>
            <div className="text-3xl font-bold text-blue-600">{sent + interviews}</div>
            <p className="text-xs text-muted-foreground mt-1">Laufende Bewerbungen</p>
          </CardContent>
        </Card>

        <Card>
          <CardHeader className="flex flex-row items-center justify-between pb-2">
            <CardTitle className="text-sm font-medium text-muted-foreground">Gespräche</CardTitle>
            <Clock className="h-4 w-4 text-purple-500" />
          </CardHeader>
          <CardContent>
            <div className="text-3xl font-bold text-purple-600">{interviews}</div>
            <p className="text-xs text-muted-foreground mt-1">Vorstellungsgespräche</p>
          </CardContent>
        </Card>

        <Card>
          <CardHeader className="flex flex-row items-center justify-between pb-2">
            <CardTitle className="text-sm font-medium text-muted-foreground">Absagen</CardTitle>
            <XCircle className="h-4 w-4 text-orange-500" />
          </CardHeader>
          <CardContent>
            <div className="text-3xl font-bold text-orange-500">{rejections}</div>
            <p className="text-xs text-muted-foreground mt-1">Erhaltene Absagen</p>
          </CardContent>
        </Card>
      </div>

      <div className="grid gap-4 sm:grid-cols-2">
        <Card>
          <CardHeader className="flex flex-row items-center justify-between pb-2">
            <CardTitle className="text-sm font-medium text-muted-foreground">Angebote</CardTitle>
            <CheckCircle className="h-4 w-4 text-green-500" />
          </CardHeader>
          <CardContent>
            <div className="text-3xl font-bold text-green-600">{offers}</div>
            <p className="text-xs text-muted-foreground mt-1">Angebote / Gesamt</p>
          </CardContent>
        </Card>

        <Card>
          <CardHeader className="flex flex-row items-center justify-between pb-2">
            <CardTitle className="text-sm font-medium text-muted-foreground">Erfolgsquote</CardTitle>
            <TrendingUp className="h-4 w-4 text-green-500" />
          </CardHeader>
          <CardContent>
            <div className="text-3xl font-bold text-green-600">{successRate}%</div>
            <p className="text-xs text-muted-foreground mt-1">Angebote / Gesamt</p>
          </CardContent>
        </Card>
      </div>

      <Card>
        <CardHeader>
          <CardTitle className="text-base">Statusverteilung</CardTitle>
          <CardDescription>Kreisdiagramm aller Bewerbungen</CardDescription>
        </CardHeader>
        <CardContent>
          <div className="mx-auto flex max-w-md flex-col gap-4">
            <div
              className="mx-auto h-[280px] w-[280px] rounded-full border"
              style={{
                background:
                  chartData.length > 0
                    ? `conic-gradient(${chartData
                        .reduce<{ css: string; start: number }[]>(
                          (acc, item) => {
                            const totalValue = chartData.reduce((sum, entry) => sum + entry.value, 0) || 1;
                            const previous = acc.length > 0 ? acc[acc.length - 1].start : 0;
                            const angle = (item.value / totalValue) * 360;
                            acc.push({
                              css: `${item.color} ${previous}deg ${previous + angle}deg`,
                              start: previous + angle,
                            });
                            return acc;
                          },
                          []
                        )
                        .map((part) => part.css)
                        .join(", ")})`
                    : "transparent",
              }}
            />
            <div className="grid gap-2 sm:grid-cols-2">
              {chartData.map((item) => (
                <div key={item.name} className="flex items-center gap-2 text-sm">
                  <span className="h-3 w-3 rounded-full" style={{ backgroundColor: item.color }} />
                  <span className="text-muted-foreground">{item.name}</span>
                  <span className="font-medium">{item.value}</span>
                </div>
              ))}
            </div>
          </div>
        </CardContent>
      </Card>

      <Card>
        <CardHeader>
          <CardTitle className="text-base">Bewerbungen</CardTitle>
          <CardDescription>Alle Bewerbungen im Überblick</CardDescription>
        </CardHeader>
        <CardContent className="p-0">
          {applications.length > 0 ? (
            <div className="overflow-hidden rounded-b-lg border-t">
              <div className="grid grid-cols-[1.5fr_1.2fr_0.8fr_0.9fr_0.8fr_0.8fr_auto] gap-4 border-b bg-muted/30 px-4 py-3 text-xs font-semibold uppercase tracking-wide text-muted-foreground">
                <div>Unternehmen / Position</div>
                <div>Status</div>
                <div>Quelle</div>
                <div>Ort</div>
                <div>Datum</div>
                <div>Anhänge</div>
                <div className="text-right">Aktion</div>
              </div>
              <div className="divide-y">
                {applications.map((app) => (
                  <div key={app.id} className="grid grid-cols-[1.5fr_1.2fr_0.8fr_0.9fr_0.8fr_0.8fr_auto] gap-4 px-4 py-4 items-center">
                    <div className="min-w-0">
                      <p className="font-semibold text-foreground truncate">{app.company}</p>
                      <p className="text-sm text-muted-foreground truncate">{app.jobTitle}</p>
                    </div>
                    <div>
                      <span className="inline-flex rounded-full bg-primary/10 px-2 py-0.5 text-xs font-medium text-primary">
                        {app.status}
                      </span>
                    </div>
                    <div className="text-sm text-muted-foreground">{app.source}</div>
                    <div className="text-sm text-muted-foreground">{app.location ?? "-"}</div>
                    <div className="text-sm text-muted-foreground">
                      {new Date(app.applicationDate).toLocaleDateString("de-DE")}
                    </div>
                    <div className="text-sm text-muted-foreground">{app.attachmentCount}</div>
                    <div className="flex justify-end">
                      <Link href={`/applications/${app.id}`}>
                        <Button size="sm" variant="outline" className="gap-1">
                          <Eye className="h-3.5 w-3.5" />
                          Details
                        </Button>
                      </Link>
                    </div>
                  </div>
                ))}
              </div>
            </div>
          ) : (
            <div className="flex flex-col items-center gap-2 py-8 text-center">
              <FileText className="h-8 w-8 text-muted-foreground/50" />
              <p className="text-sm text-muted-foreground">Noch keine Bewerbungen</p>
            </div>
          )}
        </CardContent>
      </Card>

      {rejections > 0 && (
        <Card className="border-orange-200 bg-orange-50/50">
          <CardContent className="flex items-center gap-3 pt-4">
            <XCircle className="h-5 w-5 text-orange-500 shrink-0" />
            <div>
              <p className="text-sm font-medium">
                {rejections} Absage{rejections !== 1 ? "n" : ""}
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

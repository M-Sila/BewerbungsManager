import { useState } from "react";
import { useQueryClient } from "@tanstack/react-query";
import { useLocation } from "wouter";
import { useCreateApplication, getGetDashboardSummaryQueryKey } from "@workspace/api-client-react";
import type { CreateApplicationRequest } from "@workspace/api-client-react";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Textarea } from "@/components/ui/textarea";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from "@/components/ui/select";
import { Alert, AlertDescription } from "@/components/ui/alert";
import { ArrowLeft, Loader2, Save } from "lucide-react";
import { Link } from "wouter";

const statusOptions = [
  { value: "Draft", label: "Entwurf" },
  { value: "Sent", label: "Gesendet" },
  { value: "Under Review", label: "In Prüfung" },
  { value: "Interview", label: "Gespräch" },
  { value: "Offer", label: "Angebot" },
  { value: "Rejected", label: "Abgelehnt" },
  { value: "Withdrawn", label: "Zurückgezogen" },
];

const sourceOptions = [
  { value: "JobPortal", label: "Jobportal" },
  { value: "Company", label: "Unternehmensseite" },
  { value: "LinkedIn", label: "LinkedIn" },
  { value: "Referral", label: "Empfehlung" },
  { value: "Other", label: "Sonstiges" },
];

export default function NewApplicationPage() {
  const [, navigate] = useLocation();
  const queryClient = useQueryClient();
  const createMutation = useCreateApplication();
  const [error, setError] = useState<string | null>(null);

  const [form, setForm] = useState<CreateApplicationRequest>({
    company: "",
    jobTitle: "",
    status: "Draft",
    source: "Other",
    location: "",
    jobUrl: "",
    jobDescription: "",
    notes: "",
    contactPerson: "",
    contactEmail: "",
  });

  const setField = <K extends keyof CreateApplicationRequest>(key: K, value: CreateApplicationRequest[K]) => {
    setForm((prev) => ({ ...prev, [key]: value }));
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError(null);
    if (!form.company || !form.jobTitle) {
      setError("Unternehmen und Stelle sind Pflichtfelder");
      return;
    }
    try {
      const created = await createMutation.mutateAsync({ data: form });
      await queryClient.invalidateQueries({ queryKey: getGetDashboardSummaryQueryKey() });
      navigate(`/applications/${created.id}`);
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : "Fehler beim Erstellen");
    }
  };

  return (
    <div className="space-y-6">
      <div className="flex items-center gap-3">
        <Link href="/">
          <Button variant="ghost" size="icon">
            <ArrowLeft className="h-4 w-4" />
          </Button>
        </Link>
        <div>
          <h1 className="text-2xl font-bold">Neue Bewerbung</h1>
          <p className="text-sm text-muted-foreground">Lege eine neue Bewerbung an</p>
        </div>
      </div>

      <form onSubmit={handleSubmit} className="space-y-6">
        {error && (
          <Alert variant="destructive">
            <AlertDescription>{error}</AlertDescription>
          </Alert>
        )}

        <div className="grid gap-6 lg:grid-cols-2">
          <Card>
            <CardHeader>
              <CardTitle className="text-base">Grunddaten</CardTitle>
            </CardHeader>
            <CardContent className="space-y-4">
              <div className="space-y-2">
                <Label htmlFor="company">Unternehmen *</Label>
                <Input
                  id="company"
                  placeholder="Acme GmbH"
                  value={form.company ?? ""}
                  onChange={(e) => setField("company", e.target.value)}
                  required
                />
              </div>
              <div className="space-y-2">
                <Label htmlFor="jobTitle">Stelle *</Label>
                <Input
                  id="jobTitle"
                  placeholder="Software Engineer"
                  value={form.jobTitle ?? ""}
                  onChange={(e) => setField("jobTitle", e.target.value)}
                  required
                />
              </div>
              <div className="grid grid-cols-2 gap-3">
                <div className="space-y-2">
                  <Label>Status</Label>
                  <Select
                    value={form.status ?? "Draft"}
                    onValueChange={(v) => setField("status", v)}
                  >
                    <SelectTrigger>
                      <SelectValue />
                    </SelectTrigger>
                    <SelectContent>
                      {statusOptions.map((o) => (
                        <SelectItem key={o.value} value={o.value}>
                          {o.label}
                        </SelectItem>
                      ))}
                    </SelectContent>
                  </Select>
                </div>
                <div className="space-y-2">
                  <Label>Quelle</Label>
                  <Select
                    value={form.source ?? "Other"}
                    onValueChange={(v) => setField("source", v)}
                  >
                    <SelectTrigger>
                      <SelectValue />
                    </SelectTrigger>
                    <SelectContent>
                      {sourceOptions.map((o) => (
                        <SelectItem key={o.value} value={o.value}>
                          {o.label}
                        </SelectItem>
                      ))}
                    </SelectContent>
                  </Select>
                </div>
              </div>
              <div className="space-y-2">
                <Label>Standort</Label>
                <Input
                  placeholder="z.B. Berlin, Remote"
                  value={form.location ?? ""}
                  onChange={(e) => setField("location", e.target.value)}
                />
              </div>
              <div className="space-y-2">
                <Label>Stellenanzeige URL</Label>
                <Input
                  type="url"
                  placeholder="https://..."
                  value={form.jobUrl ?? ""}
                  onChange={(e) => setField("jobUrl", e.target.value)}
                />
              </div>
            </CardContent>
          </Card>

          <Card>
            <CardHeader>
              <CardTitle className="text-base">Kontakt & Notizen</CardTitle>
            </CardHeader>
            <CardContent className="space-y-4">
              <div className="space-y-2">
                <Label>Ansprechpartner</Label>
                <Input
                  placeholder="Frau Müller, HR Manager"
                  value={form.contactPerson ?? ""}
                  onChange={(e) => setField("contactPerson", e.target.value)}
                />
              </div>
              <div className="space-y-2">
                <Label>Kontakt E-Mail</Label>
                <Input
                  type="email"
                  placeholder="kontakt@unternehmen.de"
                  value={form.contactEmail ?? ""}
                  onChange={(e) => setField("contactEmail", e.target.value)}
                />
              </div>
              <div className="space-y-2">
                <Label>Notizen</Label>
                <Textarea
                  placeholder="Persönliche Notizen..."
                  rows={4}
                  value={form.notes ?? ""}
                  onChange={(e) => setField("notes", e.target.value)}
                />
              </div>
            </CardContent>
          </Card>

          <Card className="lg:col-span-2">
            <CardHeader>
              <CardTitle className="text-base">Stellenbeschreibung</CardTitle>
            </CardHeader>
            <CardContent>
              <Textarea
                placeholder="Stellenbeschreibung einfügen..."
                rows={6}
                value={form.jobDescription ?? ""}
                onChange={(e) => setField("jobDescription", e.target.value)}
              />
            </CardContent>
          </Card>
        </div>

        <div className="flex justify-end gap-3">
          <Link href="/">
            <Button type="button" variant="outline">Abbrechen</Button>
          </Link>
          <Button type="submit" className="gap-2" disabled={createMutation.isPending}>
            {createMutation.isPending ? (
              <Loader2 className="h-4 w-4 animate-spin" />
            ) : (
              <Save className="h-4 w-4" />
            )}
            Bewerbung anlegen
          </Button>
        </div>
      </form>
    </div>
  );
}

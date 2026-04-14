import { useQuery, useQueryClient } from "@tanstack/react-query";
import { getApplication, getGetApplicationQueryOptions, getGetDashboardSummaryQueryKey, useUpdateApplication, useDeleteApplication } from "@workspace/api-client-react";
import type { UpdateApplicationRequest } from "@workspace/api-client-react";
import { useLocation, useParams } from "wouter";
import { useState } from "react";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Textarea } from "@/components/ui/textarea";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from "@/components/ui/select";
import { Alert, AlertDescription } from "@/components/ui/alert";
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
import { ArrowLeft, Loader2, Trash2, Save, ExternalLink } from "lucide-react";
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

export default function ApplicationDetailPage() {
  const params = useParams<{ id: string }>();
  const [, navigate] = useLocation();
  const queryClient = useQueryClient();
  const [showDelete, setShowDelete] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [success, setSuccess] = useState(false);

  const { data: app, isLoading } = useQuery(
    getGetApplicationQueryOptions(params.id!)
  );

  const updateMutation = useUpdateApplication();
  const deleteMutation = useDeleteApplication();

  const [form, setForm] = useState<UpdateApplicationRequest | null>(null);

  if (isLoading) {
    return (
      <div className="flex h-64 items-center justify-center">
        <Loader2 className="h-8 w-8 animate-spin text-primary" />
      </div>
    );
  }

  if (!app) {
    return (
      <div className="flex flex-col items-center gap-4 py-16">
        <p className="text-lg font-medium">Bewerbung nicht gefunden</p>
        <Link href="/">
          <Button variant="outline">Zurück zur Liste</Button>
        </Link>
      </div>
    );
  }

  const currentForm = form ?? {
    company: app.company ?? "",
    jobTitle: app.jobTitle ?? "",
    status: app.status ?? "Draft",
    source: app.source ?? "Other",
    location: app.location ?? "",
    jobUrl: app.jobUrl ?? "",
    jobDescription: app.jobDescription ?? "",
    notes: app.notes ?? "",
    contactPerson: app.contactPerson ?? "",
    contactEmail: app.contactEmail ?? "",
  };

  const setField = <K extends keyof UpdateApplicationRequest>(key: K, value: UpdateApplicationRequest[K]) => {
    setForm({ ...currentForm, [key]: value });
    setSuccess(false);
  };

  const handleSave = async () => {
    setError(null);
    try {
      await updateMutation.mutateAsync({ id: params.id!, data: currentForm });
      setSuccess(true);
      await queryClient.invalidateQueries({ queryKey: ["listApplications"] });
      await queryClient.invalidateQueries({ queryKey: getGetDashboardSummaryQueryKey() });
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : "Fehler beim Speichern");
    }
  };

  const handleDelete = async () => {
    await deleteMutation.mutateAsync({ id: params.id! });
    await queryClient.invalidateQueries({ queryKey: getGetDashboardSummaryQueryKey() });
    navigate("/");
  };

  return (
    <div className="space-y-6">
      <div className="flex items-center justify-between gap-4">
        <div className="flex items-center gap-3">
          <Link href="/">
            <Button variant="ghost" size="icon">
              <ArrowLeft className="h-4 w-4" />
            </Button>
          </Link>
          <div>
            <h1 className="text-2xl font-bold leading-tight">{app.company}</h1>
            <p className="text-sm text-muted-foreground">{app.jobTitle}</p>
          </div>
        </div>
        <div className="flex gap-2">
          <Button
            variant="outline"
            size="sm"
            className="gap-2 text-destructive hover:text-destructive hover:bg-destructive/10"
            onClick={() => setShowDelete(true)}
          >
            <Trash2 className="h-4 w-4" />
            Löschen
          </Button>
          <Button size="sm" className="gap-2" onClick={handleSave} disabled={updateMutation.isPending}>
            {updateMutation.isPending ? (
              <Loader2 className="h-4 w-4 animate-spin" />
            ) : (
              <Save className="h-4 w-4" />
            )}
            Speichern
          </Button>
        </div>
      </div>

      {error && (
        <Alert variant="destructive">
          <AlertDescription>{error}</AlertDescription>
        </Alert>
      )}
      {success && (
        <Alert className="border-green-200 bg-green-50 text-green-800">
          <AlertDescription>Bewerbung erfolgreich gespeichert!</AlertDescription>
        </Alert>
      )}

      <div className="grid gap-6 lg:grid-cols-2">
        <Card>
          <CardHeader>
            <CardTitle className="text-base">Grunddaten</CardTitle>
          </CardHeader>
          <CardContent className="space-y-4">
            <div className="space-y-2">
              <Label>Unternehmen *</Label>
              <Input
                value={currentForm.company ?? ""}
                onChange={(e) => setField("company", e.target.value)}
              />
            </div>
            <div className="space-y-2">
              <Label>Stelle *</Label>
              <Input
                value={currentForm.jobTitle ?? ""}
                onChange={(e) => setField("jobTitle", e.target.value)}
              />
            </div>
            <div className="grid grid-cols-2 gap-3">
              <div className="space-y-2">
                <Label>Status</Label>
                <Select
                  value={currentForm.status ?? "Draft"}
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
                  value={currentForm.source ?? "Other"}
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
                value={currentForm.location ?? ""}
                onChange={(e) => setField("location", e.target.value)}
              />
            </div>
            <div className="space-y-2">
              <Label>Stellenanzeige URL</Label>
              <div className="flex gap-2">
                <Input
                  type="url"
                  placeholder="https://..."
                  value={currentForm.jobUrl ?? ""}
                  onChange={(e) => setField("jobUrl", e.target.value)}
                />
                {currentForm.jobUrl && (
                  <a href={currentForm.jobUrl ?? ""} target="_blank" rel="noopener noreferrer">
                    <Button variant="outline" size="icon">
                      <ExternalLink className="h-4 w-4" />
                    </Button>
                  </a>
                )}
              </div>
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
                value={currentForm.contactPerson ?? ""}
                onChange={(e) => setField("contactPerson", e.target.value)}
              />
            </div>
            <div className="space-y-2">
              <Label>Kontakt E-Mail</Label>
              <Input
                type="email"
                placeholder="kontakt@unternehmen.de"
                value={currentForm.contactEmail ?? ""}
                onChange={(e) => setField("contactEmail", e.target.value)}
              />
            </div>
            <div className="space-y-2">
              <Label>Notizen</Label>
              <Textarea
                placeholder="Persönliche Notizen zur Bewerbung..."
                rows={5}
                value={currentForm.notes ?? ""}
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
              rows={8}
              value={currentForm.jobDescription ?? ""}
              onChange={(e) => setField("jobDescription", e.target.value)}
            />
          </CardContent>
        </Card>
      </div>

      <AlertDialog open={showDelete} onOpenChange={setShowDelete}>
        <AlertDialogContent className="fixed left-[50%] top-[50%] z-50 grid w-full max-w-lg translate-x-[-50%] translate-y-[-50%] gap-4 border p-6 shadow-lg duration-200 data-[state=open]:animate-in data-[state=closed]:animate-out data-[state=closed]:fade-out-0 data-[state=open]:fade-in-0 data-[state=closed]:zoom-out-95 data-[state=open]:zoom-in-95 data-[state=closed]:slide-out-to-left-1/2 data-[state=closed]:slide-out-to-top-[48%] data-[state=open]:slide-in-from-left-1/2 data-[state=open]:slide-in-from-top-[48%] sm:rounded-lg bg-[#f2ebeb]">
          <AlertDialogHeader>
            <AlertDialogTitle>Bewerbung löschen?</AlertDialogTitle>
            <AlertDialogDescription>
              Diese Aktion kann nicht rückgängig gemacht werden.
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

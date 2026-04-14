import { useState } from "react";
import { useQuery } from "@tanstack/react-query";
import {
  getGetApplicationQueryOptions,
  useUpdateApplication,
  useDeleteApplication,
} from "@workspace/api-client-react";
import { useLocation, Link, useParams } from "wouter";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Textarea } from "@/components/ui/textarea";
import { Label } from "@/components/ui/label";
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
import { Loader2, ArrowLeft, Trash2, Save } from "lucide-react";

export default function ApplicationDetailPage() {
  const params = useParams<{ id: string }>();
  const [, navigate] = useLocation();
  const [showDelete, setShowDelete] = useState(false);
  const { data: app, isLoading } = useQuery(getGetApplicationQueryOptions(params.id!));
  const updateMutation = useUpdateApplication();
  const deleteMutation = useDeleteApplication();

  const handleDelete = async () => {
    await deleteMutation.mutateAsync({ id: params.id! });
    navigate("/");
  };

  if (isLoading) {
    return (
      <div className="flex h-64 items-center justify-center">
        <Loader2 className="h-8 w-8 animate-spin text-primary" />
      </div>
    );
  }

  return (
    <div className="space-y-6">
      <div className="flex items-center justify-between gap-3">
        <div className="flex items-center gap-3">
          <Link href="/">
            <Button variant="ghost" size="icon">
              <ArrowLeft className="h-4 w-4" />
            </Button>
          </Link>
          <div>
            <h1 className="text-2xl font-bold">Bewerbung</h1>
            <p className="text-sm text-muted-foreground">{app?.company}</p>
          </div>
        </div>
        <Button variant="destructive" onClick={() => setShowDelete(true)}>
          <Trash2 className="mr-2 h-4 w-4" />
          Löschen
        </Button>
      </div>

      <Card>
        <CardHeader>
          <CardTitle>Details</CardTitle>
        </CardHeader>
        <CardContent className="grid gap-4 md:grid-cols-2">
          <div className="space-y-2">
            <Label>Unternehmen</Label>
            <Input defaultValue={app?.company ?? ""} />
          </div>
          <div className="space-y-2">
            <Label>Position</Label>
            <Input defaultValue={app?.jobTitle ?? ""} />
          </div>
          <div className="space-y-2 md:col-span-2">
            <Label>Notizen</Label>
            <Textarea defaultValue={app?.notes ?? ""} rows={4} />
          </div>
          <div className="md:col-span-2 flex justify-end">
            <Button>
              <Save className="mr-2 h-4 w-4" />
              Speichern
            </Button>
          </div>
        </CardContent>
      </Card>

      <AlertDialog open={showDelete} onOpenChange={setShowDelete}>
        <AlertDialogContent className="bg-[#ffffff]">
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

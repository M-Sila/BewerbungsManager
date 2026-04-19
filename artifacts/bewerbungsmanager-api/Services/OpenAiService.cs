using BewerbungsManager.Data;
using BewerbungsManager.Models;
using OpenAI;
using OpenAI.Chat;

namespace BewerbungsManager.Services;

public class OpenAiService
{
    private readonly ChatClient? _chatClient;
    private readonly string _model;
    private readonly AppDbContext _db;
    private readonly bool _isConfigured;

    private const string NotConfiguredMessage = "OpenAI ist nicht konfiguriert. Bitte setze AI_INTEGRATIONS_OPENAI_API_KEY und AI_INTEGRATIONS_OPENAI_BASE_URL.";

    public OpenAiService(AppDbContext db)
    {
        _db = db;
        var apiKey = Environment.GetEnvironmentVariable("AI_INTEGRATIONS_OPENAI_API_KEY")
                     ?? Environment.GetEnvironmentVariable("OPENAI_API_KEY");
        var baseUrl = Environment.GetEnvironmentVariable("AI_INTEGRATIONS_OPENAI_BASE_URL");
        _model = Environment.GetEnvironmentVariable("OPENAI_MODEL") ?? "gpt-5-mini";

        if (!string.IsNullOrWhiteSpace(apiKey))
        {
            var options = new OpenAIClientOptions();
            if (!string.IsNullOrWhiteSpace(baseUrl))
                options.Endpoint = new Uri(baseUrl);

            var openAiClient = new OpenAIClient(apiKey, options);
            _chatClient = openAiClient.GetChatClient(_model);
            _isConfigured = true;
        }
    }

    public async Task<AiTextResult> AnalyzeCoverLetterAsync(Guid userId, string content)
    {
        if (!_isConfigured || _chatClient == null)
            return AiTextResult.NotConfigured(NotConfiguredMessage);

        var prompt = BuildAnalyzePrompt(content);
        return await CallChatAsync(userId, "cover-letter-analyze", prompt);
    }

    public async Task<AiTextResult> ImproveCoverLetterAsync(Guid userId, string content)
    {
        if (!_isConfigured || _chatClient == null)
            return AiTextResult.NotConfigured(NotConfiguredMessage);

        var prompt = BuildImprovePrompt(content);
        return await CallChatAsync(userId, "cover-letter-improve", prompt);
    }

    public async Task<AiTextResult> GenerateCoverLetterAsync(Guid userId, string? cvText = null, string? jobInfo = null)
    {
        if (!_isConfigured || _chatClient == null)
            return AiTextResult.NotConfigured(NotConfiguredMessage);

        var prompt = BuildGeneratePrompt(cvText, jobInfo);
        return await CallChatAsync(userId, "cover-letter-generate", prompt);
    }

    private async Task<AiTextResult> CallChatAsync(Guid userId, string feature, string userPrompt)
    {
        try
        {
            var messages = new List<ChatMessage>
            {
                new SystemChatMessage(GetSystemPrompt()),
                new UserChatMessage(userPrompt)
            };

            var response = await _chatClient.CompleteChatAsync(messages);
            var resultText = response.Value.Content[0].Text;
            var tokensUsed = response.Value.Usage?.TotalTokenCount ?? 0;

            _db.AiUsageLogs.Add(new AiUsageLog
            {
                UserId = userId,
                Feature = feature,
                TokensUsed = tokensUsed,
                Model = _model,
                Success = true
            });
            await _db.SaveChangesAsync();

            return new AiTextResult(true, resultText, null, tokensUsed, _model);
        }
        catch (Exception ex)
        {
            _db.AiUsageLogs.Add(new AiUsageLog
            {
                UserId = userId,
                Feature = feature,
                TokensUsed = 0,
                Model = _model,
                Success = false
            });
            await _db.SaveChangesAsync();

            return new AiTextResult(false, null, $"KI-Fehler: {ex.Message}", 0, _model);
        }
    }

    private static string GetSystemPrompt() =>
        "Du bist ein professioneller Karriereberater und Bewerbungsexperte. " +
        "Du hilfst dabei, Anschreiben zu verbessern und zu optimieren. " +
        "Antworte immer auf Deutsch, außer das Anschreiben ist auf Englisch. " +
        "Erfinde keine Fakten. Basiere deine Antworten nur auf den gegebenen Informationen. " +
        "Kennzeichne immer, wenn es sich um einen KI-generierten Vorschlag handelt.";

    private static string BuildAnalyzePrompt(string content) =>
        $"""
        Analysiere das folgende Anschreiben und gib konstruktives Feedback:
        
        1. Stärken des Anschreibens
        2. Schwächen und Verbesserungspotenzial
        3. Struktur und Aufbau
        4. Ton und Formulierungen
        5. Konkrete Verbesserungsvorschläge
        
        Anschreiben:
        ---
        {content}
        ---
        
        Hinweis: Dies ist eine KI-Analyse. Bitte bewerte das Feedback kritisch.
        """;

    private static string BuildImprovePrompt(string content) =>
        $"""
        Verbessere das folgende Anschreiben. Behalte den Kern und die persönlichen Informationen bei, 
        aber optimiere Formulierungen, Struktur und Überzeugungskraft.
        
        Wichtig: Erfinde keine Fakten oder Erfahrungen, die nicht im Original stehen.
        Gib nur den verbesserten Text zurück, ohne Erklärungen davor oder danach.
        
        Originales Anschreiben:
        ---
        {content}
        ---
        
        [KI-Vorschlag - bitte überprüfen und an deine persönliche Situation anpassen]
        """;

    private static string BuildGeneratePrompt(string? cvText, string? jobInfo) =>
        $"""
        Erstelle ein allgemeines professionelles Anschreiben auf Deutsch.
        
        {(string.IsNullOrWhiteSpace(cvText) ? "" : $"Lebenslauf-Informationen:\n---\n{cvText[..Math.Min(cvText.Length, 2000)]}\n---\n")}
        {(string.IsNullOrWhiteSpace(jobInfo) ? "" : $"Stelle/Kontext:\n{jobInfo}\n")}
        
        Das Anschreiben soll:
        - Professionell und überzeugend sein
        - Eine klare Struktur haben (Einleitung, Hauptteil, Schluss)
        - Motiviert und enthusiastisch klingen
        - Platzhalter für fehlende spezifische Informationen verwenden (z.B. [Unternehmen], [Position])
        
        Gib nur den Anschreiben-Text zurück.
        
        [KI-generierter Entwurf - bitte alle Platzhalter ersetzen und an deine persönliche Situation anpassen]
        """;
}

public record AiTextResult(bool Success, string? Text, string? Error, int TokensUsed, string Model)
{
    public static AiTextResult NotConfigured(string message) =>
        new(false, null, message, 0, "none");
}

using BewerbungsManager.Models;
using Microsoft.EntityFrameworkCore;

namespace BewerbungsManager.Data;

public static class DataSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        await CreateSchemaAsync(db);

        bool hasUsers;
        try { hasUsers = await db.Users.AnyAsync(); }
        catch { await CreateSchemaAsync(db, forceRecreate: true); hasUsers = false; }
        if (hasUsers) return;

        var admin = new User
        {
            FirstName = "Admin",
            LastName = "User",
            Email = "admin@bewerbungsmanager.de",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
            Role = "Admin",
            Language = "de",
            LastLoginAt = DateTime.UtcNow.AddDays(-1)
        };

        var user1 = new User
        {
            FirstName = "Max",
            LastName = "Mustermann",
            Email = "max@example.de",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("User123!"),
            Role = "User",
            Language = "de",
            LastLoginAt = DateTime.UtcNow.AddHours(-3)
        };

        var user2 = new User
        {
            FirstName = "Anna",
            LastName = "Schmidt",
            Email = "anna@example.de",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("User123!"),
            Role = "User",
            Language = "en",
            LastLoginAt = DateTime.UtcNow.AddDays(-2)
        };

        db.Users.AddRange(admin, user1, user2);
        await db.SaveChangesAsync();

        var statuses = new[] { "Sent", "Interview", "Rejected", "Offer", "Draft", "Sent", "Interview", "Accepted", "Sent", "Rejected", "Interview", "Sent", "Draft", "Sent" };
        var sources = new[] { "LinkedIn", "XING", "StepStone", "Company", "LinkedIn", "Recruiter", "StepStone", "LinkedIn", "XING", "Company", "LinkedIn", "StepStone", "LinkedIn", "Other" };
        var companies = new[]
        {
            "SAP SE", "Siemens AG", "BMW Group", "Bosch GmbH", "Deutsche Telekom",
            "Allianz SE", "BASF SE", "Volkswagen AG", "Deutsche Bank", "Infineon Technologies",
            "Bayer AG", "Adidas AG", "Continental AG", "ThyssenKrupp", "Daimler AG"
        };
        var jobTitles = new[]
        {
            "Senior .NET Developer", "Backend Engineer", "Software Architect", "Full Stack Developer", "DevOps Engineer",
            "Cloud Architect", "API Developer", "Team Lead Engineering", "Solution Architect", "Principal Engineer",
            "Senior Backend Engineer", "Platform Engineer", "Software Engineer", "Technical Lead", "IT Architect"
        };

        var apps = new List<Application>();
        var startDate = DateTime.UtcNow.AddMonths(-6);
        var rng = new Random(42);

        for (int i = 0; i < 14; i++)
        {
            apps.Add(new Application
            {
                UserId = user1.Id,
                Company = companies[i],
                JobTitle = jobTitles[i],
                Source = sources[i],
                Status = statuses[i],
                ApplicationDate = startDate.AddDays(i * 12 + rng.Next(0, 8)),
                Location = i % 3 == 0 ? "München" : i % 3 == 1 ? "Berlin" : "Hamburg",
                Notes = $"Interessante Position bei {companies[i]}. Gut vorbereiten!",
                ContactPerson = i % 2 == 0 ? "Frau Dr. Meyer" : null,
                Tags = new List<ApplicationTag>
                {
                    new() { Tag = i % 2 == 0 ? "Remote" : "Hybrid" },
                    new() { Tag = ".NET" },
                    new() { Tag = i % 3 == 0 ? "Startup" : "Konzern" }
                }
            });
        }

        for (int i = 0; i < 5; i++)
        {
            apps.Add(new Application
            {
                UserId = user2.Id,
                Company = companies[i + 4],
                JobTitle = jobTitles[i + 3],
                Source = sources[i + 3],
                Status = statuses[i + 2],
                ApplicationDate = startDate.AddDays(i * 15),
                Location = "Frankfurt",
                Notes = "Promising company",
                Tags = new List<ApplicationTag>
                {
                    new() { Tag = "On-site" },
                    new() { Tag = "Java" }
                }
            });
        }

        db.Applications.AddRange(apps);

        var cvUser1 = new Document
        {
            UserId = user1.Id,
            Title = "Lebenslauf 2024",
            DocumentType = "CV",
            FileType = "pdf",
            FileSizeBytes = 204800,
            IsDefault = true,
            Version = 1,
            ExtractedText = "Max Mustermann | Senior .NET Developer | München | max@example.de"
        };

        var clUser1 = new Document
        {
            UserId = user1.Id,
            Title = "Anschreiben Vorlage",
            DocumentType = "CoverLetter",
            FileType = "docx",
            FileSizeBytes = 51200,
            Version = 1
        };

        var cvUser2 = new Document
        {
            UserId = user2.Id,
            Title = "CV English 2024",
            DocumentType = "CV",
            FileType = "pdf",
            FileSizeBytes = 153600,
            IsDefault = true,
            Version = 1
        };

        db.Documents.AddRange(cvUser1, clUser1, cvUser2);

        var template1 = new CoverLetterTemplate
        {
            UserId = user1.Id,
            Title = "Standard Bewerbungsanschreiben",
            Language = "de",
            IsDefault = true,
            Content = "Sehr geehrte Damen und Herren,\n\nmit großem Interesse habe ich Ihre Stellenausschreibung gelesen...\n\nMit freundlichen Grüßen\nMax Mustermann"
        };

        var template2 = new CoverLetterTemplate
        {
            UserId = user1.Id,
            Title = "Tech-Unternehmen (englisch)",
            Language = "en",
            Content = "Dear Hiring Team,\n\nI am writing to express my interest in the open position...\n\nBest regards,\nMax Mustermann"
        };

        db.CoverLetterTemplates.AddRange(template1, template2);

        db.AuditLogs.AddRange(
            new AuditLog { UserId = admin.Id, Action = "SystemStartup", EntityType = "System", CreatedAt = DateTime.UtcNow.AddDays(-30) },
            new AuditLog { UserId = user1.Id, Action = "Register", EntityType = "User", EntityId = user1.Id, CreatedAt = user1.CreatedAt },
            new AuditLog { UserId = user2.Id, Action = "Register", EntityType = "User", EntityId = user2.Id, CreatedAt = user2.CreatedAt },
            new AuditLog { UserId = user1.Id, Action = "Login", EntityType = "User", EntityId = user1.Id, CreatedAt = DateTime.UtcNow.AddHours(-3) },
            new AuditLog { UserId = user1.Id, Action = "CreateApplication", EntityType = "Application", CreatedAt = DateTime.UtcNow.AddDays(-5) },
            new AuditLog { UserId = user2.Id, Action = "Login", EntityType = "User", EntityId = user2.Id, CreatedAt = DateTime.UtcNow.AddDays(-2) }
        );

        db.AiUsageLogs.AddRange(
            new AiUsageLog { UserId = user1.Id, Feature = "cv-analyze", TokensUsed = 500, Model = "gpt-4", Success = true, CreatedAt = DateTime.UtcNow.AddDays(-3) },
            new AiUsageLog { UserId = user1.Id, Feature = "job-match", TokensUsed = 300, Model = "gpt-4", Success = true, CreatedAt = DateTime.UtcNow.AddDays(-2) },
            new AiUsageLog { UserId = user2.Id, Feature = "cover-letter-generate", TokensUsed = 800, Model = "gpt-4", Success = true, CreatedAt = DateTime.UtcNow.AddDays(-1) }
        );

        await db.SaveChangesAsync();
    }

    private static async Task CreateSchemaAsync(AppDbContext db, bool forceRecreate = false)
    {
        if (forceRecreate)
        {
            var drop = """
                DROP TABLE IF EXISTS "AuditLogs" CASCADE;
                DROP TABLE IF EXISTS "AiUsageLogs" CASCADE;
                DROP TABLE IF EXISTS "IntegrationSyncLogs" CASCADE;
                DROP TABLE IF EXISTS "IntegrationAccounts" CASCADE;
                DROP TABLE IF EXISTS "GeneratedCoverLetters" CASCADE;
                DROP TABLE IF EXISTS "CoverLetterTemplates" CASCADE;
                DROP TABLE IF EXISTS "Documents" CASCADE;
                DROP TABLE IF EXISTS "ApplicationAttachments" CASCADE;
                DROP TABLE IF EXISTS "ApplicationTags" CASCADE;
                DROP TABLE IF EXISTS "Applications" CASCADE;
                DROP TABLE IF EXISTS "RefreshTokens" CASCADE;
                DROP TABLE IF EXISTS "Users" CASCADE;
                """;
            await db.Database.ExecuteSqlRawAsync(drop);
        }

        var sql = """
            CREATE TABLE IF NOT EXISTS "Users" (
                "Id" uuid NOT NULL DEFAULT gen_random_uuid(),
                "FirstName" character varying(100) NOT NULL,
                "LastName" character varying(100) NOT NULL,
                "Email" character varying(255) NOT NULL,
                "PasswordHash" text NOT NULL,
                "Role" character varying(20) NOT NULL DEFAULT 'User',
                "Language" character varying(10) NOT NULL DEFAULT 'de',
                "IsActive" boolean NOT NULL DEFAULT true,
                "IsDeleted" boolean NOT NULL DEFAULT false,
                "CreatedAt" timestamp with time zone NOT NULL DEFAULT now(),
                "UpdatedAt" timestamp with time zone NOT NULL DEFAULT now(),
                "LastLoginAt" timestamp with time zone,
                CONSTRAINT "PK_Users" PRIMARY KEY ("Id")
            );
            CREATE UNIQUE INDEX IF NOT EXISTS "IX_Users_Email" ON "Users" ("Email");

            CREATE TABLE IF NOT EXISTS "RefreshTokens" (
                "Id" uuid NOT NULL DEFAULT gen_random_uuid(),
                "UserId" uuid NOT NULL,
                "Token" text NOT NULL,
                "CreatedAt" timestamp with time zone NOT NULL DEFAULT now(),
                "ExpiresAt" timestamp with time zone NOT NULL,
                "RevokedAt" timestamp with time zone,
                "ReplacedByToken" character varying(50),
                CONSTRAINT "PK_RefreshTokens" PRIMARY KEY ("Id"),
                CONSTRAINT "FK_RefreshTokens_Users_UserId" FOREIGN KEY ("UserId") REFERENCES "Users" ("Id") ON DELETE CASCADE
            );
            CREATE INDEX IF NOT EXISTS "IX_RefreshTokens_UserId" ON "RefreshTokens" ("UserId");

            CREATE TABLE IF NOT EXISTS "Applications" (
                "Id" uuid NOT NULL DEFAULT gen_random_uuid(),
                "UserId" uuid NOT NULL,
                "Company" character varying(200) NOT NULL,
                "JobTitle" character varying(200) NOT NULL,
                "Source" character varying(50) NOT NULL DEFAULT 'Other',
                "Status" character varying(50) NOT NULL DEFAULT 'Draft',
                "ApplicationDate" timestamp with time zone NOT NULL DEFAULT now(),
                "Location" character varying(500),
                "JobUrl" character varying(2000),
                "JobDescription" text,
                "Notes" text,
                "ContactPerson" character varying(200),
                "ContactEmail" character varying(200),
                "IsActive" boolean NOT NULL DEFAULT true,
                "IsDeleted" boolean NOT NULL DEFAULT false,
                "CreatedAt" timestamp with time zone NOT NULL DEFAULT now(),
                "UpdatedAt" timestamp with time zone NOT NULL DEFAULT now(),
                CONSTRAINT "PK_Applications" PRIMARY KEY ("Id"),
                CONSTRAINT "FK_Applications_Users_UserId" FOREIGN KEY ("UserId") REFERENCES "Users" ("Id") ON DELETE CASCADE
            );
            CREATE INDEX IF NOT EXISTS "IX_Applications_UserId" ON "Applications" ("UserId");

            CREATE TABLE IF NOT EXISTS "ApplicationTags" (
                "Id" uuid NOT NULL DEFAULT gen_random_uuid(),
                "ApplicationId" uuid NOT NULL,
                "Tag" character varying(100) NOT NULL,
                CONSTRAINT "PK_ApplicationTags" PRIMARY KEY ("Id"),
                CONSTRAINT "FK_ApplicationTags_Applications_ApplicationId" FOREIGN KEY ("ApplicationId") REFERENCES "Applications" ("Id") ON DELETE CASCADE
            );
            CREATE INDEX IF NOT EXISTS "IX_ApplicationTags_ApplicationId" ON "ApplicationTags" ("ApplicationId");

            CREATE TABLE IF NOT EXISTS "ApplicationAttachments" (
                "Id" uuid NOT NULL DEFAULT gen_random_uuid(),
                "ApplicationId" uuid NOT NULL,
                "FileName" character varying(500) NOT NULL,
                "FileType" character varying(50) NOT NULL,
                "FileSizeBytes" bigint NOT NULL DEFAULT 0,
                "StoragePath" text,
                "CreatedAt" timestamp with time zone NOT NULL DEFAULT now(),
                CONSTRAINT "PK_ApplicationAttachments" PRIMARY KEY ("Id"),
                CONSTRAINT "FK_ApplicationAttachments_Applications_ApplicationId" FOREIGN KEY ("ApplicationId") REFERENCES "Applications" ("Id") ON DELETE CASCADE
            );
            CREATE INDEX IF NOT EXISTS "IX_ApplicationAttachments_ApplicationId" ON "ApplicationAttachments" ("ApplicationId");

            CREATE TABLE IF NOT EXISTS "Documents" (
                "Id" uuid NOT NULL DEFAULT gen_random_uuid(),
                "UserId" uuid NOT NULL,
                "Title" character varying(300) NOT NULL,
                "DocumentType" character varying(50) NOT NULL,
                "FileType" character varying(50) NOT NULL DEFAULT 'pdf',
                "FileSizeBytes" bigint NOT NULL DEFAULT 0,
                "StoragePath" text,
                "ExtractedText" text,
                "IsDefault" boolean NOT NULL DEFAULT false,
                "IsDeleted" boolean NOT NULL DEFAULT false,
                "Version" integer NOT NULL DEFAULT 1,
                "CreatedAt" timestamp with time zone NOT NULL DEFAULT now(),
                "UpdatedAt" timestamp with time zone NOT NULL DEFAULT now(),
                CONSTRAINT "PK_Documents" PRIMARY KEY ("Id"),
                CONSTRAINT "FK_Documents_Users_UserId" FOREIGN KEY ("UserId") REFERENCES "Users" ("Id") ON DELETE CASCADE
            );
            CREATE INDEX IF NOT EXISTS "IX_Documents_UserId" ON "Documents" ("UserId");

            CREATE TABLE IF NOT EXISTS "CoverLetterTemplates" (
                "Id" uuid NOT NULL DEFAULT gen_random_uuid(),
                "UserId" uuid NOT NULL,
                "Title" character varying(300) NOT NULL,
                "Language" character varying(10) NOT NULL DEFAULT 'de',
                "IsDefault" boolean NOT NULL DEFAULT false,
                "Content" text NOT NULL,
                "CreatedAt" timestamp with time zone NOT NULL DEFAULT now(),
                "UpdatedAt" timestamp with time zone NOT NULL DEFAULT now(),
                CONSTRAINT "PK_CoverLetterTemplates" PRIMARY KEY ("Id"),
                CONSTRAINT "FK_CoverLetterTemplates_Users_UserId" FOREIGN KEY ("UserId") REFERENCES "Users" ("Id") ON DELETE CASCADE
            );
            CREATE INDEX IF NOT EXISTS "IX_CoverLetterTemplates_UserId" ON "CoverLetterTemplates" ("UserId");

            CREATE TABLE IF NOT EXISTS "GeneratedCoverLetters" (
                "Id" uuid NOT NULL DEFAULT gen_random_uuid(),
                "UserId" uuid NOT NULL,
                "ApplicationId" uuid,
                "TemplateId" uuid,
                "Title" character varying(200) NOT NULL DEFAULT '',
                "Content" text NOT NULL,
                "Status" character varying(50) NOT NULL DEFAULT 'Draft',
                "IsAiGenerated" boolean NOT NULL DEFAULT false,
                "IsDeleted" boolean NOT NULL DEFAULT false,
                "CreatedAt" timestamp with time zone NOT NULL DEFAULT now(),
                "UpdatedAt" timestamp with time zone NOT NULL DEFAULT now(),
                CONSTRAINT "PK_GeneratedCoverLetters" PRIMARY KEY ("Id"),
                CONSTRAINT "FK_GeneratedCoverLetters_Users_UserId" FOREIGN KEY ("UserId") REFERENCES "Users" ("Id") ON DELETE CASCADE,
                CONSTRAINT "FK_GeneratedCoverLetters_CoverLetterTemplates_TemplateId" FOREIGN KEY ("TemplateId") REFERENCES "CoverLetterTemplates" ("Id") ON DELETE SET NULL
            );

            CREATE TABLE IF NOT EXISTS "AiUsageLogs" (
                "Id" uuid NOT NULL DEFAULT gen_random_uuid(),
                "UserId" uuid NOT NULL,
                "Feature" character varying(50) NOT NULL,
                "TokensUsed" integer NOT NULL DEFAULT 0,
                "Model" character varying(50) NOT NULL DEFAULT '',
                "Success" boolean NOT NULL DEFAULT true,
                "ErrorMessage" character varying(500),
                "CreatedAt" timestamp with time zone NOT NULL DEFAULT now(),
                CONSTRAINT "PK_AiUsageLogs" PRIMARY KEY ("Id"),
                CONSTRAINT "FK_AiUsageLogs_Users_UserId" FOREIGN KEY ("UserId") REFERENCES "Users" ("Id") ON DELETE CASCADE
            );

            CREATE TABLE IF NOT EXISTS "IntegrationAccounts" (
                "Id" uuid NOT NULL DEFAULT gen_random_uuid(),
                "UserId" uuid NOT NULL,
                "Provider" character varying(50) NOT NULL,
                "Email" character varying(255),
                "IsConnected" boolean NOT NULL DEFAULT false,
                "ConsentGiven" boolean NOT NULL DEFAULT false,
                "LastSyncAt" timestamp with time zone,
                "CreatedAt" timestamp with time zone NOT NULL DEFAULT now(),
                "UpdatedAt" timestamp with time zone NOT NULL DEFAULT now(),
                CONSTRAINT "PK_IntegrationAccounts" PRIMARY KEY ("Id"),
                CONSTRAINT "FK_IntegrationAccounts_Users_UserId" FOREIGN KEY ("UserId") REFERENCES "Users" ("Id") ON DELETE CASCADE
            );

            CREATE TABLE IF NOT EXISTS "IntegrationSyncLogs" (
                "Id" uuid NOT NULL DEFAULT gen_random_uuid(),
                "IntegrationAccountId" uuid NOT NULL,
                "Status" character varying(50) NOT NULL DEFAULT 'Pending',
                "EmailsScanned" integer NOT NULL DEFAULT 0,
                "SuggestionsFound" integer NOT NULL DEFAULT 0,
                "ErrorMessage" character varying(500),
                "CreatedAt" timestamp with time zone NOT NULL DEFAULT now(),
                CONSTRAINT "PK_IntegrationSyncLogs" PRIMARY KEY ("Id"),
                CONSTRAINT "FK_IntegrationSyncLogs_IntegrationAccounts_IntegrationAccountId" FOREIGN KEY ("IntegrationAccountId") REFERENCES "IntegrationAccounts" ("Id") ON DELETE CASCADE
            );

            CREATE TABLE IF NOT EXISTS "AuditLogs" (
                "Id" uuid NOT NULL DEFAULT gen_random_uuid(),
                "UserId" uuid,
                "Action" character varying(100) NOT NULL,
                "EntityType" character varying(100),
                "EntityId" uuid,
                "OldValues" text,
                "NewValues" text,
                "IpAddress" character varying(50),
                "CreatedAt" timestamp with time zone NOT NULL DEFAULT now(),
                CONSTRAINT "PK_AuditLogs" PRIMARY KEY ("Id"),
                CONSTRAINT "FK_AuditLogs_Users_UserId" FOREIGN KEY ("UserId") REFERENCES "Users" ("Id") ON DELETE SET NULL
            );
            """;

        await db.Database.ExecuteSqlRawAsync(sql);
    }
}

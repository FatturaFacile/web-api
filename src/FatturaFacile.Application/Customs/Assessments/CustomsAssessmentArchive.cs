// <copyright file="CustomsAssessmentArchive.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Customs.Dossiers;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Customs.Assessments;

/// <summary>
/// The tamper-evident archive of the assessment decisions: files in the file store, their hashes in an append-only
/// table. What is in the archive is never rewritten.
/// </summary>
/// <param name="decisions">The decisions.</param>
/// <param name="declarations">The declarations.</param>
/// <param name="files">The file store.</param>
/// <param name="signatures">The signature verifier.</param>
/// <param name="tenant">The active company.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="publisher">The publisher.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one archive, injected.")]
public sealed class CustomsAssessmentArchive(
    IRepository<CustomsAssessmentDecision> decisions,
    IRepository<CustomsDeclaration> declarations,
    ICustomsFileStore files,
    ICustomsSignatureVerifier signatures,
    ITenantProvider tenant,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork,
    IPublisher publisher)
{
    private const int MaxSchemaErrors = 20;

    /// <summary>Stores a decision; the same document arriving twice stays one row.</summary>
    /// <param name="assessment">The decision.</param>
    /// <param name="gateway">The channel it came from.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The archived decision and whether it is new.</returns>
    public Task<CustomsArchiveResult> StoreAsync(CustomsRetrievedAssessment assessment, string gateway, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(assessment);
        ArgumentNullException.ThrowIfNull(gateway);
        return StoreCoreAsync(assessment, gateway, cancellationToken);
    }

    /// <summary>Compares the files with the hashes taken when they were archived.</summary>
    /// <param name="decision">The decision.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome.</returns>
    public Task<CustomsIntegrityDto> VerifyAsync(CustomsAssessmentDecision decision, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(decision);
        return VerifyCoreAsync(decision, cancellationToken);
    }

    /// <summary>Reads an archived file.</summary>
    /// <param name="path">The path, <see langword="null"/> when the decision has no such file.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The content.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">There is no such file.</exception>
    public async Task<byte[]> ReadAsync(string? path, CancellationToken cancellationToken) =>
        (path is null ? null : await files.ReadAsync(path, cancellationToken).ConfigureAwait(false))
        ?? throw CustomsErrors.AssessmentFileNotFound();

    private static string Hash(ReadOnlyMemory<byte> content) => Convert.ToHexStringLower(SHA256.HashData(content.Span));

    private async Task<CustomsArchiveResult> StoreCoreAsync(CustomsRetrievedAssessment assessment, string gateway, CancellationToken cancellationToken)
    {
        var parsed = CustomsAssessmentParser.Parse(assessment.Xml);
        var (mrn, version, type) = (parsed.Mrn, parsed.Version, parsed.DocumentType);
        var existing = await decisions.ListAsync(d => d.Mrn == mrn && d.Version == version && d.DocumentType == type, cancellationToken).ConfigureAwait(false);
        if (existing.Count > 0)
        {
            return new CustomsArchiveResult(existing[0], IsNew: false);
        }

        var check = signatures.Verify(assessment.SignedEnvelope);
        var safe = string.Concat(mrn.Select(c => char.IsAsciiLetterOrDigit(c) ? c : '_'));
        var root = string.Create(System.Globalization.CultureInfo.InvariantCulture, $"customs/{tenant.TenantId}/assessments/{parsed.DocumentDate.Year}/{safe}_v{version}_{type}");
        var decision = new CustomsAssessmentDecision
        {
            DeclarationId = await DeclarationIdAsync(parsed, cancellationToken).ConfigureAwait(false),
            Mrn = mrn,
            Version = version,
            DocumentType = type,
            Direction = CustomsAssessmentDocumentTypes.DirectionOf(type),
            DocumentDate = parsed.DocumentDate,
            TraderDeclarationNumber = parsed.TraderDeclarationNumber,
            DutyAmount = parsed.DutyAmount,
            VatAmount = parsed.VatAmount,
            VatBaseAmount = parsed.VatByRate.Sum(g => g.Base),
            VatRate = parsed.VatByRate.Count == 1 ? parsed.VatByRate[0].Rate : null,
            AmountNotCharged = parsed.AmountNotCharged,
            XmlPath = root + ".xml",
            XmlSha256 = Hash(assessment.Xml),
            SignatureStatus = check.Status,
            SignatureReport = JsonSerializer.Serialize(new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["checked_at"] = clock.UtcNow,
                ["reason"] = check.Reason,
                ["revocation_checked"] = false,
                ["schema_errors"] = parsed.SchemaErrors.Take(MaxSchemaErrors),
            }),
            Gateway = gateway,
            RetrievedAt = clock.UtcNow,
        };
        await WriteAsync(decision.XmlPath, assessment.Xml, cancellationToken).ConfigureAwait(false);
        if (assessment.SignedEnvelope is { } envelope)
        {
            decision.EnvelopePath = root + ".envelope.xml";
            decision.EnvelopeSha256 = Hash(envelope);
            await WriteAsync(decision.EnvelopePath, envelope, cancellationToken).ConfigureAwait(false);
        }

        if (assessment.Pdf is { } pdf)
        {
            decision.PdfPath = root + ".pdf";
            decision.PdfSha256 = Hash(pdf);
            await WriteAsync(decision.PdfPath, pdf, cancellationToken).ConfigureAwait(false);
        }

        await decisions.AddAsync(decision, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        if (decision.DeclarationId is { } declarationId && decision.Mrn.Length > 0)
        {
            await publisher.Publish(new CustomsImportDeclarationAcceptedNotification(declarationId, "assessment_decision"), cancellationToken).ConfigureAwait(false);
        }

        return new CustomsArchiveResult(decision, IsNew: true);
    }

    private async Task<Guid?> DeclarationIdAsync(CustomsParsedAssessment parsed, CancellationToken cancellationToken)
    {
        var (mrn, number) = (parsed.Mrn, parsed.TraderDeclarationNumber);
        var found = await declarations
            .ListAsync(d => d.Mrn == mrn || (number != null && d.TraderDeclarationNumber == number), cancellationToken)
            .ConfigureAwait(false);
        var match = found.FirstOrDefault(d => string.Equals(d.Mrn, mrn, StringComparison.Ordinal)) ?? (found.Count > 0 ? found[0] : null);
        return match?.Id;
    }

    private async Task WriteAsync(string path, ReadOnlyMemory<byte> content, CancellationToken cancellationToken)
    {
        var current = await files.ReadAsync(path, cancellationToken).ConfigureAwait(false);
        if (current is not null && !content.Span.SequenceEqual(current))
        {
            throw CustomsErrors.ArchiveConflict();
        }

        await files.SaveAsync(path, content, cancellationToken).ConfigureAwait(false);
    }

    private async Task<CustomsIntegrityDto> VerifyCoreAsync(CustomsAssessmentDecision decision, CancellationToken cancellationToken)
    {
        var outcome = new Dictionary<string, bool>(StringComparer.Ordinal)
        {
            ["xml"] = await MatchesAsync(decision.XmlPath, decision.XmlSha256, cancellationToken).ConfigureAwait(false),
        };
        if (decision.PdfPath is { } pdf)
        {
            outcome["pdf"] = await MatchesAsync(pdf, decision.PdfSha256, cancellationToken).ConfigureAwait(false);
        }

        if (decision.EnvelopePath is { } envelope)
        {
            outcome["envelope"] = await MatchesAsync(envelope, decision.EnvelopeSha256, cancellationToken).ConfigureAwait(false);
        }

        return new CustomsIntegrityDto(outcome.Values.All(v => v), outcome);
    }

    private async Task<bool> MatchesAsync(string path, string? hash, CancellationToken cancellationToken)
    {
        var content = await files.ReadAsync(path, cancellationToken).ConfigureAwait(false);
        return content is not null && string.Equals(Hash(content), hash, StringComparison.Ordinal);
    }
}

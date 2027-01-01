// <copyright file="SupplierOwnDossierHandlers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Domain.SupplierPortals;
using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The dossier as the signed-in supplier sees it. Everything is scoped to the supplier of the session.</summary>
/// <param name="sessions">The sessions.</param>
/// <param name="store">The records.</param>
/// <param name="builder">The dossier.</param>
/// <param name="reader">The onboarding reader.</param>
/// <param name="files">The file store.</param>
/// <param name="context">The context.</param>
public sealed class SupplierOwnDossierHandlers(
    SupplierPortalSessions sessions,
    SupplierComplianceStore store,
    SupplierDossierBuilder builder,
    SupplierOnboardingReader reader,
    IPortalAttachmentStore files,
    SupplierPortalContext context)
    : IRequestHandler<GetOwnDossierQuery, PortalDossierDto>,
      IRequestHandler<ListOwnDossierHistoryQuery, IReadOnlyList<DocumentSubmissionDto>>,
      IRequestHandler<GetOwnDossierFileQuery, SupplierDocumentFile>,
      IRequestHandler<GetOwnComplianceQuery, IReadOnlyList<ComplianceMatrixRowDto>>
{
    private const string BlockedWarningKey = "SUPPLIER_QUALIFICATION.PORTAL.BLOCKED_WARNING";

    /// <inheritdoc/>
    public Task<PortalDossierDto> Handle(GetOwnDossierQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<IReadOnlyList<DocumentSubmissionDto>> Handle(ListOwnDossierHistoryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<SupplierDocumentFile> Handle(GetOwnDossierFileQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<IReadOnlyList<ComplianceMatrixRowDto>> Handle(GetOwnComplianceQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <summary>Removes what the supplier must not see: the notes of the buyer.</summary>
    /// <param name="document">The document.</param>
    /// <returns>The document without them.</returns>
    private static DocumentSubmissionDto? Hidden(DocumentSubmissionDto? document) =>
        document is null ? null : document with { ReviewerNotes = null, Notes = null, SupplierName = null };

    private static string State(SupplierDocumentSubmission? document, int? days, int alertDays) => document switch
    {
        null => "missing",
        { Status: SupplierPortalVocabulary.Rejected } => "rejected",
        _ when days < 0 => "expired",
        { Status: SupplierPortalVocabulary.Submitted } => "pending_verification",
        _ => days <= alertDays ? "expiring" : "valid",
    };

    private async Task<PortalDossierDto> HandleCoreAsync(GetOwnDossierQuery request, CancellationToken cancellationToken)
    {
        var supplier = (await sessions.ResolveAsync(request.Token, cancellationToken).ConfigureAwait(false)).Supplier;
        var dossier = await builder.BuildAsync(supplier, cancellationToken).ConfigureAwait(false);
        var summary = dossier.Summary;
        var warning = new PortalBlockedWarningDto(summary.IsBlocked, dossier.Overrides.Count > 0, summary.IsBlocked ? BlockedWarningKey : null, summary.BlockingIssues);
        return new PortalDossierDto(
            new PortalDossierSupplierDto(supplier.Id, supplier.CompanyName, dossier.Country),
            new PortalDossierSummaryDto(summary.CompletenessPercent, summary.RequiredCount, summary.ApprovedCount, summary.WarningCount),
            warning,
            [.. dossier.Rows.Select(r => r with { Override = null, Document = Hidden(r.Document), PendingRenewal = Hidden(r.PendingRenewal) })]);
    }

    private async Task<IReadOnlyList<DocumentSubmissionDto>> HandleCoreAsync(ListOwnDossierHistoryQuery request, CancellationToken cancellationToken)
    {
        var supplier = (await sessions.ResolveAsync(request.Token, cancellationToken).ConfigureAwait(false)).Supplier;
        var requirement = await store.Requirements.GetByIdAsync(request.RequirementId, cancellationToken).ConfigureAwait(false) ?? throw SupplierPortalErrors.Missing("requirement");
        var versions = await store.Documents.ListAsync(s => s.SupplierId == supplier.Id && s.RequirementId == requirement.Id, cancellationToken).ConfigureAwait(false);
        return [.. versions.OrderByDescending(d => d.CreatedAt).ThenByDescending(d => d.Id).Select(d => Hidden(reader.ToDto(d, requirement))!)];
    }

    private async Task<SupplierDocumentFile> HandleCoreAsync(GetOwnDossierFileQuery request, CancellationToken cancellationToken)
    {
        var supplier = (await sessions.ResolveAsync(request.Token, cancellationToken).ConfigureAwait(false)).Supplier;
        var document = await store.Documents.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (document is null || document.SupplierId != supplier.Id || document.FilePath is null)
        {
            throw SupplierPortalErrors.Missing("document_file");
        }

        var content = await files.ReadAsync(document.FilePath, cancellationToken).ConfigureAwait(false);
        return content is null
            ? throw SupplierPortalErrors.Missing("document_file")
            : new SupplierDocumentFile(content, document.MimeType ?? "application/octet-stream", document.OriginalName ?? "document");
    }

    private async Task<IReadOnlyList<ComplianceMatrixRowDto>> HandleCoreAsync(GetOwnComplianceQuery request, CancellationToken cancellationToken)
    {
        var supplier = (await sessions.ResolveAsync(request.Token, cancellationToken).ConfigureAwait(false)).Supplier;
        var country = await builder.CountryOfAsync(supplier, cancellationToken).ConfigureAwait(false);
        var applicable = await reader.RequirementsAsync(supplier, country, cancellationToken).ConfigureAwait(false);
        var documents = await store.Documents.ListAsync(s => s.SupplierId == supplier.Id && s.Status != SupplierPortalVocabulary.Superseded, cancellationToken).ConfigureAwait(false);
        var today = DateOnly.FromDateTime(context.Now);
        return
        [
            .. applicable.Select(r =>
            {
                var latest = documents.Where(d => d.RequirementId == r.Id).OrderByDescending(d => d.CreatedAt).ThenByDescending(d => d.Id).FirstOrDefault();
                int? days = latest?.ExpiresAt is { } end ? end.DayNumber - today.DayNumber : null;
                var refused = latest is not null && string.Equals(latest.Status, SupplierPortalVocabulary.Rejected, StringComparison.Ordinal);
                return new ComplianceMatrixRowDto(r.Id, r.Code, r.Name, r.IsMandatory, r.RequiresExpiry, State(latest, days, r.AlertDays), latest?.Id, latest?.Reference, latest?.IssuedAt, latest?.ExpiresAt, days, refused ? latest!.RejectionReason : null);
            }),
        ];
    }
}

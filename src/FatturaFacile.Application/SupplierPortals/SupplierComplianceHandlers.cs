// <copyright file="SupplierComplianceHandlers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.SupplierPortals;
using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The buyer's view of the compliance dossiers.</summary>
/// <param name="store">The records.</param>
/// <param name="builder">The dossier.</param>
/// <param name="reader">The onboarding reader.</param>
/// <param name="context">The context.</param>
public sealed class SupplierComplianceHandlers(
    SupplierComplianceStore store,
    SupplierDossierBuilder builder,
    SupplierOnboardingReader reader,
    SupplierPortalContext context)
    : IRequestHandler<ListComplianceSuppliersQuery, GridPagedResult<ComplianceSupplierSummaryDto>>,
      IRequestHandler<ListComplianceDocumentsQuery, GridPagedResult<DocumentSubmissionDto>>,
      IRequestHandler<GetComplianceCatalogueQuery, IReadOnlyList<ComplianceCatalogueEntryDto>>,
      IRequestHandler<GetSupplierDossierQuery, ComplianceDossierDto>,
      IRequestHandler<ListSupplierDossierHistoryQuery, IReadOnlyList<DocumentSubmissionDto>>
{
    private const int DefaultPageSize = 25;
    private const int MaxPageSize = 100;

    /// <inheritdoc/>
    public Task<GridPagedResult<ComplianceSupplierSummaryDto>> Handle(ListComplianceSuppliersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<GridPagedResult<DocumentSubmissionDto>> Handle(ListComplianceDocumentsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<ComplianceCatalogueEntryDto>> Handle(GetComplianceCatalogueQuery request, CancellationToken cancellationToken)
    {
        var existing = (await store.Requirements.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false))
            .GroupBy(r => r.Code, StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => g.First().Id, StringComparer.Ordinal);
        return
        [
            .. SupplierDocumentCatalogue.All.Select(t => new ComplianceCatalogueEntryDto(
                t.Code,
                t.Name,
                SupplierDocumentCatalogue.TextKey(t.Code, "NAME"),
                SupplierDocumentCatalogue.TextKey(t.Code, "DESCRIPTION"),
                t.Country,
                t.IsMandatory,
                t.RequiresExpiry,
                t.ValidityDays,
                t.AlertThresholds[0],
                t.AlertThresholds,
                t.Criticality,
                t.LegalReference,
                t.IssuingAuthority,
                existing.ContainsKey(t.Code),
                existing.TryGetValue(t.Code, out var id) ? id : null)),
        ];
    }

    /// <inheritdoc/>
    public Task<ComplianceDossierDto> Handle(GetSupplierDossierQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<IReadOnlyList<DocumentSubmissionDto>> Handle(ListSupplierDossierHistoryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<SupplierDocumentSubmission> Filter(IQueryable<SupplierDocumentSubmission> query, ListComplianceDocumentsQuery request, DateOnly today)
    {
        if (request.SupplierId is { } supplierId)
        {
            query = query.Where(s => s.SupplierId == supplierId);
        }

        if (request.RequirementId is { } requirementId)
        {
            query = query.Where(s => s.RequirementId == requirementId);
        }

        query = request.VerificationStatus switch
        {
            "PENDING_REVIEW" => query.Where(s => s.Status == SupplierPortalVocabulary.Submitted),
            "APPROVED" => query.Where(s => s.Status == SupplierPortalVocabulary.Accepted && (s.ExpiresAt == null || s.ExpiresAt >= today)),
            "REJECTED" => query.Where(s => s.Status == SupplierPortalVocabulary.Rejected),
            "EXPIRED" => query.Where(s => s.Status == SupplierPortalVocabulary.Accepted && s.ExpiresAt != null && s.ExpiresAt < today),
            "SUPERSEDED" => query.Where(s => s.Status == SupplierPortalVocabulary.Superseded),
            _ => query,
        };
        if (request.ExpiringWithinDays is { } days)
        {
            var limit = today.AddDays(days);
            query = query.Where(s => s.Status == SupplierPortalVocabulary.Accepted && s.ExpiresAt != null && s.ExpiresAt <= limit);
        }

        return query;
    }

    private async Task<GridPagedResult<ComplianceSupplierSummaryDto>> HandleCoreAsync(ListComplianceSuppliersQuery request, CancellationToken cancellationToken)
    {
        var opened = (await store.Onboardings.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).OrderBy(o => o.CreatedAt).ThenBy(o => o.Id).ToList();
        var ids = opened.ConvertAll(o => o.SupplierId);
        var known = (await store.Suppliers.ListAsync(s => ids.Contains(s.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(s => s.Id);
        var rows = new List<ComplianceSupplierSummaryDto>();
        foreach (var onboarding in opened)
        {
            if (!known.TryGetValue(onboarding.SupplierId, out var supplier))
            {
                continue;
            }

            var dossier = await builder.BuildAsync(supplier, cancellationToken).ConfigureAwait(false);
            if (request.Blocked is { } blocked && dossier.Summary.IsBlocked != blocked)
            {
                continue;
            }

            rows.Add(new ComplianceSupplierSummaryDto(supplier.Id, supplier.CompanyName, onboarding.Country, onboarding.Status, dossier.Summary.IsBlocked, dossier.Summary.BlockingIssues, dossier.Summary.CompletenessPercent, dossier.Summary.WarningCount, dossier.Overrides.Count > 0));
        }

        var size = Math.Clamp(request.PerPage ?? DefaultPageSize, 1, MaxPageSize);
        var page = Math.Max(1, request.Page ?? 1);
        return new GridPagedResult<ComplianceSupplierSummaryDto>([.. rows.Skip((int)Math.Min(int.MaxValue, (page - 1L) * size)).Take(size)], rows.Count, page, size);
    }

    private async Task<GridPagedResult<DocumentSubmissionDto>> HandleCoreAsync(ListComplianceDocumentsQuery request, CancellationToken cancellationToken)
    {
        var known = (await store.Requirements.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).ToDictionary(r => r.Id);
        var today = DateOnly.FromDateTime(context.Now);
        var query = Filter(store.Documents.Query(), request, today);
        if (request.Criticality is { } criticality)
        {
            var blocking = string.Equals(criticality, SupplierDocumentCatalogue.Blocking, StringComparison.Ordinal);
            var matching = known.Values.Where(r => SupplierDocumentCatalogue.IsBlocking(r.Criticality) == blocking).Select(r => r.Id).ToList();
            query = query.Where(s => matching.Contains(s.RequirementId));
        }

        var ordered = request.ExpiringWithinDays is null
            ? query.OrderByDescending(s => s.CreatedAt).ThenByDescending(s => s.Id)
            : query.OrderBy(s => s.ExpiresAt).ThenBy(s => s.Id);
        return await context.Paging.PageAsync<SupplierDocumentSubmission, DocumentSubmissionDto>(
            ordered,
            request.Page,
            request.PerPage,
            async rows =>
            {
                var ids = rows.Select(s => s.SupplierId).ToList();
                var names = (await store.Suppliers.ListAsync(s => ids.Contains(s.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(s => s.Id, s => s.CompanyName);
                return [.. rows.Select(s => Present(s, known.GetValueOrDefault(s.RequirementId)) with { SupplierName = names.GetValueOrDefault(s.SupplierId) })];
            },
            cancellationToken).ConfigureAwait(false);
    }

    private async Task<ComplianceDossierDto> HandleCoreAsync(GetSupplierDossierQuery request, CancellationToken cancellationToken)
    {
        var supplier = await SupplierAsync(request.SupplierId, cancellationToken).ConfigureAwait(false);
        var dossier = await builder.BuildAsync(supplier, cancellationToken).ConfigureAwait(false);
        var header = new ComplianceSupplierDto(supplier.Id, supplier.CompanyName, dossier.Country, supplier.QualificationStatus);
        return new ComplianceDossierDto(header, dossier.Summary, dossier.Overrides, dossier.Rows);
    }

    private async Task<IReadOnlyList<DocumentSubmissionDto>> HandleCoreAsync(ListSupplierDossierHistoryQuery request, CancellationToken cancellationToken)
    {
        var supplier = await SupplierAsync(request.SupplierId, cancellationToken).ConfigureAwait(false);
        var requirement = await store.Requirements.GetByIdAsync(request.RequirementId, cancellationToken).ConfigureAwait(false) ?? throw SupplierPortalErrors.Missing("requirement");
        var versions = await store.Documents.ListAsync(s => s.SupplierId == supplier.Id && s.RequirementId == requirement.Id, cancellationToken).ConfigureAwait(false);
        return [.. versions.OrderByDescending(d => d.CreatedAt).ThenByDescending(d => d.Id).Select(d => Present(d, requirement))];
    }

    private DocumentSubmissionDto Present(SupplierDocumentSubmission submission, SupplierDocumentRequirement? requirement) =>
        reader.ToDto(submission, requirement) with { ReviewerNotes = submission.ReviewerNotes, Criticality = requirement is null ? null : SupplierDocumentCatalogue.Level(requirement.Criticality) };

    private async Task<Supplier> SupplierAsync(Guid id, CancellationToken cancellationToken) =>
        await store.Suppliers.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw SupplierPortalErrors.Missing("supplier");
}

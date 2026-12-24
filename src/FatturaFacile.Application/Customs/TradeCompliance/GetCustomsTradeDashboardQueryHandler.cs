// <copyright file="GetCustomsTradeDashboardQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Customs.TradeCompliance;

/// <summary>Handles <see cref="GetCustomsTradeDashboardQuery"/>.</summary>
/// <param name="declarations">The declarations.</param>
/// <param name="assessments">The assessment decisions.</param>
/// <param name="invoiceLinks">The linked invoices.</param>
/// <param name="clock">The clock.</param>
public sealed class GetCustomsTradeDashboardQueryHandler(
    IRepository<CustomsDeclaration> declarations,
    ICustomsAssessmentReader assessments,
    CustomsInvoiceLinks invoiceLinks,
    IDateTimeProvider clock)
    : IRequestHandler<GetCustomsTradeDashboardQuery, CustomsTradeDashboardDto>
{
    /// <inheritdoc/>
    public Task<CustomsTradeDashboardDto> Handle(GetCustomsTradeDashboardQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private static Dictionary<string, int> Count(IEnumerable<string> values) =>
        values.GroupBy(v => v, StringComparer.Ordinal).ToDictionary(g => g.Key, g => g.Count(), StringComparer.Ordinal);

    private async Task<CustomsTradeDashboardDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var all = await declarations.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var decisions = await assessments.ListAsync(cancellationToken).ConfigureAwait(false);
        var decided = decisions.Select(d => d.DeclarationId).ToHashSet();
        var proven = decisions
            .Where(d => string.Equals(d.DocumentType, ICustomsAssessmentReader.ExportDocumentType, StringComparison.Ordinal))
            .Select(d => d.DeclarationId)
            .ToHashSet();

        var stages = Count(all.Select(d => CustomsWorkflowStages.Resolve(d.Status, decided.Contains(d.Id))).OfType<string>());
        string[] every = [CustomsWorkflowStages.Draft, CustomsWorkflowStages.Declared, CustomsWorkflowStages.Cleared, CustomsWorkflowStages.ArchivedEvv];
        var byStage = every.ToDictionary(s => s, s => stages.GetValueOrDefault(s), StringComparer.Ordinal);

        var today = DateOnly.FromDateTime(clock.UtcNow);
        var overdue = all.Count(d => !string.Equals(d.TransitDocumentType, CustomsTransitDocumentTypes.None, StringComparison.Ordinal)
            && d.TransitDischargedAt is null
            && d.TransitDeadlineOn < today);

        var missing = new List<CustomsMissingProofDto>();
        var unproven = all
            .Where(d => string.Equals(d.DeclarationType, CustomsDeclarationTypes.Export, StringComparison.Ordinal)
                && string.Equals(d.Status, CustomsDeclarationStatuses.Accepted, StringComparison.Ordinal)
                && !proven.Contains(d.Id))
            .OrderBy(d => d.AcceptedAt)
            .ThenBy(d => d.Id);
        foreach (var declaration in unproven)
        {
            var invoices = await invoiceLinks.LinkedAsync(declaration.Id, cancellationToken).ConfigureAwait(false);
            missing.Add(new CustomsMissingProofDto(
                declaration.Id,
                declaration.TraderDeclarationNumber,
                declaration.Mrn,
                [.. invoices.Select(i => new CustomsLinkedInvoiceDto(i.Id, i.InvoiceNumber))]));
        }

        return new CustomsTradeDashboardDto(
            Count(all.Select(d => d.DeclarationType)),
            Count(all.Select(d => d.CustomsRegime)),
            Count(all.Select(d => d.Status)),
            byStage,
            overdue,
            missing);
    }
}

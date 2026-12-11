// <copyright file="CreateCpqQuoteRevisionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Quoting.Common;
using FatturaFacile.Application.Quoting.Quotes;
using FatturaFacile.Domain.Quoting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quoting.Revisions;

/// <summary>
/// Handles <see cref="CreateCpqQuoteRevisionCommand"/> (Laravel "CreateNewQuoteRevisionHandler"): only a revision that is open for
/// the customer, rejected or expired can be revised, and only the latest of its chain. The draft takes the header, the sections
/// and the lines of the source, keeping their lineage so that the revisions can be compared; the public link and the signatures
/// stay with the source.
/// </summary>
/// <param name="quotes">The quotes.</param>
/// <param name="sections">The sections.</param>
/// <param name="lines">The lines.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="user">The current user.</param>
public sealed class CreateCpqQuoteRevisionCommandHandler(
    IRepository<CpqQuote> quotes,
    IRepository<CpqQuoteSection> sections,
    IRepository<CpqQuoteLine> lines,
    QuoteAuditTrail audit,
    ICurrentUserService user) : IRequestHandler<CreateCpqQuoteRevisionCommand, CpqQuoteDto>
{
    /// <inheritdoc/>
    public Task<CpqQuoteDto> Handle(CreateCpqQuoteRevisionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private static CpqQuoteLineValues ValuesOf(CpqQuoteLine line) =>
        new()
        {
            SelectionMode = line.SelectionMode,
            AlternativeGroup = line.AlternativeGroup,
            IsDefaultSelected = line.IsDefaultSelected,
            ProductId = line.ProductId,
            Sku = line.Sku,
            LongDescription = line.LongDescription,
            Uom = line.Uom,
            ResourceRole = line.ResourceRole,
            Quantity = line.Quantity,
            UnitPrice = line.UnitPrice,
            UnitCost = line.UnitCost,
            DiscountPercent = line.DiscountPercent,
            DiscountFixed = line.DiscountFixed,
            TierPrices = line.TierPrices,
            TaxRate = line.TaxRate,
        };

    private async Task<CpqQuoteDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var source = await quotes.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw QuotingErrors.Quote();
        if (!CpqQuoteStatuses.AllowsNewRevision(source.Status))
        {
            throw QuotingErrors.CannotRevise(source.QuoteNumber, source.Status);
        }

        var root = source.RootQuoteId ?? source.Id;
        var chain = await quotes.ListAsync(q => q.RootQuoteId == root || q.Id == root, cancellationToken).ConfigureAwait(false);
        var latest = chain.OrderByDescending(q => q.Revision).First();
        if (latest.Id != source.Id)
        {
            throw QuotingErrors.NotLatest(source.QuoteNumber, latest.QuoteNumber);
        }

        var revision = source.Revision + 1;
        var draft = new CpqQuote(CpqQuoteNumber.Format(source.NumberPrefix, source.NumberYear, source.NumberSequence, revision), source.NumberPrefix, source.NumberYear, source.NumberSequence);
        draft.AssignTenant(source.TenantId);
        draft.StartRevision(root, source.Id, revision);
        draft.SetHeader(source.ToHeader() with { ValidUntil = null });

        var sourceSections = await sections.ListAsync(s => s.QuoteId == source.Id, cancellationToken).ConfigureAwait(false);
        var sourceLines = await lines.ListAsync(l => l.QuoteId == source.Id, cancellationToken).ConfigureAwait(false);
        var newSections = new List<CpqQuoteSection>();
        var sectionIds = new Dictionary<Guid, Guid>();
        foreach (var old in sourceSections.OrderBy(s => s.SortOrder))
        {
            var section = new CpqQuoteSection(draft.Id, old.Title);
            section.AssignTenant(draft.TenantId);
            section.SetOrigin(old.OriginId ?? old.Id);
            section.SetContent(old.Description, old.PageBreakBefore, old.DiscountPercent);
            section.MoveTo(old.SortOrder);
            await sections.AddAsync(section, cancellationToken).ConfigureAwait(false);
            newSections.Add(section);
            sectionIds[old.Id] = section.Id;
        }

        var newLines = new List<CpqQuoteLine>();
        foreach (var old in sourceLines.OrderBy(l => l.SortOrder))
        {
            var line = new CpqQuoteLine(draft.Id, old.LineType, old.Description);
            line.AssignTenant(draft.TenantId);
            line.SetOrigin(old.OriginId ?? old.Id);
            line.SetValues(ValuesOf(old));
            line.Place(old.SectionId is { } sectionId && sectionIds.TryGetValue(sectionId, out var mapped) ? mapped : null, old.SortOrder);
            await lines.AddAsync(line, cancellationToken).ConfigureAwait(false);
            newLines.Add(line);
        }

        QuoteDraftWriter.Recalculate(draft, newSections, newLines);
        await quotes.AddAsync(draft, cancellationToken).ConfigureAwait(false);
        _ = await audit.RecordAsync(draft, "revision_created", user.UserId?.ToString(), ipAddress: null, new Dictionary<string, object?>(StringComparer.Ordinal) { ["from"] = source.QuoteNumber }, cancellationToken).ConfigureAwait(false);
        return CpqQuotePresenter.Present(draft, newSections, newLines);
    }
}

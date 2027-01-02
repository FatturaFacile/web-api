// <copyright file="GetSectionReportQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Sections;

/// <summary>
/// A section is a cost centre: its figures are the posted lines on it whose account feeds a line of the management report
/// (scheme B of the third-sector statements).
/// </summary>
/// <param name="gate">The capability gate.</param>
/// <param name="sections">The sections.</param>
/// <param name="mappings">The accounts of the statement lines.</param>
/// <param name="entries">The journal entries.</param>
/// <param name="lines">The journal lines.</param>
public sealed class GetSectionReportQueryHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationSection> sections,
    IRepository<AssociationStatementMapping> mappings,
    IRepository<JournalEntry> entries,
    IRepository<JournalLine> lines)
    : IRequestHandler<GetSectionReportQuery, SectionReportDto>
{
    private const string ManagementScheme = "B";

    private const string RevenuePrefix = "B-R.";

    private const string CostPrefix = "B-C.";

    private const string TaxLine = "B-C.T";

    /// <inheritdoc/>
    public Task<SectionReportDto> Handle(GetSectionReportQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <summary>A mapping for the cost centre of the line wins over the one valid for any cost centre.</summary>
    /// <param name="rows">The journal lines.</param>
    /// <param name="byAccount">The mappings by account.</param>
    /// <returns>The figures.</returns>
    private static SectionFiguresDto Figures(IEnumerable<JournalLine> rows, ILookup<Guid, AssociationStatementMapping> byAccount)
    {
        var revenues = 0m;
        var costs = 0m;
        foreach (var line in rows)
        {
            var candidates = byAccount[line.AccountId].ToList();
            var mapping = candidates.Find(m => line.CostCenterId != null && m.CostCenterId == line.CostCenterId)
                ?? candidates.Find(m => m.CostCenterId == null);
            if (mapping is null)
            {
                continue;
            }

            var net = (line.FunctionalDebit ?? line.DebitAmount) - (line.FunctionalCredit ?? line.CreditAmount);
            if (mapping.LineCode.StartsWith(RevenuePrefix, StringComparison.Ordinal))
            {
                revenues -= net;
            }
            else if (mapping.LineCode.StartsWith(CostPrefix, StringComparison.Ordinal) && !string.Equals(mapping.LineCode, TaxLine, StringComparison.Ordinal))
            {
                costs += net;
            }
        }

        return new SectionFiguresDto(revenues, costs, revenues - costs);
    }

    private async Task<SectionReportDto> HandleCoreAsync(GetSectionReportQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireReadAsync(cancellationToken).ConfigureAwait(false);
        if (request.Year is < 1900 or > 2200)
        {
            throw RequestValidationException.ForField("year", "The year is not valid.");
        }

        var byAccount = (await mappings.ListAsync(m => m.Scheme == ManagementScheme, cancellationToken).ConfigureAwait(false))
            .ToLookup(m => m.AccountId);
        var from = new DateOnly(request.Year, 1, 1);
        var to = new DateOnly(request.Year, 12, 31);
        var posted = entries.Query()
            .Where(e => e.PostingDate >= from && e.PostingDate <= to)
            .Where(e => e.Status == JournalStatuses.Posted && e.LedgerType == JournalTypes.StatutoryLedger && e.JournalType != JournalTypes.Closing);
        var mapped = byAccount.Select(g => g.Key).ToList();
        var rows = mapped.Count == 0
            ? []
            : await lines.ListAsync(l => mapped.Contains(l.AccountId) && posted.Any(e => e.Id == l.JournalEntryId), cancellationToken).ConfigureAwait(false);

        var consolidated = Figures(rows, byAccount);
        var accounts = new List<SectionAccountsDto>();
        foreach (var section in (await sections.ListAsync(s => s.IsActive, cancellationToken).ConfigureAwait(false)).OrderBy(s => s.Code, StringComparer.Ordinal))
        {
            var own = Figures(rows.Where(l => l.CostCenterId == section.CostCenterId), byAccount);
            accounts.Add(new SectionAccountsDto(section.Id, section.Code, section.Name, section.CostCenterId, own.Revenues, own.Costs, own.Result));
        }

        var revenues = consolidated.Revenues - accounts.Sum(a => a.Revenues);
        var costs = consolidated.Costs - accounts.Sum(a => a.Costs);
        return new SectionReportDto(request.Year, accounts, new SectionFiguresDto(revenues, costs, revenues - costs), consolidated);
    }
}

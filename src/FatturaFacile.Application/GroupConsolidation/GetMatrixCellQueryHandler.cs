// <copyright file="GetMatrixCellQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Ledger.Accruals;
using FatturaFacile.Domain.GroupConsolidation;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Handles <see cref="GetMatrixCellQuery"/>.</summary>
/// <param name="worksheets">The stored results.</param>
/// <param name="lots">The lots.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetMatrixCellQueryHandler(GroupWorksheetService worksheets, IRepository<InventoryProfitLot> lots, IMapper mapper)
    : IRequestHandler<GetMatrixCellQuery, CellDetailDto>
{
    private const string LotReference = "lot:";

    /// <inheritdoc/>
    public Task<CellDetailDto> Handle(GetMatrixCellQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static CellTranslationDto? Translation(GroupWorksheet worksheet, Guid nodeId, string account)
    {
        if (!worksheet.Runs.TryGetValue(nodeId, out var run))
        {
            return null;
        }

        List<GroupStoredLine> rows = [.. worksheet.Lines[nodeId].Where(l => !GroupWorksheetBalances.IsMemo(l) && string.Equals(GroupWorksheetBalances.Account(l), account, StringComparison.Ordinal))];
        var local = rows.Sum(l => GroupWorksheetBalances.Parse(l.LocalBalance));
        var translated = rows.Sum(l => GroupWorksheetBalances.Parse(l.TranslatedBalance));
        var type = rows.Count > 0 ? rows[0].RateTypeApplied : null;
        var rate = rows.Count > 0 ? rows[0].Rate : null;
        if (run.Cta != 0m && string.Equals(account, GroupAccounts.Cta, StringComparison.Ordinal))
        {
            translated -= run.Cta;
            type ??= "cta";
            rate ??= AccrualAmounts.Text8(run.ClosingRate);
        }

        return type is null ? null : new CellTranslationDto(GroupMath.Text(local), run.LocalCurrency, type, rate!, GroupMath.Text(translated));
    }

    private async Task<CellDetailDto> HandleCoreAsync(GetMatrixCellQuery request, CancellationToken cancellationToken)
    {
        var worksheet = await worksheets.LoadAsync(request.PerimeterId, cancellationToken).ConfigureAwait(false);
        var account = request.AccountCode!;
        var column = request.Column!;
        var isEntity = column.StartsWith(GroupWorksheetBalances.EntityPrefix, StringComparison.Ordinal);
        if (!isEntity && !worksheet.Cells.ContainsKey(column))
        {
            throw GroupConsolidationErrors.ColumnInvalid();
        }

        var amount = worksheet.Cells.TryGetValue(column, out var values) ? values.GetValueOrDefault(account) : 0m;
        var detail = new CellDetailDto { AccountCode = account, Column = column, Amount = GroupMath.Text(amount) };
        if (isEntity)
        {
            return Guid.TryParse(column.AsSpan(GroupWorksheetBalances.EntityPrefix.Length), out var nodeId)
                ? detail with { Translation = Translation(worksheet, nodeId, account) }
                : throw GroupConsolidationErrors.ColumnInvalid();
        }

        var entries = string.Equals(column, GroupWorksheetBalances.Aggregate, StringComparison.Ordinal)
            ? []
            : await EntriesAsync(worksheet, account, column, cancellationToken).ConfigureAwait(false);
        return detail with { Entries = entries };
    }

    private async Task<IReadOnlyList<CellEntryDto>> EntriesAsync(GroupWorksheet worksheet, string account, string column, CancellationToken cancellationToken)
    {
        var perimeterId = worksheet.Perimeter.Id;
        var byReference = (await lots.ListAsync(l => l.PerimeterId == perimeterId, cancellationToken).ConfigureAwait(false))
            .ToDictionary(l => LotReference + l.Id.ToString(), StringComparer.Ordinal);
        var all = string.Equals(column, GroupWorksheetBalances.Final, StringComparison.Ordinal);
        return
        [
            .. worksheet.Journals
                .Where(j => all || string.Equals(GroupWorksheetBalances.Column(j.Phase), column, StringComparison.Ordinal))
                .SelectMany(j => worksheet.JournalLines[j.Id]
                    .Where(l => string.Equals(l.AccountCode, account, StringComparison.Ordinal))
                    .Select(l => mapper.Map<CellEntryDto>(l) with
                    {
                        Number = j.Number,
                        Phase = j.Phase,
                        Description = j.Description,
                        SourceDetail = l.SourceRef is { } reference && byReference.TryGetValue(reference, out var lot)
                            ? new CellSourceDto(lot.Kind, lot.Source, lot.ItemReference, lot.LotReference)
                            : null,
                    })),
        ];
    }
}

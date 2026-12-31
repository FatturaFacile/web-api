// <copyright file="GroupMatrixBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Presents the worksheet.</summary>
/// <param name="journalViews">The account names.</param>
public sealed class GroupMatrixBuilder(GroupJournalViews journalViews)
{
    /// <summary>Builds the matrix.</summary>
    /// <param name="worksheet">The worksheet.</param>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>The matrix.</returns>
    public Task<MatrixDto> BuildAsync(GroupWorksheet worksheet, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(worksheet);
        return BuildCoreAsync(worksheet, cancellationToken);
    }

    private static List<MatrixColumnDto> Columns(GroupWorksheet worksheet)
    {
        List<MatrixColumnDto> columns =
        [
            .. worksheet.Nodes.Select(n => new MatrixColumnDto
            {
                Key = GroupWorksheetBalances.EntityPrefix + n.Id.ToString(),
                Type = "entity",
                NodeId = n.Id,
                Label = n.Name,
                Currency = n.Currency,
                SharePct = GroupMath.Percent(n.Share * 100m),
            }),
        ];
        columns.AddRange(worksheet.Columns.Skip(worksheet.Nodes.Count).Select(k => new MatrixColumnDto { Key = k, Type = k }));
        return columns;
    }

    private async Task<MatrixDto> BuildCoreAsync(GroupWorksheet worksheet, CancellationToken cancellationToken)
    {
        var totals = worksheet.Columns.ToDictionary(k => k, _ => 0m, StringComparer.Ordinal);
        List<MatrixRowDto> rows = [];
        foreach (var code in worksheet.Codes)
        {
            var description = GroupAccountDescriber.Describe(code, worksheet.Natures.GetValueOrDefault(code));
            var cells = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var column in worksheet.Columns)
            {
                var amount = worksheet.Cells[column].GetValueOrDefault(code);
                totals[column] += amount;
                cells[column] = GroupMath.Text(amount);
            }

            rows.Add(new MatrixRowDto
            {
                AccountCode = code,
                AccountName = description.LabelKey is null ? code : await journalViews.AccountNameAsync(code, cancellationToken).ConfigureAwait(false),
                LabelKey = description.LabelKey,
                Nature = description.Nature,
                Section = description.Section,
                Cells = cells,
            });
        }

        return new MatrixDto(Columns(worksheet), rows, totals.ToDictionary(t => t.Key, t => GroupMath.Text(t.Value), StringComparer.Ordinal));
    }
}

// <copyright file="ExportConsolidationXbrlQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Handles <see cref="ExportConsolidationXbrlQuery"/>.</summary>
/// <param name="worksheets">The stored results.</param>
public sealed class ExportConsolidationXbrlQueryHandler(GroupWorksheetService worksheets) : IRequestHandler<ExportConsolidationXbrlQuery, GroupExportFile>
{
    /// <inheritdoc/>
    public Task<GroupExportFile> Handle(ExportConsolidationXbrlQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GroupExportFile> HandleCoreAsync(ExportConsolidationXbrlQuery request, CancellationToken cancellationToken)
    {
        var worksheet = await worksheets.LoadAsync(request.PerimeterId, cancellationToken).ConfigureAwait(false);
        if (worksheet.Codes.Count == 0)
        {
            throw GroupConsolidationErrors.ConsolidationNotExecuted();
        }

        var final = worksheet.Cells[GroupWorksheetBalances.Final];
        var statements = GroupStatementBuilder.Build(final, worksheet.Opening, worksheet.Natures);
        List<(string Account, string Nature, decimal Balance)> balances =
        [
            .. worksheet.Codes.Select(c => (c, GroupAccountDescriber.Describe(c, worksheet.Natures.GetValueOrDefault(c)).Nature, final.GetValueOrDefault(c))),
        ];
        var content = GroupXbrlWriter.Write(worksheet.Perimeter, balances, statements);
        return new GroupExportFile(GroupExportNames.File(worksheet.Perimeter, "xbrl"), "application/xml", content);
    }
}

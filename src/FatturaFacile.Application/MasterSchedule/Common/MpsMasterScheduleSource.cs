// <copyright file="MpsMasterScheduleSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.MrpPlanning.Common;
using FatturaFacile.Application.MrpPlanning.Engine;
using FatturaFacile.Domain.MasterSchedule;
using FatturaFacile.Domain.MrpPlanning;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.MasterSchedule.Common;

/// <summary>Hands the released receipts to MRP as demand.</summary>
/// <param name="lines">The released receipts.</param>
public sealed class MpsMasterScheduleSource(IRepository<MpsLine> lines) : IMrpMasterScheduleSource
{
    /// <inheritdoc/>
    public async Task<IReadOnlyList<DemandLine>> ListAsync(DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var rows = await lines.ListAsync(l => l.DueDate >= from && l.DueDate <= to && l.Quantity > 0m, cancellationToken).ConfigureAwait(false);
        var demand = rows.OrderBy(l => l.DueDate).ThenBy(l => l.Id)
            .Select(l => new DemandLine(MrpVocabulary.DemandMpsLine, l.Id.ToString(), l.MfgItemId, l.DueDate, l.Quantity));
        return [.. demand];
    }
}

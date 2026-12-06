// <copyright file="NoSupplierNcrSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;

namespace FatturaFacile.Application.Procurement.Performance;

/// <summary>
/// The default <see cref="ISupplierNcrSource"/>: there is no quality module, so there are no reports.
/// </summary>
public sealed class NoSupplierNcrSource : ISupplierNcrSource
{
    /// <inheritdoc />
    public Task<NcrCounts> CountAsync(Guid supplierId, ProcurementPeriod period, CancellationToken cancellationToken) =>
        Task.FromResult(NcrCounts.None);
}

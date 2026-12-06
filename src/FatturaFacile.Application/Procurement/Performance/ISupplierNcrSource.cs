// <copyright file="ISupplierNcrSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;

namespace FatturaFacile.Application.Procurement.Performance;

/// <summary>
/// Counts the supplier defect non-conformance reports that lower the quality score of a supplier (Laravel reads the table
/// "qi_ncrs" of the quality module when it exists). The default source finds none until the quality module is ported.
/// </summary>
public interface ISupplierNcrSource
{
    /// <summary>
    /// Counts the reports of a supplier opened in a period, by severity.
    /// </summary>
    /// <param name="supplierId">The supplier.</param>
    /// <param name="period">The period.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The counts.</returns>
    public Task<NcrCounts> CountAsync(Guid supplierId, ProcurementPeriod period, CancellationToken cancellationToken);
}

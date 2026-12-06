// <copyright file="SubledgerOpenItems.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// The open items one journal opened while its lines were posted, so a payment line can settle the item of the line before it even
/// when nothing is saved yet.
/// </summary>
public sealed class SubledgerOpenItems
{
    /// <summary>
    /// Gets the customer items opened so far.
    /// </summary>
    public IList<CustomerSubledgerItem> Customers { get; } = [];

    /// <summary>
    /// Gets the supplier items opened so far.
    /// </summary>
    public IList<SupplierSubledgerItem> Suppliers { get; } = [];
}

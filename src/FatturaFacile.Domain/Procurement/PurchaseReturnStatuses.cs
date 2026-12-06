// <copyright file="PurchaseReturnStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Procurement;

/// <summary>
/// The statuses and the types of a purchase return (Laravel "ProcurementService::processPurchaseReturn").
/// </summary>
public static class PurchaseReturnStatuses
{
    /// <summary>
    /// The status of a return that was only drafted (the default of the column).
    /// </summary>
    public const string Draft = "draft";

    /// <summary>
    /// The return waits for the credit note of the supplier.
    /// </summary>
    public const string CreditRequested = "credit_requested";

    /// <summary>
    /// The return waits for the replacement goods of the supplier.
    /// </summary>
    public const string ReplacementRequested = "replacement_requested";

    /// <summary>
    /// The credit note of the supplier was linked to the return.
    /// </summary>
    public const string Credited = "credited";

    /// <summary>
    /// The return type that asks the supplier for a credit note.
    /// </summary>
    public const string CreditType = "credit";

    /// <summary>
    /// The return type that asks the supplier for replacement goods.
    /// </summary>
    public const string ReplacementType = "replacement";

    /// <summary>
    /// Gets the return types a request can name.
    /// </summary>
    public static IReadOnlyList<string> Types { get; } = [CreditType, ReplacementType];
}

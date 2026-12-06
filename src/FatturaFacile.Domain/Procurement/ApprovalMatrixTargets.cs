// <copyright file="ApprovalMatrixTargets.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Procurement;

/// <summary>
/// The documents an approval matrix can govern. The API names them with an alias; the table "approval_matrixes" stores the
/// Laravel model class, so a database shared with the Laravel application keeps working.
/// </summary>
public static class ApprovalMatrixTargets
{
    /// <summary>
    /// The alias of the purchase order.
    /// </summary>
    public const string PurchaseOrder = "purchase_order";

    /// <summary>
    /// The alias of the purchase requisition.
    /// </summary>
    public const string PurchaseRequisition = "purchase_requisition";

    /// <summary>
    /// The alias of the supplier invoice (passive invoice).
    /// </summary>
    public const string PassiveInvoice = "passive_invoice";

    private static readonly Dictionary<string, string> StoredTypes = new(StringComparer.Ordinal)
    {
        [PurchaseOrder] = @"Modules\Procurement\Models\PurchaseOrder",
        [PurchaseRequisition] = @"Modules\Procurement\Models\PurchaseRequisition",
        [PassiveInvoice] = @"App\Models\PassiveInvoice",
    };

    /// <summary>
    /// Gets the aliases the procurement approval matrices accept (orders and requisitions).
    /// </summary>
    public static IReadOnlyList<string> ProcurementAliases { get; } = [PurchaseOrder, PurchaseRequisition];

    /// <summary>
    /// Determines whether an alias is one of <see cref="ProcurementAliases"/> (case-sensitive).
    /// </summary>
    /// <param name="alias">The alias.</param>
    /// <returns><see langword="true"/> for a procurement target.</returns>
    public static bool IsProcurementTarget(string? alias) => alias is not null && ProcurementAliases.Contains(alias, StringComparer.Ordinal);

    /// <summary>
    /// Gets the class name stored for an alias.
    /// </summary>
    /// <param name="alias">The alias.</param>
    /// <returns>The stored value.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The alias is unknown.</exception>
    public static string StoredType(string alias)
    {
        ArgumentNullException.ThrowIfNull(alias);
        return StoredTypes.TryGetValue(alias, out var stored)
            ? stored
            : throw new ArgumentOutOfRangeException(nameof(alias), alias, "Unknown approval matrix target.");
    }

    /// <summary>
    /// Gets the alias of a stored class name.
    /// </summary>
    /// <param name="storedType">The stored value.</param>
    /// <returns>The alias, or <see langword="null"/> when the class is not a known target.</returns>
    public static string? AliasOf(string? storedType) =>
        StoredTypes.FirstOrDefault(pair => string.Equals(pair.Value, storedType, StringComparison.Ordinal)).Key;
}

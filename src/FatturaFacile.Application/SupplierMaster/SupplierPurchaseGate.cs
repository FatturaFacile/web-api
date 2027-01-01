// <copyright file="SupplierPurchaseGate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.SupplierPortals;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>
/// The purchase order gate (Laravel "SupplierMasterGuard"): creation, approval and issue of an order are refused when the
/// policy blocks the stage and no override covers it. Every block and every use of an override is audited.
/// </summary>
/// <param name="suppliers">The suppliers.</param>
/// <param name="evaluator">The evaluator.</param>
/// <param name="audit">The audit ledger.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="dossier">The compliance dossier of the supplier portal.</param>
public sealed class SupplierPurchaseGate(
    IRepository<Supplier> suppliers,
    SupplierComplianceEvaluator evaluator,
    SupplierComplianceAudit audit,
    IUnitOfWork unitOfWork,
    SupplierDossierGate dossier)
{
    /// <summary>Checks a stage of a purchase order; call it before the order changes.</summary>
    /// <param name="supplierId">The supplier.</param>
    /// <param name="stage">create, approve or issue.</param>
    /// <param name="orderId">The order, when it exists.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Exceptions.RequestValidationException">The stage is blocked (422 on the supplier).</exception>
    public async Task EnsureAsync(Guid supplierId, string stage, Guid? orderId, CancellationToken cancellationToken)
    {
        var supplier = await suppliers.GetByIdAsync(supplierId, cancellationToken).ConfigureAwait(false);
        if (supplier is null)
        {
            return;
        }

        var documents = await dossier.BlockersAsync(supplier, ComplianceScopes.PurchaseOrder, cancellationToken).ConfigureAwait(false);
        if (documents.Count > 0)
        {
            var refused = new Dictionary<string, object?>(StringComparer.Ordinal) { ["stage"] = stage, ["documents"] = documents, ["purchase_order_id"] = orderId };
            await audit.RecordAsync("PO_BLOCKED_BY_SUPPLIER_COMPLIANCE", nameof(Supplier), supplier.Id, refused, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            throw ProcurementErrors.RuleViolation(
                "supplier_id",
                $"The supplier is blocked by its compliance documents ({string.Join(", ", documents)}).");
        }

        var evaluation = await evaluator.EvaluateAsync(supplier, stage, cancellationToken).ConfigureAwait(false);
        if (evaluation.Issues.Count == 0 || !string.Equals(evaluation.Mode, "block", StringComparison.Ordinal))
        {
            return;
        }

        var codes = evaluation.Issues.Select(i => i.Code).Distinct(StringComparer.Ordinal).ToList();
        var details = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["stage"] = stage,
            ["reasons"] = codes,
            ["override_id"] = evaluation.Override?.Id,
            ["purchase_order_id"] = orderId,
        };
        var action = evaluation.Override is null ? "PO_BLOCKED_BY_SUPPLIER_COMPLIANCE" : "PO_SUPPLIER_OVERRIDE_USED";
        await audit.RecordAsync(action, nameof(Supplier), supplier.Id, details, cancellationToken).ConfigureAwait(false);
        if (evaluation.Override is not null)
        {
            return;
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        throw ProcurementErrors.RuleViolation(
            "supplier_id",
            $"The supplier does not meet the purchasing requirements ({string.Join(", ", codes)}).");
    }
}

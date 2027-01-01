// <copyright file="SupplierPaymentComplianceGate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Payables;
using FatturaFacile.Application.SupplierPortals;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>
/// The payment gate of the certificate vault (Laravel "SupplierPaymentGuard"): invalid mandatory certificates and a suspended
/// or blacklisted supplier stop payments when the payment stage is "block", unless an override covers it.
/// </summary>
/// <param name="suppliers">The suppliers.</param>
/// <param name="evaluator">The evaluator.</param>
/// <param name="audit">The audit ledger.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="dossier">The compliance dossier of the supplier portal.</param>
public sealed class SupplierPaymentComplianceGate(
    IRepository<Supplier> suppliers,
    SupplierComplianceEvaluator evaluator,
    SupplierComplianceAudit audit,
    IUnitOfWork unitOfWork,
    SupplierDossierGate dossier) : ISupplierComplianceGate
{
    /// <summary>The problem code of a blocked payment.</summary>
    public const string BlockedCode = "supplier_payment_blocked";

    /// <summary>The error code of a payment held for missing, refused or expired documents.</summary>
    public const string DocumentsBlockedCode = "supplier_documents_blocked";

    /// <inheritdoc/>
    public async Task AssertCanBePaidAsync(Guid supplierId, CancellationToken cancellationToken)
    {
        var supplier = await suppliers.GetByIdAsync(supplierId, cancellationToken).ConfigureAwait(false);
        if (supplier is null)
        {
            return;
        }

        var documents = await dossier.BlockersAsync(supplier, ComplianceScopes.Payment, cancellationToken).ConfigureAwait(false);
        if (documents.Count > 0)
        {
            var refused = new Dictionary<string, object?>(StringComparer.Ordinal) { ["documents"] = documents };
            await audit.RecordAsync("PAYMENT_BLOCKED_BY_SUPPLIER_COMPLIANCE", nameof(Supplier), supplier.Id, refused, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            throw new BusinessRuleViolationException(
                DocumentsBlockedCode,
                $"The supplier {supplier.CompanyName} cannot be paid ({string.Join(", ", documents)}).",
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["supplier"] = supplier.CompanyName, ["documents"] = string.Join(", ", documents) });
        }

        var evaluation = await evaluator.EvaluateAsync(supplier, SupplierMasterRules.PaymentStage, cancellationToken).ConfigureAwait(false);
        if (evaluation.Issues.Count == 0 || !string.Equals(evaluation.Mode, "block", StringComparison.Ordinal))
        {
            return;
        }

        var codes = evaluation.Issues
            .Select(i => i.DocumentType is null ? i.Code : $"{i.Code}:{i.DocumentType}")
            .Distinct(StringComparer.Ordinal)
            .ToList();
        var details = new Dictionary<string, object?>(StringComparer.Ordinal) { ["reasons"] = codes, ["override_id"] = evaluation.Override?.Id };
        var action = evaluation.Override is null ? "PAYMENT_BLOCKED_BY_SUPPLIER_COMPLIANCE" : "PAYMENT_SUPPLIER_OVERRIDE_USED";
        await audit.RecordAsync(action, nameof(Supplier), supplier.Id, details, cancellationToken).ConfigureAwait(false);
        if (evaluation.Override is not null)
        {
            return;
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        throw new BusinessRuleViolationException(
            BlockedCode,
            $"The supplier {supplier.CompanyName} cannot be paid ({string.Join(", ", codes)}).",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["supplier"] = supplier.CompanyName, ["reasons"] = string.Join(", ", codes) });
    }
}

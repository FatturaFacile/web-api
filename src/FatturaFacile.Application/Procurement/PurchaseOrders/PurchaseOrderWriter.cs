// <copyright file="PurchaseOrderWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.Suppliers;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.PurchaseOrders;

/// <summary>
/// Creates a draft purchase order and changes the fields of a draft (Laravel "ProcurementService::createPurchaseOrder" and
/// "PurchaseOrderLifecycleService::updateDraft"). The number comes from the gapless "purchase_order" series of the year of
/// the order date; the payment terms and the incoterm default to those of the supplier; an order on an agreement is a
/// "blanket_release". The changes are saved by the caller.
/// </summary>
/// <param name="orders">The purchase orders.</param>
/// <param name="suppliers">The access to the suppliers.</param>
/// <param name="contracts">The agreements.</param>
/// <param name="eligibility">The supplier eligibility check.</param>
/// <param name="lineWriter">The writer of the order lines.</param>
/// <param name="journal">The numbering and the event log of the purchase orders.</param>
/// <param name="projects">The projects.</param>
/// <param name="tenants">The tenant of the request.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one writer, injected.")]
public sealed class PurchaseOrderWriter(
    IRepository<PurchaseOrder> orders,
    SupplierAccess suppliers,
    IRepository<SupplierContract> contracts,
    SupplierOrderEligibility eligibility,
    PurchaseOrderLineWriter lineWriter,
    PurchaseOrderJournal journal,
    IProjectLookup projects,
    ITenantProvider tenants)
{
    private const string EmptyList = "[]";

    /// <summary>
    /// Creates a draft order with its lines.
    /// </summary>
    /// <param name="input">The validated request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The new order (added to the repository, not saved).</returns>
    /// <exception cref="Exceptions.RequestValidationException">The supplier, the agreement or a line does not allow the order (422).</exception>
    public Task<PurchaseOrder> CreateAsync(PurchaseOrderInput input, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(input);
        return CreateCoreAsync(input, cancellationToken);
    }

    /// <summary>
    /// Changes the fields that were sent of a draft order and replaces its lines when lines were sent.
    /// </summary>
    /// <param name="order">The draft order.</param>
    /// <param name="input">The validated request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the order is changed (not saved).</returns>
    /// <exception cref="Exceptions.RequestValidationException">A line does not allow the order (422).</exception>
    public Task UpdateAsync(PurchaseOrder order, PurchaseOrderInput input, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(input);
        return UpdateCoreAsync(order, input, cancellationToken);
    }

    private static void RequireUsable(SupplierContract? contract, Supplier owner, DateOnly orderDate)
    {
        if (contract is null || contract.SupplierId != owner.Id)
        {
            throw ProcurementErrors.RuleViolation("supplier_contract_id", "The agreement does not belong to the supplier.");
        }

        if (!string.Equals(contract.Status, SupplierContractStatuses.Active, StringComparison.Ordinal))
        {
            throw ProcurementErrors.RuleViolation("supplier_contract_id", $"The agreement is {contract.Status}: no call-off can be ordered.");
        }

        if (!contract.CoversDay(orderDate))
        {
            throw ProcurementErrors.RuleViolation("supplier_contract_id", "The order date is outside the validity of the agreement.");
        }
    }

    private static void ApplyExchange(PurchaseOrder order, PurchaseOrderInput input)
    {
        if (!input.ExchangeRate.HasValue && !input.ExchangeRateDate.HasValue && !input.ExchangeRateSource.HasValue)
        {
            return;
        }

        order.SetExchange(
            input.ExchangeRate.HasValue ? input.ExchangeRate.Value ?? 1m : order.ExchangeRate,
            input.ExchangeRateDate.HasValue ? input.ExchangeRateDate.Value : order.ExchangeRateDate,
            input.ExchangeRateSource.HasValue ? ProcurementInputs.Text(input.ExchangeRateSource.Value) : order.ExchangeRateSource);
    }

    private static void ApplyDimensions(PurchaseOrder order, PurchaseOrderInput input) =>
        order.SetDimensions(
            input.BranchId.HasValue ? input.BranchId.Value : order.BranchId,
            input.DepartmentId.HasValue ? input.DepartmentId.Value : order.DepartmentId,
            input.CostCenterId.HasValue ? input.CostCenterId.Value : order.CostCenterId,
            input.ProjectId.HasValue ? input.ProjectId.Value : order.ProjectId);

    private static void ApplyTerms(PurchaseOrder order, PurchaseOrderInput input) =>
        order.SetCommercialTerms(
            input.PaymentTermsCode.HasValue ? ProcurementInputs.Text(input.PaymentTermsCode.Value) : order.PaymentTermsCode,
            input.Incoterms.HasValue ? ProcurementInputs.Text(input.Incoterms.Value) : order.Incoterms,
            input.ShippingAddress.HasValue ? input.ShippingAddress.Value ?? EmptyList : order.ShippingAddress);

    private async Task EnsureProjectAsync(Guid? projectId, CancellationToken cancellationToken)
    {
        if (projectId is { } id && !await projects.ExistsAsync(id, cancellationToken).ConfigureAwait(false))
        {
            throw ProcurementErrors.RuleViolation("project_id", "The project does not exist in the active company.");
        }
    }

    private async Task<PurchaseOrder> CreateCoreAsync(PurchaseOrderInput input, CancellationToken cancellationToken)
    {
        await EnsureProjectAsync(input.ProjectId.Value, cancellationToken).ConfigureAwait(false);
        var supplier = await suppliers.RequireAsync(input.SupplierId.Value!.Value, cancellationToken).ConfigureAwait(false);
        await eligibility.RequireForNewOrderAsync(supplier, cancellationToken).ConfigureAwait(false);
        var orderDate = input.OrderDate.Value!.Value;
        var contract = await ContractOfAsync(input, supplier, orderDate, cancellationToken).ConfigureAwait(false);
        var number = await journal.NextNumberAsync(orderDate, cancellationToken).ConfigureAwait(false);
        var currency = ProcurementInputs.Text(input.Currency.Value)?.ToUpperInvariant() ?? SupplierContract.DefaultCurrency;
        var order = new PurchaseOrder(supplier.Id, number, orderDate, currency);
        order.AssignTenant(tenants.TenantId);
        order.MirrorPoNumber();
        order.SetOrderType(contract is not null ? PurchaseOrderTypes.BlanketRelease : ProcurementInputs.Text(input.OrderType.Value) ?? PurchaseOrderTypes.Standard);
        order.SetDeliveryDueDate(input.ExpectedDeliveryDate.Value);
        order.SetExchange(input.ExchangeRate.Value ?? 1m, input.ExchangeRateDate.Value, ProcurementInputs.Text(input.ExchangeRateSource.Value));
        order.SetDimensions(input.BranchId.Value, input.DepartmentId.Value, input.CostCenterId.Value, input.ProjectId.Value);
        order.SetCommercialTerms(
            ProcurementInputs.Text(input.PaymentTermsCode.Value) ?? supplier.PaymentTermsCode,
            ProcurementInputs.Text(input.Incoterms.Value) ?? supplier.Incoterms,
            input.ShippingAddress.Value ?? EmptyList);
        order.SetNotes(input.Notes.Value);
        order.LinkSources(contract?.Id, input.PurchaseRequisitionId.Value);
        await lineWriter.WriteAsync(order, supplier, contract, input.Lines.Value!, cancellationToken).ConfigureAwait(false);
        await orders.AddAsync(order, cancellationToken).ConfigureAwait(false);
        await journal.RecordAsync(
            order.Id,
            "created",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["po_number"] = order.OrderNumber, ["total"] = order.TotalGross },
            cancellationToken).ConfigureAwait(false);
        return order;
    }

    private async Task<SupplierContract?> ContractOfAsync(PurchaseOrderInput input, Supplier owner, DateOnly orderDate, CancellationToken cancellationToken)
    {
        if (input.SupplierContractId.Value is not { } contractId)
        {
            return null;
        }

        var contract = await contracts.GetByIdAsync(contractId, cancellationToken).ConfigureAwait(false);
        RequireUsable(contract, owner, orderDate);
        return contract;
    }

    private async Task UpdateCoreAsync(PurchaseOrder order, PurchaseOrderInput input, CancellationToken cancellationToken)
    {
        await EnsureProjectAsync(input.ProjectId.HasValue ? input.ProjectId.Value : null, cancellationToken).ConfigureAwait(false);
        if (input.OrderDate.Value is { } orderDate)
        {
            order.ChangeDate(orderDate);
        }

        if (input.ExpectedDeliveryDate.HasValue)
        {
            order.SetDeliveryDueDate(input.ExpectedDeliveryDate.Value);
        }

        if (ProcurementInputs.Text(input.Currency.Value) is { } currency)
        {
            order.ChangeCurrency(currency.ToUpperInvariant());
        }

        ApplyExchange(order, input);
        ApplyDimensions(order, input);
        ApplyTerms(order, input);
        if (input.Notes.HasValue)
        {
            order.SetNotes(input.Notes.Value);
        }

        if (input.Lines.Value is { } lines)
        {
            var supplier = await suppliers.RequireAsync(order.SupplierId, cancellationToken).ConfigureAwait(false);
            var contract = order.SupplierContractId is { } contractId
                ? await contracts.GetByIdAsync(contractId, cancellationToken).ConfigureAwait(false)
                : null;
            await lineWriter.WriteAsync(order, supplier, contract, lines, cancellationToken).ConfigureAwait(false);
        }

        await journal.RecordAsync(order.Id, "updated", payload: null, cancellationToken).ConfigureAwait(false);
    }
}

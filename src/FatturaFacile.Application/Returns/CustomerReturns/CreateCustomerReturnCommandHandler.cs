// <copyright file="CreateCustomerReturnCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Returns.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Returns.CustomerReturns;

/// <summary>
/// Handles <see cref="CreateCustomerReturnCommand"/> (Laravel "CustomerReturnService::create"): the reason must be active, the
/// return is evaluated against its invoice or delivery note, a return after its window needs an approver who overrides it, and the
/// lines are priced from the source document.
/// </summary>
/// <param name="customerReturns">The customer returns.</param>
/// <param name="returnLines">The lines of the customer returns.</param>
/// <param name="reasons">The reason codes.</param>
/// <param name="contacts">The customers.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="salesOrders">The sales orders.</param>
/// <param name="products">The products.</param>
/// <param name="settings">The settings of the returns.</param>
/// <param name="evaluator">The eligibility evaluator.</param>
/// <param name="numbering">The return numbers.</param>
/// <param name="access">The approvers of the returns.</param>
/// <param name="calendar">The calendar of the company.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="events">The document events.</param>
/// <param name="reader">The customer return reader.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateCustomerReturnCommandHandler(
    IRepository<CustomerReturn> customerReturns,
    IRepository<CustomerReturnLine> returnLines,
    IRepository<ReturnReasonCode> reasons,
    IRepository<Contact> contacts,
    IRepository<Warehouse> warehouses,
    IRepository<SalesOrder> salesOrders,
    IRepository<CatalogProduct> products,
    ReturnsSettingsProvider settings,
    ReturnEligibilityEvaluator evaluator,
    ReturnsNumbering numbering,
    ReturnsApprovalAccess access,
    ITenantCalendar calendar,
    ITenantProvider tenants,
    IDocumentEventRecorder events,
    CustomerReturnReader reader,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateCustomerReturnCommand, CustomerReturnDto>
{
    /// <summary>The name of the document type of the events of a customer return.</summary>
    public const string EventType = "customer_return";

    /// <inheritdoc/>
    public Task<CustomerReturnDto> Handle(CreateCustomerReturnCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CustomerReturnDto> HandleCoreAsync(CreateCustomerReturnCommand command, CancellationToken cancellationToken)
    {
        var contactId = command.ContactId.Value!.Value;
        var reasonCode = command.ReasonCode.Value!;
        await EnsureReferencesAsync(command, contactId, reasonCode, cancellationToken).ConfigureAwait(false);

        var lines = command.Lines.Value!;
        var evaluation = await evaluator.EvaluateAsync(
            new ReturnEvaluationRequest(contactId, command.InvoiceId.Value, command.DeliveryNoteId.Value, reasonCode, command.RequestedOn.Value, command.RestockingFeePercent.Value, [.. lines.Select(l => l.ToRequest())]),
            cancellationToken).ConfigureAwait(false);
        if (!evaluation.Eligible)
        {
            if (command.OverrideWindow.Value != true)
            {
                throw ReturnsErrors.WindowPassed(evaluation.ReturnWindowDays);
            }

            if (!await access.IsApproverAsync(cancellationToken).ConfigureAwait(false))
            {
                throw ReturnsErrors.OverrideRefused();
            }
        }

        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var number = await numbering.NextAsync(today.Year, cancellationToken).ConfigureAwait(false);
        var customerReturn = new CustomerReturn(contactId, number, ReturnBarcodes.For(number), reasonCode, command.RequestedOn.Value ?? today);
        customerReturn.AssignTenant(tenants.TenantId);
        customerReturn.SetSources(command.InvoiceId.Value, command.DeliveryNoteId.Value, command.SalesOrderId.Value, command.WarehouseId.Value);
        customerReturn.SetShipment(
            command.Channel.Value ?? CustomerReturnChannels.Backoffice,
            command.Carrier.Value ?? ReturnBarcodes.DefaultCarrier,
            command.ReturnTrackingNumber.Value ?? ReturnBarcodes.TrackingFor(number));
        customerReturn.SetNotes(command.CustomerNotes.Value, command.InternalNotes.Value, command.PhotoUrls.Value);
        customerReturn.RecordEligibility(
            new ReturnEligibilityFacts(
                evaluation.WithinReturnWindow,
                evaluation.WithinWarrantyWindow,
                evaluation.DaysSincePurchase,
                evaluation.RestockingFeeApplicable,
                evaluation.RestockingFeePercent,
                evaluation.RestockingFeeAmount,
                evaluation.GrossReturnAmount,
                evaluation.NetRefundableAmount),
            windowOverridden: !evaluation.Eligible);
        await customerReturns.AddAsync(customerReturn, cancellationToken).ConfigureAwait(false);

        for (var index = 0; index < lines.Count; index++)
        {
            await AddLineAsync(customerReturn, lines[index], evaluation.Lines[index], index, cancellationToken).ConfigureAwait(false);
        }

        await events.RecordAsync(
            EventType,
            customerReturn.Id,
            "customer_return_requested",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["channel"] = customerReturn.Channel, ["restocking_fee_amount"] = customerReturn.RestockingFeeAmount },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.ShowAsync(customerReturn, cancellationToken).ConfigureAwait(false);
    }

    private async Task EnsureReferencesAsync(CreateCustomerReturnCommand command, Guid contactId, string reasonCode, CancellationToken cancellationToken)
    {
        if (!await contacts.AnyAsync(c => c.Id == contactId, cancellationToken).ConfigureAwait(false))
        {
            throw ReturnsErrors.UnknownCustomer();
        }

        if (command.WarehouseId.Value is { } warehouseId && !await warehouses.AnyAsync(w => w.Id == warehouseId, cancellationToken).ConfigureAwait(false))
        {
            throw ReturnsErrors.NoWarehouse();
        }

        if (command.SalesOrderId.Value is { } orderId && !await salesOrders.AnyAsync(o => o.Id == orderId, cancellationToken).ConfigureAwait(false))
        {
            throw ReturnsErrors.SalesOrderMissing();
        }

        _ = await settings.EnsureAsync(cancellationToken).ConfigureAwait(false);
        if (!await reasons.AnyAsync(r => r.Code == reasonCode && r.IsActive, cancellationToken).ConfigureAwait(false))
        {
            throw ReturnsErrors.UnknownReason(reasonCode);
        }
    }

    private async Task AddLineAsync(CustomerReturn customerReturn, CustomerReturnLineInput input, ReturnEligibilityLineDto priced, int index, CancellationToken cancellationToken)
    {
        if (priced.ProductId is not { } productId || !await products.AnyAsync(p => p.Id == productId, cancellationToken).ConfigureAwait(false))
        {
            throw ReturnsErrors.LineOutsideSource(index, "product_id");
        }

        var line = new CustomerReturnLine(customerReturn.Id, productId, priced.Description, priced.Quantity, priced.UnitPrice, priced.TaxRate);
        line.AssignTenant(tenants.TenantId);
        line.SetSources(input.InvoiceItemId.Value, input.DeliveryNoteItemId.Value, input.SalesOrderItemId.Value);
        line.SetDetails(input.SerialNumber.Value, input.LotNumber.Value, input.ReasonCode.Value ?? customerReturn.ReasonCode, input.PhotoUrls.Value);
        await returnLines.AddAsync(line, cancellationToken).ConfigureAwait(false);
    }
}

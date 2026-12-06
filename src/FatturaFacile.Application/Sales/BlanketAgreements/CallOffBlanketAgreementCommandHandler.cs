// <copyright file="CallOffBlanketAgreementCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Sales.Orders;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.BlanketAgreements;

/// <summary>
/// Handles <see cref="CallOffBlanketAgreementCommand"/> (Laravel "BlanketAgreementService::callOff"): releases a draft sales order
/// against an active agreement inside its validity period. Each release line names the agreement line and the quantity (or the
/// amount, converted at the net price of the line) to call off; a quantity based agreement checks every line against its target
/// quantity and a value based one the whole release against the committed amount, both with the over-release tolerance. The
/// order takes the contract price and discount of the lines (the spot price mode is not wired to the order pricing yet), the
/// payment terms and the currency; an agreement whose balance is used up becomes exhausted.
/// </summary>
/// <param name="agreements">The agreement repository.</param>
/// <param name="agreementLines">The agreement line repository.</param>
/// <param name="registrar">The service that numbers and registers a new order.</param>
/// <param name="orderAssembler">The order DTO assembler.</param>
/// <param name="events">The document timeline.</param>
/// <param name="calendar">The calendar of the active tenant.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CallOffBlanketAgreementCommandHandler(
    IRepository<BlanketAgreement> agreements,
    IRepository<BlanketAgreementLine> agreementLines,
    SalesOrderRegistrar registrar,
    SalesOrderAssembler orderAssembler,
    IDocumentEventRecorder events,
    ITenantCalendar calendar,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CallOffBlanketAgreementCommand, SalesOrderDto>
{
    private const int DueDays = 30;

    /// <inheritdoc/>
    public Task<SalesOrderDto> Handle(CallOffBlanketAgreementCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string LineKey(int index, string field) => "lines." + index.ToString(CultureInfo.InvariantCulture) + "." + field;

    private static void AssertReleasable(BlanketAgreement contract, DateOnly today)
    {
        if (!string.Equals(contract.Status, BlanketAgreementStatuses.Active, StringComparison.Ordinal))
        {
            throw RequestValidationException.ForField(SaveBlanketAgreementCommandHandler.StatusField, "The blanket agreement is not active.");
        }

        if (today < contract.ValidFrom || today > contract.ValidTo)
        {
            throw RequestValidationException.ForField(SaveBlanketAgreementCommandHandler.StatusField, "The blanket agreement is not valid today.");
        }
    }

    private static decimal ReleasedQuantity(CallOffLineInput release, decimal netPrice)
    {
        var fromAmount = netPrice > 0m ? BlanketAgreementMath.Truncate((release.Amount ?? 0m) / netPrice) : 0m;
        return release.Quantity is { } quantity ? BlanketAgreementMath.Truncate(quantity) : fromAmount;
    }

    private async Task<SalesOrderDto> HandleCoreAsync(CallOffBlanketAgreementCommand command, CancellationToken cancellationToken)
    {
        var agreement = await agreements.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(BlanketAgreement), command.Id);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        AssertReleasable(agreement, today);

        var stored = await agreementLines.ListAsync(l => l.BlanketAgreementId == agreement.Id, cancellationToken).ConfigureAwait(false);
        var tolerance = BlanketAgreementMath.ToleranceFactor(agreement.OverReleaseTolerancePercent);
        var releaseLines = command.Lines.Value!;
        var inputs = new List<SalesOrderLineInput>(releaseLines.Count);
        var released = 0m;
        for (var index = 0; index < releaseLines.Count; index++)
        {
            var release = releaseLines[index];
            var line = stored.FirstOrDefault(l => l.Id == release.BlanketAgreementLineId)
                ?? throw RequestValidationException.ForField(LineKey(index, "blanket_agreement_line_id"), "The line does not belong to this blanket agreement.");
            var netPrice = line.NetUnitPrice;
            var quantity = ReleasedQuantity(release, netPrice);
            if (quantity <= 0m)
            {
                throw RequestValidationException.ForField(LineKey(index, "quantity"), "The call-off quantity or amount must be positive.");
            }

            var amount = BlanketAgreementMath.Truncate(quantity * netPrice);
            if (string.Equals(agreement.AgreementType, BlanketAgreementTypes.QuantityBased, StringComparison.Ordinal)
                && BlanketAgreementMath.Truncate(line.CalledOffQuantity + quantity) > BlanketAgreementMath.Truncate(line.TargetQuantity * tolerance))
            {
                throw RequestValidationException.ForField(LineKey(index, "quantity"), $"The call-off exceeds the remaining balance of {line.Description}.");
            }

            line.AddCalledOff(quantity, amount);
            agreementLines.Update(line);
            released += amount;
            inputs.Add(new SalesOrderLineInput(line.ProductId, line.Description, quantity, line.UnitPrice, line.TaxRate, line.DiscountPercent, Uom: line.UnitOfMeasure, BlanketAgreementLineId: line.Id));
        }

        if (string.Equals(agreement.AgreementType, BlanketAgreementTypes.ValueBased, StringComparison.Ordinal)
            && BlanketAgreementMath.Truncate(agreement.TotalCalledOffAmount + released) > BlanketAgreementMath.Truncate(agreement.TotalCommittedAmount * tolerance))
        {
            throw RequestValidationException.ForField("lines", $"The call-off exceeds the remaining balance of {agreement.AgreementNumber}.");
        }

        agreement.AddCalledOff(released);
        var order = await registrar.RegisterAsync(
            agreement.ContactId,
            today,
            agreement.CurrencyCode,
            created =>
            {
                created.MarkCallOff(agreement.Id, command.WarehouseId.Value, command.RequestedDeliveryDate.Value);
                created.SetCommercialTerms(priceListId: null, discountPolicyId: null, agreement.PaymentTerms, shippingMethod: null);
                created.SetDueDate(today.AddDays(DueDays));
                created.SetNotes(command.Notes.Value);
            },
            inputs,
            cancellationToken).ConfigureAwait(false);
        if (string.Equals(agreement.Status, BlanketAgreementStatuses.Active, StringComparison.Ordinal) && BlanketAgreementBalance.IsExhausted(agreement, stored))
        {
            agreement.MarkExhausted();
        }

        agreements.Update(agreement);
        await events.RecordAsync(
            DocumentTypes.SalesOrder,
            order.Id,
            "call_off_created",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["blanket_agreement_id"] = agreement.Id, ["released_amount"] = released },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await orderAssembler.AssembleAsync(order, cancellationToken).ConfigureAwait(false);
    }
}

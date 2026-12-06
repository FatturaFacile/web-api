// <copyright file="OverrideDropshipmentVatSchemeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.Dropshipments;

/// <summary>
/// Forces the VAT scheme of a dropshipment chosen by an accountant (Laravel policy "overrideVatScheme"): the flags of the
/// scheme are derived from the countries as if it had been resolved, so reverse charge, annotations and Intrastat stay
/// consistent with it. It is refused once the invoicing is authorized.
/// </summary>
/// <param name="access">The access to the dropshipments.</param>
/// <param name="vat">The VAT context.</param>
/// <param name="dropships">The dropshipments.</param>
/// <param name="journal">The event log of the purchase orders.</param>
/// <param name="context">The clock and the caller.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class OverrideDropshipmentVatSchemeCommandHandler(
    DropshipmentAccess access,
    DropshipVatContext vat,
    IRepository<PurchaseOrderDropship> dropships,
    PurchaseOrderJournal journal,
    FulfilmentContext context,
    IUnitOfWork unitOfWork)
    : IRequestHandler<OverrideDropshipmentVatSchemeCommand, DropshipmentDto>
{
    /// <inheritdoc/>
    public Task<DropshipmentDto> Handle(OverrideDropshipmentVatSchemeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DropshipmentDto> HandleCoreAsync(OverrideDropshipmentVatSchemeCommand request, CancellationToken cancellationToken)
    {
        var dropship = await access.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var order = await access.OrderOfAsync(dropship, cancellationToken).ConfigureAwait(false);
        await access.RequireVatDecisionAsync(cancellationToken).ConfigureAwait(false);
        if (dropship.BillingAuthorized)
        {
            throw ProcurementErrors.RuleViolation("vat_scheme", "The invoicing of this dropshipment is already authorised: the VAT scheme can no longer be changed.");
        }

        var scheme = request.VatScheme!.Trim();
        var reason = request.Reason!.Trim();
        var before = dropship.VatScheme;
        var customer = await vat.CustomerCountryAsync(dropship.SalesOrderId, cancellationToken).ConfigureAwait(false);
        var countries = await vat.ResolveAsync(order, customer, dropship.RecipientCountryCode, cancellationToken).ConfigureAwait(false);
        var forced = DropshipVatSchemeResolver.ForScheme(scheme, countries.BuyerCountry, countries.SupplierCountry, countries.CustomerCountry, countries.DeliveryCountry);
        dropship.ApplyVat(forced, DropshipVatSchemes.SourceManual);
        dropship.RecordVatOverride(reason, context.UserId, context.UtcNow);
        dropships.Update(dropship);
        var payload = new Dictionary<string, object?>(StringComparer.Ordinal) { ["before"] = before, ["vat_scheme"] = scheme, ["reason"] = reason };
        await journal.RecordAsync(order.Id, "dropship_vat_scheme_overridden", payload, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return DropshipmentPresenter.Map(dropship);
    }
}

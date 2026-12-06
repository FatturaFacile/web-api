// <copyright file="RecomputeDropshipmentVatSchemeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.Dropshipments;

/// <summary>
/// Determines the VAT scheme of a dropshipment again from the countries involved, discarding a manual override (Laravel policy "overrideVatScheme").
/// </summary>
/// <param name="access">The access to the dropshipments.</param>
/// <param name="vat">The VAT context.</param>
/// <param name="dropships">The dropshipments.</param>
/// <param name="journal">The event log of the purchase orders.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RecomputeDropshipmentVatSchemeCommandHandler(
    DropshipmentAccess access,
    DropshipVatContext vat,
    IRepository<PurchaseOrderDropship> dropships,
    PurchaseOrderJournal journal,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RecomputeDropshipmentVatSchemeCommand, DropshipmentDto>
{
    /// <inheritdoc/>
    public Task<DropshipmentDto> Handle(RecomputeDropshipmentVatSchemeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DropshipmentDto> HandleCoreAsync(RecomputeDropshipmentVatSchemeCommand request, CancellationToken cancellationToken)
    {
        var dropship = await access.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var order = await access.OrderOfAsync(dropship, cancellationToken).ConfigureAwait(false);
        await access.RequireVatDecisionAsync(cancellationToken).ConfigureAwait(false);
        var customer = await vat.CustomerCountryAsync(dropship.SalesOrderId, cancellationToken).ConfigureAwait(false);
        var before = dropship.VatScheme;
        var resolution = await vat.ResolveAsync(order, customer, dropship.RecipientCountryCode, cancellationToken).ConfigureAwait(false);
        dropship.ApplyVat(resolution, DropshipVatSchemes.SourceAuto);
        dropships.Update(dropship);
        var payload = new Dictionary<string, object?>(StringComparer.Ordinal) { ["before"] = before, ["vat_scheme"] = dropship.VatScheme };
        await journal.RecordAsync(order.Id, "dropship_vat_scheme_recomputed", payload, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return DropshipmentPresenter.Map(dropship);
    }
}

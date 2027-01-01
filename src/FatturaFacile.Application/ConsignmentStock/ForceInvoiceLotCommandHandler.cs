// <copyright file="ForceInvoiceLotCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.ConsignmentStock;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// Handles <see cref="ForceInvoiceLotCommand"/>.
/// </summary>
/// <param name="lots">The lots.</param>
/// <param name="agreements">The agreements.</param>
/// <param name="poster">The poster.</param>
/// <param name="views">The views.</param>
/// <param name="calendar">The calendar.</param>
/// <param name="currentUser">The currentUser.</param>
public sealed class ForceInvoiceLotCommandHandler(
    IRepository<ConsignmentLotPosition> lots,
    IRepository<ConsignmentAgreement> agreements,
    ConsumptionPoster poster,
    ConsignmentViews views,
    ITenantCalendar calendar,
    ICurrentUserService currentUser)
    : IRequestHandler<ForceInvoiceLotCommand, ConsignmentForceInvoiceResultDto>
{
    /// <inheritdoc/>
    public Task<ConsignmentForceInvoiceResultDto> Handle(ForceInvoiceLotCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ConsignmentForceInvoiceResultDto> HandleCoreAsync(ForceInvoiceLotCommand request, CancellationToken cancellationToken)
    {
        var lot = await lots.GetByIdAsync(request.LotId, cancellationToken).ConfigureAwait(false) ?? throw ConsignmentStockErrors.LotNotFound();
        if (!ConsignmentVocabulary.OpenLotStatuses.Contains(lot.Status, StringComparer.Ordinal) || lot.RemainingQuantity <= 0m)
        {
            throw ConsignmentViolations.Rule("LOT_NOT_OPEN");
        }

        var agreement = await agreements.GetByIdAsync(lot.AgreementId, cancellationToken).ConfigureAwait(false)
            ?? throw ConsignmentStockErrors.AgreementNotFound();
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var type = lot.DeadlineDate <= today ? ConsignmentVocabulary.ExpiryAutoInvoice : ConsignmentVocabulary.PeriodicDeclaration;
        var allocation = new LotAllocation(
            lot.Id,
            lot.ProductId,
            lot.RemainingQuantity,
            lot.UnitPrice,
            lot.TaxRate,
            lot.SourceDdtNumber,
            lot.SourceDdtDate,
            lot.BatchOrSerialNumber);
        var declaration = await poster.PostAsync(agreement, [allocation], type, today, notes: null, currentUser.UserId, cancellationToken).ConfigureAwait(false);
        var view = await views.LotsAsync([lot], cancellationToken).ConfigureAwait(false);
        return new ConsignmentForceInvoiceResultDto(declaration.GeneratedDocumentType, declaration.GeneratedDocumentId, view[0]);
    }
}

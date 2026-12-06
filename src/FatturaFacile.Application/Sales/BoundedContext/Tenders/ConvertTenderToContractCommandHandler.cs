// <copyright file="ConvertTenderToContractCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales.BoundedContext;
using MediatR;

namespace FatturaFacile.Application.Sales.BoundedContext.Tenders;

/// <summary>
/// Handles <see cref="ConvertTenderToContractCommand"/> (Laravel "ProcessPublicPrivateTenderHandler::convertTenderToOrder"): opens a
/// framework agreement for one year with the bid amount as ceiling and links it to the tender. A tender that was already converted
/// is returned unchanged.
/// </summary>
/// <param name="tenders">The tender repository.</param>
/// <param name="orders">The order repository.</param>
/// <param name="calendar">The calendar of the tenant.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ConvertTenderToContractCommandHandler(
    IRepository<SbcPublicPrivateTender> tenders,
    IRepository<SbcFrameworkOrder> orders,
    ITenantCalendar calendar,
    ITenantProvider tenants,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<ConvertTenderToContractCommand, SbcPublicPrivateTenderDto>
{
    /// <inheritdoc/>
    public Task<SbcPublicPrivateTenderDto> Handle(ConvertTenderToContractCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SbcPublicPrivateTenderDto> HandleCoreAsync(ConvertTenderToContractCommand command, CancellationToken cancellationToken)
    {
        var tender = await tenders.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(SbcPublicPrivateTender), command.Id);
        if (tender.ConvertedOrderId is null)
        {
            var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
            var order = new SbcFrameworkOrder
            {
                DossierId = tender.DossierId,
                OrderNumber = SbcCodes.From("TND-FA-", tender.Id, 6),
                OrderKind = "framework_agreement",
                Currency = tender.Currency,
                CeilingAmount = tender.BidAmount,
                ReleasedAmount = 0m,
                RemainingCeiling = tender.BidAmount,
                ValidFrom = today,
                ValidTo = today.AddYears(1),
                TotalAmount = tender.BidAmount,
                FulfillmentStatus = "active",
                Lines = SbcJson.ArrayOf(
                [
                    new JsonObject
                    {
                        ["description"] = tender.Title,
                        ["cig_code"] = tender.CigCode,
                        ["cup_code"] = tender.CupCode,
                        ["procurement_framework"] = tender.ProcurementFramework,
                    },
                ]).ToJsonString(),
            };
            order.AssignTenant(tenants.TenantId);
            await orders.AddAsync(order, cancellationToken).ConfigureAwait(false);
            tender.ConvertToContract(order.Id);
            tenders.Update(tender);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return mapper.Map<SbcPublicPrivateTenderDto>(tender);
    }
}

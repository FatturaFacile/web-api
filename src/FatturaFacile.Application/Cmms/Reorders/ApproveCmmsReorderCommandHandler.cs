// <copyright file="ApproveCmmsReorderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Buying.Requisitions;
using FatturaFacile.Application.Cmms.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Cmms;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Cmms.Reorders;

/// <summary>Handles <see cref="ApproveCmmsReorderCommand"/>.</summary>
/// <param name="desk">The reorder desk.</param>
/// <param name="requests">The requests.</param>
/// <param name="spareParts">The spare parts.</param>
/// <param name="products">The catalogue products.</param>
/// <param name="suppliers">The suppliers.</param>
/// <param name="sender">The commands of the purchasing module.</param>
/// <param name="currentUser">The user.</param>
/// <param name="calendar">The company calendar.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class ApproveCmmsReorderCommandHandler(
    CmmsReorderDesk desk,
    IRepository<CmmsReorderRequest> requests,
    IRepository<CmmsSparePart> spareParts,
    IRepository<CatalogProduct> products,
    IRepository<Supplier> suppliers,
    ISender sender,
    ICurrentUserService currentUser,
    ITenantCalendar calendar,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<ApproveCmmsReorderCommand, CmmsReorderRequestDto>
{
    /// <inheritdoc/>
    public Task<CmmsReorderRequestDto> Handle(ApproveCmmsReorderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CmmsReorderRequestDto> HandleCoreAsync(ApproveCmmsReorderCommand command, CancellationToken cancellationToken)
    {
        var request = await desk.RequireAsync(command.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(request.Status, CmmsReorderVocabulary.Pending, StringComparison.Ordinal))
        {
            throw CmmsErrors.ReorderNotPending();
        }

        request.Status = CmmsReorderVocabulary.Approved;
        request.DecidedBy = currentUser.UserId;
        request.DecidedAt = clock.UtcNow;
        requests.Update(request);

        // Saved before the requisition: the status is a concurrency token, so a second approval fails here.
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        if (command.Convert)
        {
            request.PurchaseRequisitionId = await RequisitionAsync(request, cancellationToken).ConfigureAwait(false);
            request.Status = CmmsReorderVocabulary.Converted;
            requests.Update(request);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return await desk.DescribeAsync(request, cancellationToken).ConfigureAwait(false);
    }

    private async Task<Guid> RequisitionAsync(CmmsReorderRequest request, CancellationToken cancellationToken)
    {
        var product = await products.GetByIdAsync(request.ProductId, cancellationToken).ConfigureAwait(false)
            ?? throw CmmsErrors.ProductInvalid("product_id");
        var part = await spareParts.GetByIdAsync(request.SparePartId, cancellationToken).ConfigureAwait(false);
        var supplier = part?.SupplierId;
        if (supplier is { } id && !await suppliers.AnyAsync(x => x.Id == id, cancellationToken).ConfigureAwait(false))
        {
            supplier = null;
        }

        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var line = new RequisitionLineInput(
            ItemType: null,
            CatalogItemId: null,
            SupplierCatalogId: null,
            supplier,
            product.Sku + " " + product.Name,
            request.Quantity,
            UnitOfMeasure: "PCE",
            product.CostPrice,
            CostCenterId: null,
            ProjectId: null);
        var requisition = await sender.Send(
            new SaveRequisitionCommand
            {
                Title = new Optional<string?>("CMMS " + request.Number),
                Urgency = new Optional<string?>("high"),
                RequestedDeliveryDate = new Optional<DateOnly?>(today.AddDays(Math.Max(1, part?.LeadTimeDays ?? 0))),
                Notes = new Optional<string?>("CMMS reorder request " + request.Number),
                Lines = new Optional<IReadOnlyList<RequisitionLineInput>?>([line]),
            },
            cancellationToken).ConfigureAwait(false);
        return requisition.Id;
    }
}

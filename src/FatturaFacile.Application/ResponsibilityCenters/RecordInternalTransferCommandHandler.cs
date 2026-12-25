// <copyright file="RecordInternalTransferCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ResponsibilityCenters;
using MediatR;

namespace FatturaFacile.Application.ResponsibilityCenters;

/// <summary>Handles <see cref="RecordInternalTransferCommand"/>.</summary>
/// <param name="centers">The centers.</param>
/// <param name="transfers">The transfers.</param>
/// <param name="views">The transfer views.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RecordInternalTransferCommandHandler(
    IRepository<ResponsibilityCenter> centers,
    IRepository<InternalTransfer> transfers,
    InternalTransferViews views,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RecordInternalTransferCommand, InternalTransferDto>
{
    /// <inheritdoc/>
    public Task<InternalTransferDto> Handle(RecordInternalTransferCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InternalTransferDto> HandleCoreAsync(RecordInternalTransferCommand request, CancellationToken cancellationToken)
    {
        if (request.FromCenterId == request.ToCenterId)
        {
            throw ResponsibilityCenterErrors.SameCenter();
        }

        var supplier = await centers.GetByIdAsync(request.FromCenterId!.Value, cancellationToken).ConfigureAwait(false)
            ?? throw ResponsibilityCenterErrors.UnknownTransferCenter();
        var receiver = await centers.GetByIdAsync(request.ToCenterId!.Value, cancellationToken).ConfigureAwait(false)
            ?? throw ResponsibilityCenterErrors.UnknownTransferCenter();
        var rule = request.PricingRule ?? supplier.InternalTransferPricingRule;
        var markup = string.Equals(rule, ResponsibilityCenterVocabulary.CostPlus, StringComparison.Ordinal)
            ? request.MarkupPct ?? supplier.InternalMarkupPct
            : 0m;
        var quantity = request.Quantity ?? 1m;
        var (standard, amount) = TransferPricer.Price(rule, quantity, request.UnitCost!.Value, markup, request.TransferPrice);
        var transfer = new InternalTransfer
        {
            FromCenterId = supplier.Id,
            ToCenterId = receiver.Id,
            TransferDate = request.TransferDate!.Value,
            Description = request.Description!.Trim(),
            Quantity = quantity,
            UnitCost = request.UnitCost.Value,
            PricingRule = rule,
            MarkupPct = markup,
            StandardCostAmount = standard,
            Amount = amount,
            Currency = supplier.Currency,
            Reference = request.Reference,
        };
        await transfers.AddAsync(transfer, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var rows = await views.ViewAsync([transfer], cancellationToken).ConfigureAwait(false);
        return rows[0];
    }
}

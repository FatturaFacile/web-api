// <copyright file="ReverseImpairmentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AssetManagement.Books;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AssetManagement.Lifecycle;

/// <summary>
/// Handles <see cref="ReverseImpairmentCommand"/> (Laravel "AssetLifecycleService::reverseImpairment"): the carrying amount rises up to the new
/// recoverable amount, never above what the asset lost, and the reversal is posted.
/// </summary>
/// <param name="assets">The assets.</param>
/// <param name="valuations">The valuations.</param>
/// <param name="books">The book keeper.</param>
/// <param name="poster">The ledger poster.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ReverseImpairmentCommandHandler(
    IRepository<ManagedAsset> assets,
    IRepository<AssetValuation> valuations,
    AssetBookKeeper books,
    AssetLedgerPoster poster,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<ReverseImpairmentCommand, AssetValuationDto>
{
    /// <inheritdoc/>
    public Task<AssetValuationDto> Handle(ReverseImpairmentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AssetValuationDto> HandleCoreAsync(ReverseImpairmentCommand request, CancellationToken cancellationToken)
    {
        var asset = await assets.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw AssetManagementErrors.AssetNotFound();
        AssetGuards.EnsureUnlocked(asset);
        AssetGuards.EnsureOpen(asset);
        if (asset.ImpairmentLossTotal <= 0m)
        {
            throw AssetManagementErrors.NoImpairmentToReverse(asset.AssetNumber);
        }

        var now = clock.UtcNow;
        var recoverable = AssetFormat.Round2(request.RecoverableAmount.Value!.Value);
        var carryingBefore = AssetFormat.Round2(asset.CarryingAmount);
        var reversal = AssetFormat.Round2(Math.Min(asset.ImpairmentLossTotal, Math.Max(0m, recoverable - carryingBefore)));
        if (reversal <= 0m)
        {
            throw AssetManagementErrors.RecoverableNotAboveCarrying();
        }

        var date = DateOnly.FromDateTime(now);
        var carryingAfter = AssetFormat.Round2(carryingBefore + reversal);
        var remainingImpairment = AssetFormat.Round2(asset.ImpairmentLossTotal - reversal);
        var valuation = new AssetValuation
        {
            AssetId = asset.Id,
            ValuationNumber = AssetNumbering.Dated("IRV", now),
            ValuationType = "impairment_reversal",
            ValuationDate = date,
            CarryingAmountBefore = carryingBefore,
            FairValue = recoverable,
            ValueInUse = recoverable,
            RecoverableAmount = recoverable,
            AdjustmentAmount = reversal,
            RevaluationReserveDelta = 0m,
            ImpairmentLossAmount = 0m,
            CarryingAmountAfter = carryingAfter,
            Status = "approved",
            Reason = request.Reason.Value ?? "Impairment reversal",
        };
        AssetBookKeeper.RebaseOnRemainingLife(asset, carryingAfter, date);
        asset.Status = remainingImpairment > 0m ? AssetStatuses.Impaired : AssetStatuses.InService;
        asset.CarryingAmount = carryingAfter;
        asset.ImpairmentLossTotal = remainingImpairment;
        asset.IsFullyDepreciated = false;
        await valuations.AddAsync(valuation, cancellationToken).ConfigureAwait(false);
        assets.Update(asset);
        _ = await books.BookForAsync(asset, AssetLedgers.Statutory, persist: true, cancellationToken).ConfigureAwait(false);
        _ = await poster.PostImpairmentReversalAsync(valuation, asset, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<AssetValuationDto>(valuation);
    }
}

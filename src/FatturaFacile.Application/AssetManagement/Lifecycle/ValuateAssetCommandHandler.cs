// <copyright file="ValuateAssetCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AssetManagement.Books;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AssetManagement.Lifecycle;

/// <summary>
/// Handles <see cref="ValuateAssetCommand"/> (Laravel "AssetLifecycleService::valuateAsset" and "performValuation"): the valuation is applied
/// on the statutory values, the new carrying amount is depreciated over the remaining life and the entry is posted. The approval workflows
/// are not ported, so every valuation is applied at once.
/// </summary>
/// <param name="assets">The assets.</param>
/// <param name="valuations">The valuations.</param>
/// <param name="books">The book keeper.</param>
/// <param name="poster">The ledger poster.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ValuateAssetCommandHandler(
    IRepository<ManagedAsset> assets,
    IRepository<AssetValuation> valuations,
    AssetBookKeeper books,
    AssetLedgerPoster poster,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<ValuateAssetCommand, AssetValuationDto>
{
    /// <inheritdoc/>
    public Task<AssetValuationDto> Handle(ValuateAssetCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AssetValuationDto> HandleCoreAsync(ValuateAssetCommand request, CancellationToken cancellationToken)
    {
        var asset = await assets.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw AssetManagementErrors.AssetNotFound();
        AssetGuards.EnsureUnlocked(asset);
        AssetGuards.EnsureOpen(asset);
        AssetGuards.EnsureCapitalized(asset);
        var now = clock.UtcNow;
        var type = request.ValuationType.Value!;
        var fairValue = AssetFormat.Round2(request.FairValue.Value!.Value);
        var valueInUse = AssetFormat.Round2(request.ValueInUse.Value ?? 0m);
        var recoverable = AssetFormat.Round2(Math.Max(fairValue, valueInUse));
        var figures = ValuationFigures.Compute(asset, type, fairValue, recoverable);
        var impairment = string.Equals(type, "impairment", StringComparison.Ordinal);
        var autoPost = request.AutoPostToGl.Value ?? true;
        var applyToTaxBook = request.ApplyToTaxBook.Value ?? false;
        var valuation = new AssetValuation
        {
            AssetId = asset.Id,
            ValuationNumber = AssetNumbering.Dated("VAL", now),
            ValuationType = type,
            ValuationDate = request.ValuationDate.Value ?? DateOnly.FromDateTime(now),
            CarryingAmountBefore = figures.Before,
            FairValue = fairValue,
            ValueInUse = valueInUse,
            RecoverableAmount = recoverable,
            AdjustmentAmount = figures.Adjustment,
            RevaluationReserveDelta = figures.Reserve,
            ImpairmentLossAmount = impairment ? figures.ProfitLoss : 0m,
            CarryingAmountAfter = figures.After,
            Status = "approved",
            AppraiserName = request.AppraiserName.Value,
            Reason = request.Reason.Value,
            MetadataJson = new JsonObject
            {
                ["auto_post_to_gl"] = autoPost,
                ["apply_to_tax_book"] = applyToTaxBook,
                ["profit_loss_amount"] = AssetFormat.Money(figures.ProfitLoss),
            }.ToJsonString(),
        };
        var impairmentDelta = figures.ProfitLoss;
        if (!impairment && figures.Adjustment > 0m)
        {
            impairmentDelta = -figures.ProfitLoss;
        }

        AssetBookKeeper.RebaseOnRemainingLife(asset, figures.After, valuation.ValuationDate);
        asset.Status = impairment ? AssetStatuses.Impaired : AssetStatuses.Revalued;
        asset.CarryingAmount = figures.After;
        asset.ImpairmentLossTotal = AssetFormat.Round2(Math.Max(0m, asset.ImpairmentLossTotal + impairmentDelta));
        asset.RevaluationSurplusTotal = AssetFormat.Round2(Math.Max(0m, asset.RevaluationSurplusTotal + figures.Reserve));
        asset.IsFullyDepreciated = figures.After <= asset.SalvageValue;
        await valuations.AddAsync(valuation, cancellationToken).ConfigureAwait(false);
        assets.Update(asset);
        _ = await books.BookForAsync(asset, AssetLedgers.Statutory, persist: true, cancellationToken).ConfigureAwait(false);
        if (impairment && applyToTaxBook)
        {
            await books.ApplyImpairmentToTaxBookAsync(asset, figures.ProfitLoss, cancellationToken).ConfigureAwait(false);
        }

        if (autoPost)
        {
            _ = impairment && figures.Reserve == 0m
                ? await poster.PostImpairmentAsync(valuation, asset, cancellationToken).ConfigureAwait(false)
                : await poster.PostRevaluationAsync(valuation, asset, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<AssetValuationDto>(valuation);
    }
}

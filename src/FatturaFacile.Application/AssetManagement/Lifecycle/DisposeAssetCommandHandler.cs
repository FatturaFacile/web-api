// <copyright file="DisposeAssetCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json.Nodes;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AssetManagement.Books;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.AssetManagement.Lifecycle;

/// <summary>
/// Handles <see cref="DisposeAssetCommand"/> (Laravel "AssetLifecycleService::disposeAsset" and "performDisposal"): the disposed share of every
/// book is derecognised with the gain or loss on the statutory values, a total disposal closes the asset and the entry is posted. The
/// approval workflows are not ported, so every disposal is applied at once.
/// </summary>
/// <param name="assets">The assets.</param>
/// <param name="disposals">The disposals.</param>
/// <param name="invoices">The sales invoices.</param>
/// <param name="books">The book keeper.</param>
/// <param name="poster">The ledger poster.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class DisposeAssetCommandHandler(
    IRepository<ManagedAsset> assets,
    IRepository<AssetDisposal> disposals,
    IRepository<Invoice> invoices,
    AssetBookKeeper books,
    AssetLedgerPoster poster,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<DisposeAssetCommand, AssetDisposalDto>
{
    private const decimal Hundred = 100m;
    private const string PendingApproval = "pending_approval";

    /// <inheritdoc/>
    public Task<AssetDisposalDto> Handle(DisposeAssetCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string ClosedStatus(string disposalType) => disposalType switch
    {
        "sale" => AssetStatuses.Sold,
        "retirement" => AssetStatuses.Retired,
        _ => AssetStatuses.Disposed,
    };

    private static string Plain(decimal value) => value.ToString("0.00", CultureInfo.InvariantCulture);

    private static string Metadata(bool autoPost, IReadOnlyDictionary<string, BookShare> shares, IReadOnlyDictionary<string, decimal> gainsLosses)
    {
        var sharesNode = new JsonObject();
        foreach (var (ledger, share) in shares)
        {
            sharesNode[ledger] = new JsonObject
            {
                ["cost"] = Plain(share.Cost),
                ["accumulated_depreciation"] = Plain(share.AccumulatedDepreciation),
                ["net_book_value"] = Plain(share.NetBookValue),
            };
        }

        var gainsNode = new JsonObject();
        foreach (var (ledger, amount) in gainsLosses)
        {
            gainsNode[ledger] = Plain(amount);
        }

        return new JsonObject { ["auto_post_to_gl"] = autoPost, ["book_shares"] = sharesNode, ["book_gains_losses"] = gainsNode }.ToJsonString();
    }

    private static void ShrinkAsset(ManagedAsset asset, decimal remaining, bool isTotal, string type, DateOnly date)
    {
        if (isTotal)
        {
            asset.Status = ClosedStatus(type);
            asset.Condition = "decommissioned";
            asset.RetirementDate = string.Equals(type, "retirement", StringComparison.Ordinal) ? date : asset.RetirementDate;
            asset.DisposalDate = date;
            asset.CarryingAmount = 0m;
            asset.IsDepreciable = false;
            return;
        }

        asset.AcquisitionCost = AssetFormat.Round2(asset.AcquisitionCost * remaining);
        asset.CapitalizedCost = AssetFormat.Round2(asset.CapitalizedCost * remaining);
        asset.SalvageValue = AssetFormat.Round2(asset.SalvageValue * remaining);
        asset.DepreciableBase = AssetFormat.Round2(asset.DepreciableBase * remaining);
        asset.AccumulatedDepreciation = AssetFormat.Round2(asset.AccumulatedDepreciation * remaining);
        asset.CarryingAmount = AssetFormat.Round2(asset.CarryingAmount * remaining);
        asset.ImpairmentLossTotal = AssetFormat.Round2(asset.ImpairmentLossTotal * remaining);
        asset.RevaluationSurplusTotal = AssetFormat.Round2(asset.RevaluationSurplusTotal * remaining);
        asset.TotalExpectedUnits = AssetFormat.Round2(asset.TotalExpectedUnits * remaining);
    }

    private async Task<AssetDisposalDto> HandleCoreAsync(DisposeAssetCommand request, CancellationToken cancellationToken)
    {
        var asset = await assets.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw AssetManagementErrors.AssetNotFound();
        AssetGuards.EnsureUnlocked(asset);
        AssetGuards.EnsureOpen(asset);
        if (await disposals.AnyAsync(d => d.AssetId == asset.Id && d.Status == PendingApproval, cancellationToken).ConfigureAwait(false))
        {
            throw AssetManagementErrors.DisposalPending(asset.AssetNumber);
        }

        Invoice? invoice = null;
        if (request.SalesInvoiceId.Value is { } invoiceId)
        {
            invoice = await invoices.GetByIdAsync(invoiceId, cancellationToken).ConfigureAwait(false) ?? throw AssetManagementErrors.SalesInvoiceNotFound();
        }

        var terms = DisposalTerms.Resolve(request, invoice);
        var now = clock.UtcNow;
        var date = request.DisposalDate.Value ?? DateOnly.FromDateTime(now);
        var type = request.DisposalType.Value!;
        var autoPost = request.AutoPostToGl.Value ?? true;
        var fraction = terms.Percentage / Hundred;
        var isTotal = fraction >= 1m;
        var remaining = 1m - fraction;
        var carrying = AssetFormat.Round2(asset.CarryingAmount * fraction);
        var accumulated = AssetFormat.Round2(asset.AccumulatedDepreciation * fraction);
        var netProceeds = AssetFormat.Round2(terms.Proceeds - terms.Costs);
        var shares = await books.DisposeShareAsync(asset, fraction, cancellationToken).ConfigureAwait(false);
        var fiscalCarrying = shares.TryGetValue(AssetLedgers.Tax, out var taxShare) ? taxShare.NetBookValue : carrying;
        var gainsLosses = shares.ToDictionary(pair => pair.Key, pair => AssetFormat.Round2(netProceeds - pair.Value.NetBookValue), StringComparer.Ordinal);
        var disposal = new AssetDisposal
        {
            AssetId = asset.Id,
            DisposalNumber = AssetNumbering.Dated("DSP", now),
            DisposalType = type,
            DisposalDate = date,
            AssetCostAtDisposal = AssetFormat.Round2(carrying + accumulated),
            AccumulatedDepreciationAtDisposal = accumulated,
            CarryingAmountAtDisposal = carrying,
            ProceedsAmount = terms.Proceeds,
            DisposalCosts = terms.Costs,
            GainLossAmount = AssetFormat.Round2(netProceeds - carrying),
            DisposedPercentage = terms.Percentage,
            IsPartial = terms.Percentage < Hundred,
            BuyerContactId = request.BuyerContactId.Value,
            SalesInvoiceId = request.SalesInvoiceId.Value,
            DisposalDocumentNumber = terms.DocumentNumber,
            FiscalCarryingAmountAtDisposal = AssetFormat.Round2(fiscalCarrying),
            FiscalGainLossAmount = AssetFormat.Round2(netProceeds - fiscalCarrying),
            FiscalGainSpreadYears = request.FiscalGainSpreadYears.Value,
            Status = "completed",
            Reason = request.Reason.Value,
            CompletedAt = now,
            MetadataJson = Metadata(autoPost, shares, gainsLosses),
        };
        ShrinkAsset(asset, remaining, isTotal, type, date);
        await disposals.AddAsync(disposal, cancellationToken).ConfigureAwait(false);
        assets.Update(asset);
        if (autoPost)
        {
            _ = await poster.PostDisposalAsync(disposal, asset, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<AssetDisposalDto>(disposal);
    }
}

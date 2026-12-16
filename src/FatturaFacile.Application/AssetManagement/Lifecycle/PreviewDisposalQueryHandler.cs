// <copyright file="PreviewDisposalQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AssetManagement.Books;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.AssetManagement.Lifecycle;

/// <summary>
/// Handles <see cref="PreviewDisposalQuery"/> (Laravel "AssetLifecycleService::previewDisposal"): the share of the statutory and tax books a
/// disposal would derecognise, the gain or loss of both and the ledger lines it would post. Nothing is written.
/// </summary>
/// <param name="assets">The assets.</param>
/// <param name="categories">The categories.</param>
/// <param name="invoices">The sales invoices.</param>
/// <param name="books">The book keeper.</param>
public sealed class PreviewDisposalQueryHandler(IRepository<ManagedAsset> assets, IRepository<AssetCategory> categories, IRepository<Invoice> invoices, AssetBookKeeper books)
    : IRequestHandler<PreviewDisposalQuery, DisposalPreviewDto>
{
    private const decimal Hundred = 100m;

    /// <inheritdoc/>
    public Task<DisposalPreviewDto> Handle(PreviewDisposalQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string Money(decimal value) => AssetFormat.Money(value);

    private static string CodeOrDefault(string? code, string fallback) => string.IsNullOrWhiteSpace(code) ? fallback : code;

    private static ProposedGlLineDto Line(string code, string side, decimal amount, string text, string number) => new()
    {
        AccountCode = code,
        Side = side,
        Amount = Money(amount),
        Description = $"{text} ({number})",
    };

    private static DisposalBookFiguresDto Figures(decimal cost, decimal accumulated, decimal carrying, decimal gainLoss, decimal? temporaryDifference) => new()
    {
        CostAtDisposal = Money(cost),
        AccumulatedDepreciation = Money(accumulated),
        CarryingAmount = Money(carrying),
        GainLossAmount = Money(gainLoss),
        IsGain = gainLoss > 0m,
        IsLoss = gainLoss < 0m,
        TemporaryDifference = AssetFormat.OptionalMoney(temporaryDifference),
    };

    private async Task<DisposalPreviewDto> HandleCoreAsync(PreviewDisposalQuery request, CancellationToken cancellationToken)
    {
        var asset = await assets.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw AssetManagementErrors.AssetNotFound();
        var invoice = request.SalesInvoiceId.Value is { } invoiceId ? await invoices.GetByIdAsync(invoiceId, cancellationToken).ConfigureAwait(false) : null;
        var terms = DisposalTerms.Resolve(request, invoice);
        var fraction = terms.Percentage / Hundred;
        var netProceeds = AssetFormat.Round2(terms.Proceeds - terms.Costs);
        var civilBook = await books.BookForAsync(asset, AssetLedgers.Statutory, persist: false, cancellationToken).ConfigureAwait(false);
        var taxBook = await books.BookForAsync(asset, AssetLedgers.Tax, persist: false, cancellationToken).ConfigureAwait(false);
        var civilCost = AssetFormat.Round2(civilBook.Cost * fraction);
        var civilAccumulated = AssetFormat.Round2(civilBook.AccumulatedDepreciation * fraction);
        var civilCarrying = AssetFormat.Round2(civilBook.NetBookValue * fraction);
        var civilGainLoss = AssetFormat.Round2(netProceeds - civilCarrying);
        var fiscalCost = AssetFormat.Round2(taxBook.Cost * fraction);
        var fiscalAccumulated = AssetFormat.Round2(taxBook.AccumulatedDepreciation * fraction);
        var fiscalCarrying = AssetFormat.Round2(taxBook.NetBookValue * fraction);
        var fiscalGainLoss = AssetFormat.Round2(netProceeds - fiscalCarrying);
        var category = await categories.GetByIdAsync(asset.CategoryId, cancellationToken).ConfigureAwait(false);
        var accumulatedAccount = CodeOrDefault(category?.GlAccumulatedDepreciationCode, DisposalDefaults.AccumulatedDepreciationCode);
        var proceedsAccount = CodeOrDefault(category?.GlDisposalProceedsCode, DisposalDefaults.ProceedsCode);
        var gainAccount = CodeOrDefault(category?.GlDisposalGainLossCode, DisposalDefaults.GainLossCode);
        var lossAccount = CodeOrDefault(category?.GlDisposalLossCode, gainAccount);
        var assetAccount = CodeOrDefault(category?.GlAssetAccountCode, DisposalDefaults.AssetCode);
        var number = asset.AssetNumber;
        List<ProposedGlLineDto> lines = [];
        if (civilAccumulated > 0m)
        {
            lines.Add(Line(accumulatedAccount, "debit", civilAccumulated, "Dr accumulated depreciation", number));
        }

        if (netProceeds > 0m)
        {
            lines.Add(Line(proceedsAccount, "debit", netProceeds, "Dr disposal proceeds", number));
        }

        if (civilGainLoss < 0m)
        {
            lines.Add(Line(lossAccount, "debit", Math.Abs(civilGainLoss), "Dr loss on disposal", number));
        }

        lines.Add(Line(assetAccount, "credit", civilCarrying + civilAccumulated, "Cr fixed asset", number));
        if (civilGainLoss > 0m)
        {
            lines.Add(Line(gainAccount, "credit", civilGainLoss, "Cr gain on disposal", number));
        }

        return new DisposalPreviewDto
        {
            AssetId = asset.Id,
            AssetNumber = number,
            DisposalType = request.DisposalType.Value ?? string.Empty,
            DisposedPercentage = AssetFormat.Rate(terms.Percentage, 4),
            DisposalDocumentNumber = terms.DocumentNumber,
            ProceedsAmount = Money(terms.Proceeds),
            DisposalCosts = Money(terms.Costs),
            NetProceeds = Money(netProceeds),
            Civil = Figures(civilCost, civilAccumulated, civilCarrying, civilGainLoss, temporaryDifference: null),
            Fiscal = Figures(fiscalCost, fiscalAccumulated, fiscalCarrying, fiscalGainLoss, AssetFormat.Round2(fiscalGainLoss - civilGainLoss)),
            ProposedGlLines = lines,
        };
    }
}

// <copyright file="ConfigureAssetBookCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AssetManagement.Books;

/// <summary>Handles <see cref="ConfigureAssetBookCommand"/> (Laravel "AssetBookService::configureBook").</summary>
/// <param name="assets">The assets.</param>
/// <param name="books">The book keeper.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ConfigureAssetBookCommandHandler(IRepository<ManagedAsset> assets, AssetBookKeeper books, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<ConfigureAssetBookCommand, AssetBookDto>
{
    /// <inheritdoc/>
    public Task<AssetBookDto> Handle(ConfigureAssetBookCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Apply(AssetBook book, ConfigureAssetBookCommand request)
    {
        book.FiscalRegime = request.FiscalRegime.Value ?? book.FiscalRegime;
        book.DepreciationMethod = request.DepreciationMethod.Value ?? book.DepreciationMethod;
        book.ProRataConvention = request.ProRataConvention.Value ?? book.ProRataConvention;
        if (request.RatePercent.HasValue)
        {
            book.RatePercent = request.RatePercent.Value is { } rate ? Math.Round(rate, 4, MidpointRounding.AwayFromZero) : null;
        }

        if (request.UsefulLifeMonths.Value is { } months)
        {
            book.UsefulLifeMonths = Math.Max(1, months);
        }

        if (request.DecliningBalanceFactor.HasValue)
        {
            book.DecliningBalanceFactor = request.DecliningBalanceFactor.Value is { } factor ? Math.Round(factor, 4, MidpointRounding.AwayFromZero) : null;
        }

        book.SwitchToStraightLine = request.SwitchToStraightLine.Value ?? book.SwitchToStraightLine;
        if (request.ImmediateExpensing.Value is { } immediate)
        {
            book.ImmediateExpensing = immediate;
            if (immediate)
            {
                book.DepreciationMethod = "immediate_expensing";
            }
        }

        book.FirstYearHalfRate = request.FirstYearHalfRate.Value ?? book.FirstYearHalfRate;
        if (request.ProMemoriaValue.HasValue)
        {
            book.ProMemoriaValue = request.ProMemoriaValue.Value is { } memoria ? AssetFormat.Round2(memoria) : null;
        }
    }

    private async Task<AssetBookDto> HandleCoreAsync(ConfigureAssetBookCommand request, CancellationToken cancellationToken)
    {
        var asset = await assets.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw AssetManagementErrors.AssetNotFound();
        AssetGuards.EnsureUnlocked(asset);
        var ledger = AssetLedgers.Normalize(request.LedgerType);
        if (!AssetLedgers.All.Contains(ledger, StringComparer.Ordinal))
        {
            throw AssetManagementErrors.UnsupportedLedgerType(request.LedgerType);
        }

        var book = await books.BookForAsync(asset, ledger, persist: true, cancellationToken).ConfigureAwait(false);
        if (request.FiscalRateId.Value is { } rateId && await books.RateAsync(rateId, cancellationToken).ConfigureAwait(false) is { } rate)
        {
            AssetBookKeeper.ApplyFiscalRate(book, rate, request.ImmediateExpensing.Value ?? asset.ImmediateExpensingApplied, request.FiscalRegime.Value);
        }

        Apply(book, request);
        books.Save(book);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<AssetBookDto>(book);
    }
}

// <copyright file="PostDepreciationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Accounting;
using FatturaFacile.Application.Assets;
using FatturaFacile.Application.Common.Interfaces;
using FatturaFacile.Domain.Entities;
using FatturaFacile.Domain.Ledger;
using MediatR;

namespace FatturaFacile.Application.Features.Assets;

/// <summary>
/// Handler for <see cref="PostDepreciationCommand"/>: depreciation expense in debit, accumulated depreciation in credit.
/// </summary>
/// <remarks>
/// Initializes a new instance of the <see cref="PostDepreciationCommandHandler"/> class.
/// </remarks>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="journal">The module journal writer.</param>
public sealed class PostDepreciationCommandHandler(IUnitOfWork unitOfWork, LedgerEntryWriter journal) : IRequestHandler<PostDepreciationCommand, int>
{
    /// <inheritdoc/>
    public Task<int> Handle(PostDepreciationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        return HandleInternalAsync(request.Year, cancellationToken);
    }

    private async Task<int> HandleInternalAsync(int year, CancellationToken cancellationToken)
    {
        var assets = await unitOfWork.Repository<FixedAsset>().FindAsync(static _ => true, cancellationToken).ConfigureAwait(false);
        var postings = await unitOfWork.Repository<FixedAssetDepreciation>().FindAsync(static _ => true, cancellationToken).ConfigureAwait(false);
        var expenseDefault = await journal.AccountAsync(StandardAccount.Depreciation, role: null, cancellationToken).ConfigureAwait(false);
        var accumulatedDefault = await journal.AccountAsync(StandardAccount.AccumulatedDepreciation, role: null, cancellationToken).ConfigureAwait(false);
        var count = 0;

        foreach (var asset in assets)
        {
            var history = postings.Where(p => p.FixedAssetId == asset.Id).ToList();

            if (history.Exists(p => p.Year == year))
            {
                continue;
            }

            var accumulated = history.Where(p => p.Year < year).Sum(static p => p.Amount);
            var amount = DepreciationCalculator.Amount(asset, year, accumulated);

            if (amount <= 0m)
            {
                continue;
            }

            var date = new DateTime(year, 12, 31, 0, 0, 0, DateTimeKind.Unspecified);
            FixedAssetDepreciation depreciation = new() { FixedAssetId = asset.Id, Year = year, Amount = amount, BookValueAfter = asset.AcquisitionCost - accumulated - amount };

            // The posting is keyed by the yearly depreciation row: an asset books one entry per year, not one for ever.
            var entry = await journal.PostAsync(
                new LedgerEntryRequest(JournalTypes.FixedAssetDepreciationSource, depreciation.Id, date, $"Ammortamento {year.ToString(System.Globalization.CultureInfo.InvariantCulture)} {asset.Code} {asset.Description}", [new LedgerEntryLine(asset.DepreciationAccountId ?? expenseDefault, amount, 0m), new LedgerEntryLine(asset.AccumulatedAccountId ?? accumulatedDefault, 0m, amount)]) { DocumentNumber = asset.Code },
                cancellationToken).ConfigureAwait(false);

            depreciation.JournalEntryId = entry.Entry.Id;
            await unitOfWork.Repository<FixedAssetDepreciation>().AddAsync(depreciation, cancellationToken).ConfigureAwait(false);
            count++;
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return count;
    }
}

// <copyright file="ImproveAssetCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AssetManagement.Books;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AssetManagement.Lifecycle;

/// <summary>
/// Handles <see cref="ImproveAssetCommand"/> (Laravel "AssetLifecycleService::recordImprovement"): the amount is added to the cost and to the
/// carrying amount, the new carrying amount is depreciated over the remaining life, every book takes the cost and the improvement is posted.
/// </summary>
/// <param name="assets">The assets.</param>
/// <param name="improvements">The improvements.</param>
/// <param name="books">The book keeper.</param>
/// <param name="poster">The ledger poster.</param>
/// <param name="executor">The query executor.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ImproveAssetCommandHandler(
    IRepository<ManagedAsset> assets,
    IRepository<AssetImprovement> improvements,
    AssetBookKeeper books,
    AssetLedgerPoster poster,
    IQueryExecutor executor,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<ImproveAssetCommand, AssetImprovementDto>
{
    private const int NumberDigits = 5;

    /// <inheritdoc/>
    public Task<AssetImprovementDto> Handle(ImproveAssetCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AssetImprovementDto> HandleCoreAsync(ImproveAssetCommand request, CancellationToken cancellationToken)
    {
        var asset = await assets.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw AssetManagementErrors.AssetNotFound();
        AssetGuards.EnsureOpen(asset);
        AssetGuards.EnsureCapitalized(asset);
        AssetGuards.EnsureUnlocked(asset);
        var amount = AssetFormat.Round2(request.Amount.Value!.Value);
        var date = request.ImprovementDate.Value ?? DateOnly.FromDateTime(clock.UtcNow);
        var extendsMonths = Math.Max(0, request.ExtendsUsefulLifeMonths.Value ?? 0);
        var affectsTaxBook = request.AffectsTaxBook.Value ?? true;
        var autoPost = request.AutoPostToGl.Value ?? true;
        var improvement = new AssetImprovement
        {
            AssetId = asset.Id,
            ImprovementNumber = await NextNumberAsync(cancellationToken).ConfigureAwait(false),
            ImprovementDate = date,
            Amount = amount,
            Description = request.Description.Value!,
            SupplierId = request.SupplierId.Value,
            PurchaseInvoiceId = request.PurchaseInvoiceId.Value,
            PurchaseInvoiceNumber = request.PurchaseInvoiceNumber.Value,
            ExtendsUsefulLifeMonths = extendsMonths,
            AffectsTaxBook = affectsTaxBook,
            Status = "completed",
            MetadataJson = AssetMetadata.Set(json: null, "auto_post_to_gl", autoPost),
        };
        if (extendsMonths > 0)
        {
            asset.UsefulLifeMonths += extendsMonths;
        }

        var carrying = AssetFormat.Round2(asset.CarryingAmount + amount);
        AssetBookKeeper.RebaseOnRemainingLife(asset, carrying, date);
        asset.CapitalizedCost = AssetFormat.Round2(asset.CapitalizedCost + amount);
        asset.CarryingAmount = carrying;
        asset.IsFullyDepreciated = false;
        await improvements.AddAsync(improvement, cancellationToken).ConfigureAwait(false);
        assets.Update(asset);
        await books.AddCostAsync(asset, amount, affectsTaxBook, extendsMonths, cancellationToken).ConfigureAwait(false);
        if (autoPost)
        {
            _ = await poster.PostImprovementAsync(improvement, asset, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<AssetImprovementDto>(improvement);
    }

    private async Task<string> NextNumberAsync(CancellationToken cancellationToken)
    {
        var prefix = "IMP-" + clock.UtcNow.Year.ToString(CultureInfo.InvariantCulture) + "-";
        var existing = await executor.ToListAsync(improvements.Query().Where(i => i.ImprovementNumber.StartsWith(prefix)).Select(i => i.ImprovementNumber), cancellationToken).ConfigureAwait(false);
        var highest = 0;
        foreach (var code in existing)
        {
            if (int.TryParse(code.AsSpan(prefix.Length), NumberStyles.None, CultureInfo.InvariantCulture, out var value) && value > highest)
            {
                highest = value;
            }
        }

        return prefix + (highest + 1).ToString("D" + NumberDigits.ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
    }
}

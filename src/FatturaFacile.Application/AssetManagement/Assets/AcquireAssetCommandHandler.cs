// <copyright file="AcquireAssetCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Application.AssetManagement.Custody;
using FatturaFacile.Application.AssetManagement.Lifecycle;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AssetManagement.Assets;

/// <summary>
/// Handles <see cref="AcquireAssetCommand"/> (Laravel "FixedAssetController::acquire" and
/// "AssetLifecycleService::registerFromPurchaseDocument"): registers the asset with the cost of the line. With "capitalize" the asset is
/// capitalized in the same transaction (books opened and the capitalization posted unless "auto_post_to_gl" is false); otherwise nothing is
/// posted.
/// </summary>
/// <param name="assets">The assets.</param>
/// <param name="categories">The categories.</param>
/// <param name="source">The purchase document reader.</param>
/// <param name="capitalizer">The capitalizer.</param>
/// <param name="custody">The custody keeper.</param>
/// <param name="tenantRecords">The tenants.</param>
/// <param name="tenants">The active tenant.</param>
/// <param name="executor">The query executor.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class AcquireAssetCommandHandler(
    IRepository<ManagedAsset> assets,
    IRepository<AssetCategory> categories,
    AssetSourceReader source,
    AssetCapitalizer capitalizer,
    AssetCustodyKeeper custody,
    IRepository<Tenant> tenantRecords,
    ITenantProvider tenants,
    IQueryExecutor executor,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<AcquireAssetCommand, ManagedAssetDto>
{
    private const string DefaultJurisdiction = "IT";
    private const int NameLimit = 250;
    private const int NumberDigits = 5;

    /// <inheritdoc/>
    public Task<ManagedAssetDto> Handle(AcquireAssetCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string Truncate(string text) => text.Length <= NameLimit ? text : text[..NameLimit];

    private async Task<ManagedAssetDto> HandleCoreAsync(AcquireAssetCommand request, CancellationToken cancellationToken)
    {
        var category = await categories.GetByIdAsync(request.CategoryId.Value!.Value, cancellationToken).ConfigureAwait(false) ?? throw AssetManagementErrors.CategoryNotFound();
        var sourceType = request.SourceType.Value!;
        var sourceId = request.SourceId.Value!.Value;
        var origin = await source.ReadAsync(sourceType, sourceId, cancellationToken).ConfigureAwait(false);
        await EnsureNotRegisteredAsync(sourceType, sourceId, cancellationToken).ConfigureAwait(false);

        var asset = new ManagedAsset();
        await FillAsync(asset, request, category, origin, cancellationToken).ConfigureAwait(false);
        await assets.AddAsync(asset, cancellationToken).ConfigureAwait(false);
        if (request.CustodianUserId.Value is { } custodian)
        {
            _ = await custody.AssignAsync(asset, custodian, department: null, persistAsset: false, cancellationToken).ConfigureAwait(false);
        }

        if (request.Capitalize.Value == true)
        {
            var capitalization = new CapitalizationRequest(
                AssetFormat.Round2(origin.Cost),
                asset.SalvageValue,
                request.CapitalizationDate.Value ?? origin.Date,
                request.InServiceDate.Value,
                DepreciationStartDate: null,
                ProRataConvention: null,
                DepreciationMethod: null,
                UsefulLifeYears: null,
                request.AutoPostToGl.Value ?? true);
            await capitalizer.CapitalizeAsync(asset, capitalization, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ManagedAssetDto>(asset);
    }

    private async Task EnsureNotRegisteredAsync(string sourceType, Guid sourceId, CancellationToken cancellationToken)
    {
        var existing = string.Equals(sourceType, AssetSourceTypes.PassiveInvoiceLine, StringComparison.Ordinal)
            ? await assets.ListAsync(a => a.PurchaseInvoiceLineId == sourceId, cancellationToken).ConfigureAwait(false)
            : await assets.ListAsync(a => a.PurchaseOrderItemId == sourceId, cancellationToken).ConfigureAwait(false);
        if (existing.Count > 0)
        {
            throw AssetManagementErrors.SourceAlreadyRegistered(existing[0].AssetNumber);
        }
    }

    private async Task FillAsync(ManagedAsset asset, AcquireAssetCommand request, AssetCategory category, AssetSource origin, CancellationToken cancellationToken)
    {
        var cost = AssetFormat.Round2(origin.Cost);
        var lifeYears = Math.Max(1, request.UsefulLifeYears.Value ?? category.UsefulLifeYears);
        var rate = request.UsefulLifeYears.Value is null && category.StatutoryRatePercent > 0m
            ? AssetFormat.Round2(category.StatutoryRatePercent)
            : AssetFormat.Round2(100m / lifeYears);
        var salvage = request.SalvageValue.Value is > 0m
            ? AssetFormat.Round2(request.SalvageValue.Value.Value)
            : AssetFormat.Round2(cost * category.SalvageValuePercent / 100m);
        if (salvage > cost)
        {
            throw AssetManagementErrors.SalvageExceedsCost();
        }

        var number = await NextNumberAsync(cancellationToken).ConfigureAwait(false);
        asset.CategoryId = category.Id;
        asset.AssetClassId = request.AssetClassId.Value;
        asset.LocationId = request.LocationId.Value;
        asset.CustodianUserId = request.CustodianUserId.Value;
        asset.CostCenterId = request.CostCenterId.Value;
        asset.SupplierId = origin.SupplierId;
        asset.PurchaseOrderId = origin.PurchaseOrderId;
        asset.PurchaseOrderItemId = origin.PurchaseOrderItemId;
        asset.PurchaseInvoiceId = origin.PurchaseInvoiceId;
        asset.PurchaseInvoiceNumber = origin.PurchaseInvoiceNumber;
        asset.PurchaseInvoiceLineId = origin.PurchaseInvoiceLineId;
        asset.CapitalizationAccountId = origin.CostAccountId;
        asset.AssetNumber = number;
        asset.BarcodeTag = "TAG-" + number;
        asset.SerialNumber = request.SerialNumber.Value;
        asset.Name = request.Name.Value ?? Truncate(origin.Description);
        asset.Status = AssetStatuses.Registered;
        asset.Condition = "new";
        asset.AcquisitionType = "purchase";
        asset.AcquisitionDate = origin.Date ?? DateOnly.FromDateTime(clock.UtcNow);
        asset.Currency = origin.Currency;
        asset.AcquisitionCost = cost;
        asset.SalvageValue = salvage;
        asset.DepreciableBase = AssetFormat.Round2(cost - salvage);
        asset.CarryingAmount = cost;
        asset.ReplacementCost = cost;
        asset.DepreciationMethod = category.DepreciationMethod;
        asset.UsefulLifeYears = lifeYears;
        asset.UsefulLifeMonths = lifeYears * 12;
        asset.DepreciationRatePercent = rate;
        asset.IsDepreciable = category.IsDepreciable;
        asset.WarrantyExpiryDate = request.WarrantyExpiryDate.Value;
        asset.FiscalJurisdiction = await JurisdictionAsync(request.FiscalJurisdiction.Value, cancellationToken).ConfigureAwait(false);
        asset.FiscalRateId = request.FiscalRateId.Value;
        asset.FiscalSectorCode = request.FiscalSectorCode.Value;
        asset.IncentiveRegime = request.IncentiveRegime.Value ?? "none";
        asset.IncentiveRatePercent = request.IncentiveRatePercent.Value is { } incentive ? Math.Round(incentive, 4, MidpointRounding.AwayFromZero) : null;
        asset.IncentiveInstallmentYears = request.IncentiveInstallmentYears.Value;
        asset.IncentiveInterconnectionDate = request.IncentiveInterconnectionDate.Value;
        asset.ImmediateExpensingApplied = request.ImmediateExpensingApplied.Value ?? false;
        FiscalIncentives.Apply(asset);
    }

    private async Task<string> JurisdictionAsync(string? requested, CancellationToken cancellationToken)
    {
        var country = requested;
        if (string.IsNullOrEmpty(country) && tenants.TenantId is { } tenantId)
        {
            var tenant = await tenantRecords.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false);
            country = string.IsNullOrWhiteSpace(tenant?.Country) ? DefaultJurisdiction : tenant.Country;
        }

        var upper = (country ?? DefaultJurisdiction).ToUpperInvariant();
        return AssetLookups.Jurisdictions.Contains(upper, StringComparer.Ordinal) ? upper : DefaultJurisdiction;
    }

    private async Task<string> NextNumberAsync(CancellationToken cancellationToken)
    {
        var prefix = "AST-" + clock.UtcNow.Year.ToString(CultureInfo.InvariantCulture) + "-";
        var existing = await executor.ToListAsync(assets.Query().Where(a => a.AssetNumber.StartsWith(prefix)).Select(a => a.AssetNumber), cancellationToken).ConfigureAwait(false);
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

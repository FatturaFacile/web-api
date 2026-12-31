// <copyright file="BondedMrnLotRegistrar.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BondedWarehouses;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// Creates the accounting lot of goods entering a customs warehouse: checks the authorization, MRN and TARIC code, engages the
/// suspended duty and VAT on the guarantee and flags the warehouse management lot. The caller saves.
/// </summary>
/// <param name="lots">The bonded lots.</param>
/// <param name="authorizations">The authorizations.</param>
/// <param name="products">The products.</param>
/// <param name="stockLots">The stock lots.</param>
/// <param name="guarantee">The guarantee service.</param>
public sealed class BondedMrnLotRegistrar(
    IRepository<BondedMrnLot> lots,
    IRepository<CustomsWarehouseAuthorization> authorizations,
    IRepository<CatalogProduct> products,
    IRepository<StockLot> stockLots,
    CguGuaranteeService guarantee)
{
    /// <summary>Registers the entry of goods.</summary>
    /// <param name="input">The validated entry.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The new lot, not yet saved.</returns>
    public Task<BondedMrnLot> RegisterAsync(BondedMrnLotInput input, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(input);
        return RegisterCoreAsync(input, cancellationToken);
    }

    private static void EnsureAccepts(CustomsWarehouseAuthorization authorization, string declaration, DateOnly entryDate)
    {
        if (!authorization.IsUsableOn(entryDate))
        {
            throw BondedWarehouseErrors.AuthorizationInactive(authorization.AuthorizationCode);
        }

        var regime = authorization.RegimeType;
        if (string.Equals(regime, BondedWarehouseVocabulary.VatDepot, StringComparison.Ordinal))
        {
            throw BondedWarehouseErrors.RegimeNotCustomsWarehouse();
        }

        var allowed = declaration switch
        {
            BondedWarehouseVocabulary.Im7 => string.Equals(regime, BondedWarehouseVocabulary.CduPrivate7100, StringComparison.Ordinal),
            BondedWarehouseVocabulary.PassarImport => string.Equals(regime, BondedWarehouseVocabulary.SwissOzl, StringComparison.Ordinal)
                || string.Equals(regime, BondedWarehouseVocabulary.SwissZollfreilager, StringComparison.Ordinal),
            _ => true,
        };
        if (!allowed)
        {
            throw BondedWarehouseErrors.DeclarationTypeNotAllowed(declaration, regime);
        }
    }

    private static BondedMrnLot Build(BondedMrnLotInput input, string mrn, int item, Guid authorizationId)
    {
        var value = input.CustomsStatisticalValue.GetValueOrDefault();
        var dutyRate = input.DutyRatePercent ?? 0m;
        var vatRate = input.VatRatePercent ?? 0m;
        var duty = input.SuspendedDutyAmount ?? Money(value * dutyRate / 100m);
        var vat = input.SuspendedVatAmount ?? Money((value + duty) * vatRate / 100m);
        var quantity = input.InitialQuantity.GetValueOrDefault();
        var net = input.InitialNetWeightKg.GetValueOrDefault();
        var gross = input.InitialGrossWeightKg ?? net;
        var preferential = input.PreferentialOrigin ?? false;
        return new BondedMrnLot
        {
            AuthorizationId = authorizationId,
            MrnNumber = mrn,
            MrnItemNumber = item,
            DeclarationType = input.DeclarationType ?? string.Empty,
            EntryDate = input.EntryDate.GetValueOrDefault(),
            ProductId = input.ProductId.GetValueOrDefault(),
            WmsLotId = input.WmsLotId,
            TaricHsCode = input.TaricHsCode ?? string.Empty,
            CountryOfOrigin = (input.CountryOfOrigin ?? string.Empty).ToUpperInvariant(),
            PreferentialOrigin = preferential,
            PreferentialAgreementCode = preferential ? input.PreferentialAgreementCode : null,
            InitialQuantity = quantity,
            RemainingQuantity = quantity,
            UnitOfMeasure = input.UnitOfMeasure ?? "EA",
            InitialNetWeightKg = net,
            RemainingNetWeightKg = net,
            InitialGrossWeightKg = gross,
            RemainingGrossWeightKg = gross,
            CustomsStatisticalValue = value,
            DutyRatePercent = dutyRate,
            VatRatePercent = vatRate,
            SuspendedDutyAmount = duty,
            SuspendedVatAmount = vat,
            CguEngagedAmount = duty + vat,
        };
    }

    private static decimal Money(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    private async Task<BondedMrnLot> RegisterCoreAsync(BondedMrnLotInput input, CancellationToken cancellationToken)
    {
        var mrn = CustomsCodes.NormalizeMrn(input.MrnNumber ?? string.Empty);
        if (!CustomsCodes.IsValidMrn(mrn))
        {
            throw BondedWarehouseErrors.InvalidMrn();
        }

        var taric = input.TaricHsCode ?? string.Empty;
        if (!CustomsCodes.IsValidTaric(taric))
        {
            throw BondedWarehouseErrors.InvalidTaric();
        }

        var authorization = await authorizations.GetByIdAsync(input.AuthorizationId.GetValueOrDefault(), cancellationToken).ConfigureAwait(false)
            ?? throw BondedWarehouseErrors.UnknownReference("authorization_id");
        var entryDate = input.EntryDate.GetValueOrDefault();
        var declaration = input.DeclarationType ?? string.Empty;
        EnsureAccepts(authorization, declaration, entryDate);

        var productId = input.ProductId.GetValueOrDefault();
        if (!await products.AnyAsync(p => p.Id == productId, cancellationToken).ConfigureAwait(false))
        {
            throw BondedWarehouseErrors.UnknownReference("product_id");
        }

        var stockLot = input.WmsLotId is { } lotId
            ? await stockLots.GetByIdAsync(lotId, cancellationToken).ConfigureAwait(false) ?? throw BondedWarehouseErrors.UnknownReference("wms_lot_id")
            : null;
        var item = input.MrnItemNumber ?? 1;
        if (await lots.AnyAsync(l => l.MrnNumber == mrn && l.MrnItemNumber == item, cancellationToken).ConfigureAwait(false))
        {
            throw BondedWarehouseErrors.MrnAlreadyRegistered(mrn, item);
        }

        var lot = Build(input, mrn, item, authorization.Id);
        await guarantee.EngageAsync(authorization, lot.Id, lot.SuspendedDutyAmount, lot.SuspendedVatAmount, cancellationToken).ConfigureAwait(false);
        await lots.AddAsync(lot, cancellationToken).ConfigureAwait(false);
        stockLot?.SetCustomsStatus(lot.CustomsStatus);
        return lot;
    }
}

// <copyright file="GetTaxEngineDictionaryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.TaxEngine;
using MediatR;

namespace FatturaFacile.Application.TaxEngine;

/// <summary>Handles <see cref="GetTaxEngineDictionaryQuery"/>.</summary>
/// <param name="translator">The translator.</param>
public sealed class GetTaxEngineDictionaryQueryHandler(ITranslator translator) : IRequestHandler<GetTaxEngineDictionaryQuery, TaxEngineDictionaryDto>
{
    /// <summary>Gets the Natura subcodes the engine can resolve.</summary>
    public static IReadOnlyList<string> NaturaCodes { get; } =
        ["N1", "N2.1", "N2.2", "N3.1", "N3.2", "N3.3", "N3.4", "N3.5", "N3.6", "N4", "N5", "N6.1", "N6.2", "N6.3", "N6.4", "N6.5", "N6.6", "N6.7", "N6.8", "N6.9", "N7"];

    /// <summary>Gets the AFC / ESTV form ciphers the engine can resolve.</summary>
    public static IReadOnlyList<string> EstvCodes { get; } = ["200", "220", "221", "230", "301", "302", "303", "311", "312", "313", "341", "342", "343"];

    /// <inheritdoc/>
    public async Task<TaxEngineDictionaryDto> Handle(GetTaxEngineDictionaryQuery request, CancellationToken cancellationToken)
    {
        var locale = TaxDeterminationService.RequestLocale();
        var texts = await translator.GetBundleAsync(locale, "TAXENG", cancellationToken).ConfigureAwait(false);

        IReadOnlyList<TaxCatalogEntryDto> Entries(string family, IEnumerable<string> values) =>
            [.. values.Select(v => new TaxCatalogEntryDto(v, texts.GetValueOrDefault("TAXENG." + family + "." + v) ?? v))];

        var catalogs = new Dictionary<string, IReadOnlyList<TaxCatalogEntryDto>>(StringComparer.Ordinal)
        {
            ["tax_categories"] = Entries("V.tax_category", TaxCategories.All),
            ["buyer_types"] = Entries("V.buyer_type", TaxBuyerTypes.All),
            ["product_groups"] = Entries("V.product_group", TaxProductGroups.All),
            ["regimes"] = Entries("V.regime", TaxRegimes.All),
            ["oss_regime_types"] = Entries("V.oss_regime", OssRegimeTypes.All),
            ["return_statuses"] = Entries("V.return_status", OssReturnStatuses.All),
            ["allocation_methods"] = Entries("V.allocation_method", TaxAllocationMethods.All),
            ["rate_resolutions"] = Entries("V.rate_resolution", TaxRateResolutions.All),
            ["countries"] = Entries("COUNTRY", ["CH", .. EuMemberStates.All, "GB", "US", "NO"]),
            ["natura_codes"] = Entries("NATURA", NaturaCodes),
            ["estv_codes"] = Entries("ESTV", EstvCodes),
            ["scopes"] = Entries("V.scope", ["*", "CH", "IT", "EU", "NON_EU"]),
        };

        return new TaxEngineDictionaryDto(locale.Language, texts, catalogs, EuMemberStates.All);
    }
}

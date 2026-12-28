// <copyright file="OaiMetaDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>The reference data of the screens.</summary>
/// <param name="Countries">All countries.</param>
/// <param name="ConfigurableCountries">The countries with configurations.</param>
/// <param name="Environments">The environments.</param>
/// <param name="CallbackEvents">The callback events per country.</param>
/// <param name="StoreActions">The store actions.</param>
/// <param name="ReceiptQueueWindow">The receipt queue window.</param>
public sealed record OaiMetaDto(
    IReadOnlyList<string> Countries,
    IReadOnlyList<string> ConfigurableCountries,
    IReadOnlyList<string> Environments,
    IReadOnlyDictionary<string, IReadOnlyList<string>> CallbackEvents,
    IReadOnlyList<string> StoreActions,
    OaiQueueWindowDto ReceiptQueueWindow);

// <copyright file="ImportVatCodePackCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.TaxSettlements;

/// <summary>
/// Imports the VAT codes of a country into the tenant, leaving the codes it has already (Laravel "LocalizationPackController@importVatCodePack").
/// </summary>
/// <param name="Country">The ISO country code, in any case.</param>
public sealed record ImportVatCodePackCommand(string Country) : ICommand<VatCodePackImportDto>, ITransactionalRequest;

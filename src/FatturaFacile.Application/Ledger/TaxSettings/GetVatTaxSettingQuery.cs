// <copyright file="GetVatTaxSettingQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.TaxSettings;

/// <summary>
/// Gets the VAT settings of the tenant.
/// </summary>
public sealed record GetVatTaxSettingQuery : IQuery<VatTaxSettingDto>;

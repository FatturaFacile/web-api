// <copyright file="ListVatCodePacksQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.TaxSettlements;

/// <summary>
/// Lists the VAT code packs and how many of their codes the tenant has (Laravel "LocalizationPackController@vatCodePacks").
/// </summary>
public sealed record ListVatCodePacksQuery : IQuery<IReadOnlyList<VatCodePackDto>>;

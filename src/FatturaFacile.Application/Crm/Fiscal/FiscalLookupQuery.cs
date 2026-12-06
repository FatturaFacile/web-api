// <copyright file="FiscalLookupQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Fiscal;

/// <summary>
/// Looks a fiscal identifier up without a contact ("POST /api/v1/crm/fiscal/lookup").
/// </summary>
/// <param name="Country">The country code ("IT" or "CH"), case-insensitive.</param>
/// <param name="VatNumber">The VAT number; required without a UID number.</param>
/// <param name="UidNumber">The UID number; required without a VAT number.</param>
public sealed record FiscalLookupQuery(string? Country, string? VatNumber, string? UidNumber) : IQuery<FiscalLookupResult>;

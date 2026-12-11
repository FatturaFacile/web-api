// <copyright file="CreditLineRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DownPayments.Common;

/// <summary>
/// The net a credit note takes back at one VAT rate of the advance.
/// </summary>
/// <param name="VatRate">The VAT rate in percent.</param>
/// <param name="Net">The net.</param>
public sealed record CreditLineRequest(decimal VatRate, decimal Net);

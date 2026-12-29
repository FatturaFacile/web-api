// <copyright file="InstalmentPaymentLinkDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Payments;

/// <summary>An online payment link.</summary>
/// <param name="Url">Where to pay.</param>
/// <param name="Reference">The reference at the provider.</param>
/// <param name="Amount">The amount.</param>
/// <param name="ExpiresAt">When it expires (UTC).</param>
public sealed record InstalmentPaymentLinkDto(string Url, string Reference, decimal Amount, DateTime? ExpiresAt);

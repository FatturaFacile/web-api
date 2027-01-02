// <copyright file="SelfBillingSdiDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>The SDI state of an Italian document.</summary>
/// <param name="FileName">The file name.</param>
/// <param name="Identifier">The identifier.</param>
/// <param name="Status">The status.</param>
/// <param name="SentAt">The sent at.</param>
/// <param name="OutcomeAt">The outcome at.</param>
/// <param name="Error">The error.</param>
public sealed record SelfBillingSdiDto(string? FileName, string? Identifier, string? Status, DateTime? SentAt, DateTime? OutcomeAt, string? Error);

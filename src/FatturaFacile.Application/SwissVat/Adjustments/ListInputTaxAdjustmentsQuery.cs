// <copyright file="ListInputTaxAdjustmentsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.SwissVat.Adjustments;

/// <summary>
/// Lists the input tax adjustments of the tenant ("GET /api/v1/swiss-vat/adjustments"), newest first.
/// </summary>
/// <param name="Year">The fiscal year to keep, or <see langword="null"/> for every year.</param>
/// <param name="Status">The status to keep ("draft" or "approved"), or <see langword="null"/> for every status.</param>
public sealed record ListInputTaxAdjustmentsQuery(int? Year = null, string? Status = null) : IQuery<IReadOnlyList<SwissVatAdjustmentDto>>;

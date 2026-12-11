// <copyright file="BillResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SubscriptionBilling.Common;

/// <summary>
/// What the billing of a subscription produced.
/// </summary>
/// <param name="Invoices">The periods invoiced.</param>
/// <param name="Error">The error that stopped the billing, or <see langword="null"/>.</param>
public sealed record BillResultDto(IReadOnlyList<InvoiceScheduleDto> Invoices, string? Error);

// <copyright file="BillNowResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.RecurringContracts.Billing;

/// <summary>
/// The invoice an immediate billing generated.
/// </summary>
/// <param name="InvoiceId">The invoice.</param>
/// <param name="InvoiceNumber">The number of the invoice.</param>
/// <param name="TotalGross">The gross total of the invoice, with four decimals.</param>
public sealed record BillNowResultDto(Guid InvoiceId, string InvoiceNumber, string TotalGross);

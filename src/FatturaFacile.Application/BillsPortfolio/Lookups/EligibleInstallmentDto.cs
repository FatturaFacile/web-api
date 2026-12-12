// <copyright file="EligibleInstallmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BillsPortfolio.Lookups;

/// <summary>An open customer invoice installment an effect can cover.</summary>
/// <param name="InstallmentId">The installment.</param>
/// <param name="InvoiceId">The invoice.</param>
/// <param name="InvoiceNumber">The invoice number.</param>
/// <param name="CustomerId">The customer.</param>
/// <param name="Sequence">The position in the schedule.</param>
/// <param name="DueDate">The due date.</param>
/// <param name="Amount">The amount of the installment.</param>
/// <param name="OpenAmount">What is open.</param>
/// <param name="Currency">The currency.</param>
public sealed record EligibleInstallmentDto(
    Guid InstallmentId,
    Guid InvoiceId,
    string InvoiceNumber,
    Guid CustomerId,
    int Sequence,
    DateOnly DueDate,
    decimal Amount,
    decimal OpenAmount,
    string Currency);

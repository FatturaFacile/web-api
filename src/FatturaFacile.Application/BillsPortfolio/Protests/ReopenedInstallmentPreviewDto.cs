// <copyright file="ReopenedInstallmentPreviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BillsPortfolio.Protests;

/// <summary>A covered installment that would open again.</summary>
/// <param name="InstallmentId">The installment.</param>
/// <param name="InvoiceId">The invoice.</param>
/// <param name="Amount">The covered amount.</param>
public sealed record ReopenedInstallmentPreviewDto(Guid? InstallmentId, Guid? InvoiceId, decimal Amount);

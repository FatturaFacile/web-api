// <copyright file="PaymentProposalExclusionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.PaymentProposals;

/// <summary>
/// An invoice that met the criteria of a payment proposal but was left out, and why.
/// </summary>
/// <param name="InvoiceId">The supplier invoice.</param>
/// <param name="InvoiceNumber">The number of the invoice.</param>
/// <param name="Reason">Why the invoice was left out: "supplier_without_iban".</param>
public sealed record PaymentProposalExclusionDto(Guid InvoiceId, string InvoiceNumber, string Reason);

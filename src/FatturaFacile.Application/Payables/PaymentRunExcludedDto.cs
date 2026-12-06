// <copyright file="PaymentRunExcludedDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Payables;

/// <summary>
/// An invoice left out of a payment run, with the reason.
/// </summary>
/// <param name="OpenItemId">The open item.</param>
/// <param name="DocumentNumber">The number of the document.</param>
/// <param name="SupplierId">The supplier.</param>
/// <param name="Reason">Why the invoice was left out.</param>
public sealed record PaymentRunExcludedDto(Guid OpenItemId, string DocumentNumber, Guid SupplierId, string Reason);

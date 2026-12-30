// <copyright file="AssociationFeeLedgerResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Common;

/// <summary>The accounting documents of a fee payment.</summary>
/// <param name="InvoiceId">The sales document.</param>
/// <param name="PaymentId">The collection of the document.</param>
public sealed record AssociationFeeLedgerResult(Guid InvoiceId, Guid PaymentId);

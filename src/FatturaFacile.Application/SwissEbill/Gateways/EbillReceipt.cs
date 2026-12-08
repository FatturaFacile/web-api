// <copyright file="EbillReceipt.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SwissEbill.Gateways;

/// <summary>
/// The answer of the gateway to a submission.
/// </summary>
/// <param name="TransactionId">The transaction identifier.</param>
/// <param name="SubmittedAt">When the gateway accepted it, in UTC.</param>
public sealed record EbillReceipt(string TransactionId, DateTime SubmittedAt);

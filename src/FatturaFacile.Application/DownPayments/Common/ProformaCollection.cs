// <copyright file="ProformaCollection.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DownPayments.Common;

/// <summary>
/// The collection of a pro-forma advance request.
/// </summary>
/// <param name="PaidAt">The day the money came in.</param>
/// <param name="Reference">The reference of the collection; "DPC-" and the request when omitted.</param>
/// <param name="PaymentMethod">The payment method code.</param>
public sealed record ProformaCollection(DateOnly PaidAt, string? Reference, string? PaymentMethod);

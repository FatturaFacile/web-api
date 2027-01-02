// <copyright file="PayReimbursementPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>The body of a reimbursement payment.</summary>
/// <param name="PaidOn">When the money left.</param>
/// <param name="PaymentMethod">Cash or bank.</param>
public sealed record PayReimbursementPayload(DateOnly? PaidOn, string? PaymentMethod);

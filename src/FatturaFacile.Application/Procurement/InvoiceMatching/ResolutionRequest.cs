// <copyright file="ResolutionRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// The reason of a resolution, who takes it and, for a credit note request, the credit expected.
/// </summary>
/// <param name="Reason">The reason given.</param>
/// <param name="ActorId">Who takes the action.</param>
/// <param name="ExpectedCreditAmount">The credit expected from the supplier; the variance of the run when omitted.</param>
public sealed record ResolutionRequest(string? Reason, Guid? ActorId, decimal? ExpectedCreditAmount = null);

// <copyright file="PagoPaFlowAssessment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PagoPa;

/// <summary>What was found when a flow of the settlement was checked.</summary>
/// <param name="Status">Where the flow stands, one of the flow statuses.</param>
/// <param name="DiscrepancyCents">The difference found, in cents.</param>
/// <param name="Notes">What was found wrong.</param>
public sealed record PagoPaFlowAssessment(string Status, long DiscrepancyCents, IReadOnlyList<string> Notes);

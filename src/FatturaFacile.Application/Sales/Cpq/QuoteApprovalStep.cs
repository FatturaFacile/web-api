// <copyright file="QuoteApprovalStep.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// The level of the approval ladder a user is about to decide, with the levels that stay pending after it.
/// </summary>
/// <param name="Current">The lowest pending level the user may decide.</param>
/// <param name="Remaining">The other pending levels, lowest first.</param>
public sealed record QuoteApprovalStep(QuoteApprovalRequest Current, IReadOnlyList<QuoteApprovalRequest> Remaining);

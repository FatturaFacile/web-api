// <copyright file="CollectionActivitySnapshot.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CreditManagement.Dashboard;

/// <summary>What the collection side of the credit management adds to the credit dashboard.</summary>
/// <param name="Cases">The open collection cases.</param>
/// <param name="Promises">The pending promises to pay.</param>
/// <param name="Disputes">The open disputes.</param>
/// <param name="Insurance">The credit insurance in force.</param>
public sealed record CollectionActivitySnapshot(
    CreditDashboardCasesDto Cases,
    CreditDashboardPromisesDto Promises,
    CreditDashboardDisputesDto Disputes,
    CreditDashboardInsuranceDto Insurance);

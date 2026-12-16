// <copyright file="GetCreditDashboardQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CreditManagement.Dashboard;

/// <summary>Gets the credit dashboard today.</summary>
public sealed record GetCreditDashboardQuery : IQuery<CreditDashboardDto>;

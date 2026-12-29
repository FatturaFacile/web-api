// <copyright file="GetBillingOverviewQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Tools.Billing;

/// <summary>Lists the saved invoices or quotes of the current user.</summary>
/// <param name="Tool">The tool: invoice or quote.</param>
public sealed record GetBillingOverviewQuery(string Tool) : IRequest<BillingOverviewDto>;

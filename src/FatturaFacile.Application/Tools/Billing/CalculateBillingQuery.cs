// <copyright file="CalculateBillingQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Tools.Billing;

/// <summary>Calculates and checks an invoice or quote; nothing is stored.</summary>
/// <param name="Tool">The tool: invoice or quote.</param>
/// <param name="Input">What was entered.</param>
public sealed record CalculateBillingQuery(string Tool, BillingInput Input) : IRequest<BillingDto>;

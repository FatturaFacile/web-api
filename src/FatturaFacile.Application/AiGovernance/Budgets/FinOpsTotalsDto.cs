// <copyright file="FinOpsTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiGovernance.Budgets;

/// <summary>
/// The consumption of a billing period.
/// </summary>
/// <param name="Tokens">The input and output tokens.</param>
/// <param name="InputTokens">The input tokens.</param>
/// <param name="OutputTokens">The output tokens.</param>
/// <param name="Cost">The estimated cost in the currency of the company.</param>
/// <param name="Requests">The model calls.</param>
public sealed record FinOpsTotalsDto(long Tokens, long InputTokens, long OutputTokens, decimal Cost, int Requests);

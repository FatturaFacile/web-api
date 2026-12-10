// <copyright file="FinOpsBucketDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiGovernance.Budgets;

/// <summary>
/// The consumption of one feature, department, user or model.
/// </summary>
/// <param name="Key">The feature, department, user or model; null for the calls that have none.</param>
/// <param name="Tokens">The tokens.</param>
/// <param name="Cost">The estimated cost in the currency of the company.</param>
/// <param name="Requests">The model calls.</param>
/// <param name="UserName">The name of the user, for the user breakdown.</param>
public sealed record FinOpsBucketDto(string? Key, long Tokens, decimal Cost, int Requests, string? UserName = null);

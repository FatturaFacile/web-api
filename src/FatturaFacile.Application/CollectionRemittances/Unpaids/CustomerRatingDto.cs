// <copyright file="CustomerRatingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollectionRemittances.Unpaids;

/// <summary>The collection rating of a customer.</summary>
/// <param name="Score">The score.</param>
/// <param name="UnpaidCount">The number of unpaid returns.</param>
/// <param name="RiskStatus">The risk status.</param>
public sealed record CustomerRatingDto(int Score, int UnpaidCount, string RiskStatus);

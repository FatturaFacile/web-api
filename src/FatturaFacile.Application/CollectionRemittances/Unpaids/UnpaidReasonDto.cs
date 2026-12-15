// <copyright file="UnpaidReasonDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollectionRemittances.Unpaids;

/// <summary>The returns of a reason.</summary>
/// <param name="ReasonCode">The ISO reason.</param>
/// <param name="Count">The number of returns.</param>
/// <param name="Amount">Their total.</param>
public sealed record UnpaidReasonDto(string ReasonCode, int Count, decimal Amount);

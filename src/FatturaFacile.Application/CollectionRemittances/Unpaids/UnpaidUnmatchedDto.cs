// <copyright file="UnpaidUnmatchedDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollectionRemittances.Unpaids;

/// <summary>A return that cannot be processed.</summary>
/// <param name="EndToEndId">The reference.</param>
/// <param name="Reason">Why: item_not_found, already_processed, already_settled or pro_soluto_no_recourse.</param>
public sealed record UnpaidUnmatchedDto(string EndToEndId, string Reason);

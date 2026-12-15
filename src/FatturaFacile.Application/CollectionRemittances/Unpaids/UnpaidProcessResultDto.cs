// <copyright file="UnpaidProcessResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollectionRemittances.Unpaids;

/// <summary>The result of processing returns.</summary>
/// <param name="Preview">Whether nothing was written.</param>
/// <param name="Matched">The matched returns.</param>
/// <param name="Unmatched">The returns left aside.</param>
/// <param name="Processed">The registered returns.</param>
public sealed record UnpaidProcessResultDto(bool Preview, IReadOnlyList<UnpaidMatchDto> Matched, IReadOnlyList<UnpaidUnmatchedDto> Unmatched, IReadOnlyList<UnpaidReturnDto> Processed);

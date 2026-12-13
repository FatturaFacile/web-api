// <copyright file="SddNoticeRunDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.SddCollections;

/// <summary>The outcome of a notice run.</summary>
/// <param name="Sent">The notices given.</param>
/// <param name="Failed">The notices that could not be delivered.</param>
/// <param name="TooLate">The debits whose notice period can no longer be respected.</param>
public sealed record SddNoticeRunDto(int Sent, int Failed, int TooLate);

// <copyright file="LetteringDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Letterings;

/// <summary>
/// A lettering as the list returns it: the code and the lines it groups (Laravel "JournalLetteringService::list").
/// </summary>
/// <param name="LetteringCode">The code.</param>
/// <param name="LetteredOn">The date of the lettering.</param>
/// <param name="AccountId">The account of the lines.</param>
/// <param name="LineIds">The lettered lines.</param>
public sealed record LetteringDto(string LetteringCode, string LetteredOn, Guid AccountId, IReadOnlyList<Guid> LineIds);

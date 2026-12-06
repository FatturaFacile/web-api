// <copyright file="LetterJournalLinesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Letterings;

/// <summary>
/// Letters ledger lines that cancel out (Laravel "JournalLetteringController@store").
/// </summary>
public sealed record LetterJournalLinesCommand : ICommand<LetteringResultDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the lines to letter, as UUIDs: two to 200, all different.
    /// </summary>
    public IReadOnlyList<string>? JournalLineIds { get; init; }

    /// <summary>
    /// Gets the date of the lettering; today in the tenant time zone when empty.
    /// </summary>
    public DateOnly? LetteredOn { get; init; }
}

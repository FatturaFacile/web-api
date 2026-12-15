// <copyright file="ProcessUnpaidReturnsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CollectionRemittances.Unpaids;

/// <summary>Processes a return file of the bank or unpaids typed by hand; a preview only lists the matches.</summary>
public sealed record ProcessUnpaidReturnsCommand : ICommand<UnpaidProcessResultDto>, ITransactionalRequest
{
    /// <summary>Gets a value indicating whether only the matches are wanted.</summary>
    public bool Preview { get; init; }

    /// <summary>Gets the format of the file: cbi, lsv, camt054 or pain002.</summary>
    public string? Format { get; init; }

    /// <summary>Gets the text of the file.</summary>
    public string? Content { get; init; }

    /// <summary>Gets the unpaids typed by hand.</summary>
    public IReadOnlyList<UnpaidEntry> Entries { get; init; } = [];

    /// <summary>Gets the day of the returns that carry none.</summary>
    public DateOnly? ReturnDate { get; init; }

    /// <summary>Gets the bank charges of the returns that carry none.</summary>
    public decimal DefaultBankCharges { get; init; }

    /// <summary>Gets the expenses to charge again when an unpaid states none.</summary>
    public decimal DefaultPenaltyRebill { get; init; }
}

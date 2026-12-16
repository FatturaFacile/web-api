// <copyright file="SddReturnErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Treasury.SddReturns;

/// <summary>The refusals of the returned direct debits.</summary>
public static class SddReturnErrors
{
    /// <summary>The code of an unknown debit.</summary>
    public const string ItemNotFoundCode = "treasury_sdd_item_not_found";

    /// <summary>The code of a debit that came back already.</summary>
    public const string ItemReturnedCode = "treasury_sdd_item_returned";

    /// <summary>The code of a file that is not a pain.002 report.</summary>
    public const string FileInvalidCode = "treasury_sdd_return_file_invalid";

    /// <summary>Unknown debit.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException ItemNotFound() => new(ItemNotFoundCode, "The direct debit does not exist.", parameters: null);

    /// <summary>The debit came back already.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException ItemReturned() => new(ItemReturnedCode, "collection_item_id", "The debit has already been returned.");

    /// <summary>The file is not a pain.002 report.</summary>
    /// <param name="reason">Why.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException FileInvalid(string reason) => new(FileInvalidCode, "file", reason);
}

// <copyright file="LetteringPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Ledger.Letterings;
using FluentValidation;

namespace FatturaFacile.Api.Ledger;

/// <summary>
/// Reads the requests of the lettering of journal lines (Laravel "JournalLetteringController").
/// </summary>
public static class LetteringPayload
{
    /// <summary>
    /// Reads the body of a lettering request ("journal_line_ids", "lettered_on") and validates it.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<LetterJournalLinesCommand> ReadAsync(JsonElement body, IValidator<LetterJournalLinesCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new LetterJournalLinesCommand
        {
            JournalLineIds = reader.ReadStringList(body, "journal_line_ids").Value,
            LetteredOn = reader.ReadDateOnly(body, "lettered_on").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>
    /// Reads the "account_id" filter of the list.
    /// </summary>
    /// <param name="query">The query string.</param>
    /// <returns>The account, or <see langword="null"/>.</returns>
    /// <exception cref="Application.Exceptions.RequestValidationException">The value is not a UUID.</exception>
    public static Guid? ReadAccountId(IQueryCollection query)
    {
        var reader = new LedgerQueryReader(query);
        var account = reader.ReadGuid("account_id");
        reader.ThrowIfInvalid();
        return account;
    }
}

// <copyright file="StatementSendPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.Receivables.Items;
using FluentValidation;

namespace FatturaFacile.Api.Receivables;

/// <summary>
/// The body of the statement send endpoint: from, to, recipient and locale.
/// </summary>
public sealed class StatementSendPayload
{
    private readonly JsonFieldReader _reader;
    private readonly SendCustomerStatementCommand _template;

    private StatementSendPayload(JsonFieldReader reader, SendCustomerStatementCommand template)
    {
        _reader = reader;
        _template = template;
    }

    /// <summary>
    /// Reads the body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static StatementSendPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var template = new SendCustomerStatementCommand(Guid.Empty)
        {
            From = reader.ReadDateOnly(body, "from"),
            To = reader.ReadDateOnly(body, "to"),
            Recipient = reader.ReadString(body, "recipient"),
            Locale = reader.ReadString(body, "locale"),
        };
        return new StatementSendPayload(reader, template);
    }

    /// <summary>
    /// Builds the command once the types and the rules are checked.
    /// </summary>
    /// <param name="customerId">The customer of the route.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<SendCustomerStatementCommand> EnsureTypesAsync(Guid customerId, IValidator<SendCustomerStatementCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_template with { CustomerId = customerId }, validator, cancellationToken);
}

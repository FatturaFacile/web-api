// <copyright file="InvoiceUpdatePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.Invoices;
using FluentValidation;

namespace FatturaFacile.Api.Sales;

/// <summary>
/// The fields of an invoice update request body (notes, print language and due date), read with partial-update semantics.
/// </summary>
public sealed class InvoiceUpdatePayload
{
    private readonly JsonFieldReader _reader;
    private readonly UpdateInvoiceCommand _template;

    private InvoiceUpdatePayload(JsonFieldReader reader, UpdateInvoiceCommand template)
    {
        _reader = reader;
        _template = template;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static InvoiceUpdatePayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var template = new UpdateInvoiceCommand(Guid.Empty)
        {
            Notes = reader.ReadString(body, "notes"),
            Locale = reader.ReadString(body, "locale"),
            DueDate = reader.ReadDateOnly(body, "due_date"),
        };
        return new InvoiceUpdatePayload(reader, template);
    }

    /// <summary>
    /// Fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="command">The command built from this payload.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<UpdateInvoiceCommand> EnsureTypesAsync(UpdateInvoiceCommand command, IValidator<UpdateInvoiceCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(command, validator, cancellationToken);

    /// <summary>
    /// Builds the update command.
    /// </summary>
    /// <param name="id">The invoice to update.</param>
    /// <returns>The command.</returns>
    public UpdateInvoiceCommand ToCommand(Guid id) => _template with { Id = id };
}

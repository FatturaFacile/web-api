// <copyright file="SalesReturnRejectionPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.Returns;
using FluentValidation;

namespace FatturaFacile.Api.Sales;

/// <summary>
/// The fields of a return rejection request body.
/// </summary>
public sealed class SalesReturnRejectionPayload
{
    private readonly JsonFieldReader _reader;
    private readonly RejectSalesReturnCommand _template;

    private SalesReturnRejectionPayload(JsonFieldReader reader, RejectSalesReturnCommand template)
    {
        _reader = reader;
        _template = template;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static SalesReturnRejectionPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        return new SalesReturnRejectionPayload(reader, new RejectSalesReturnCommand(Guid.Empty, reader.ReadString(body, "reason").Value));
    }

    /// <summary>
    /// Fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="command">The command built from this payload.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<RejectSalesReturnCommand> EnsureTypesAsync(RejectSalesReturnCommand command, IValidator<RejectSalesReturnCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(command, validator, cancellationToken);

    /// <summary>
    /// Builds the reject command.
    /// </summary>
    /// <param name="id">The return to refuse.</param>
    /// <returns>The command.</returns>
    public RejectSalesReturnCommand ToCommand(Guid id) => _template with { Id = id };
}

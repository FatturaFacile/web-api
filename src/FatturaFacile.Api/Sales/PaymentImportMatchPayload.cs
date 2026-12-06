// <copyright file="PaymentImportMatchPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.PaymentImports;
using FluentValidation;

namespace FatturaFacile.Api.Sales;

/// <summary>
/// The fields of a manual match request body.
/// </summary>
public sealed class PaymentImportMatchPayload
{
    private readonly JsonFieldReader _reader;
    private readonly MatchPaymentImportLineCommand _template;

    private PaymentImportMatchPayload(JsonFieldReader reader, MatchPaymentImportLineCommand template)
    {
        _reader = reader;
        _template = template;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static PaymentImportMatchPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var template = new MatchPaymentImportLineCommand(Guid.Empty, Guid.Empty) { InvoiceId = reader.ReadGuid(body, "invoice_id") };
        return new PaymentImportMatchPayload(reader, template);
    }

    /// <summary>
    /// Fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="command">The command built from this payload.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<MatchPaymentImportLineCommand> EnsureTypesAsync(MatchPaymentImportLineCommand command, IValidator<MatchPaymentImportLineCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(command, validator, cancellationToken);

    /// <summary>
    /// Builds the match command.
    /// </summary>
    /// <param name="importId">The import.</param>
    /// <param name="lineId">The credit.</param>
    /// <returns>The command.</returns>
    public MatchPaymentImportLineCommand ToCommand(Guid importId, Guid lineId) => _template with { ImportId = importId, LineId = lineId };
}

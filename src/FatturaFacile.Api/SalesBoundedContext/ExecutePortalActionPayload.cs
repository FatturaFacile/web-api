// <copyright file="ExecutePortalActionPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.BoundedContext.PortalTransactions;
using FluentValidation;

namespace FatturaFacile.Api.SalesBoundedContext;

/// <summary>
/// The body of the "POST /api/v1/sales-bounded-context/portal-transactions" request, read field by field so that every type error is reported at once.
/// </summary>
public sealed class ExecutePortalActionPayload
{
    private readonly JsonFieldReader _reader;
    private readonly ExecutePortalActionCommand _command;

    private ExecutePortalActionPayload(JsonFieldReader reader, ExecutePortalActionCommand command)
    {
        _reader = reader;
        _command = command;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static ExecutePortalActionPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var command = new ExecutePortalActionCommand
        {
            DossierId = reader.ReadGuid(body, "dossier_id"),
            DdtInvoiceId = reader.ReadGuid(body, "ddt_invoice_id"),
            TransactionCode = reader.ReadString(body, "transaction_code"),
            TransactionType = reader.ReadString(body, "transaction_type"),
            PaymentProvider = reader.ReadString(body, "payment_provider"),
            Amount = reader.ReadDecimal(body, "amount"),
            Currency = reader.ReadString(body, "currency"),
            SupportSubject = reader.ReadString(body, "support_subject"),
        };
        return new ExecutePortalActionPayload(reader, command);
    }

    /// <summary>
    /// Builds the command and fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<ExecutePortalActionCommand> EnsureTypesAsync(IValidator<ExecutePortalActionCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_command, validator, cancellationToken);
}

// <copyright file="PaymentExportPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Purchases.PaymentFiles;
using FluentValidation;

namespace FatturaFacile.Api.Purchases;

/// <summary>
/// The fields of a payment file export request body.
/// </summary>
public sealed class PaymentExportPayload
{
    private readonly JsonFieldReader _reader;
    private readonly ExportSupplierPaymentFileCommand _template;

    private PaymentExportPayload(JsonFieldReader reader, ExportSupplierPaymentFileCommand template)
    {
        _reader = reader;
        _template = template;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static PaymentExportPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var template = new ExportSupplierPaymentFileCommand(
            reader.ReadStringList(body, "invoice_ids").Value,
            reader.ReadString(body, "format").Value,
            reader.ReadDateOnly(body, "execution_date").Value,
            reader.ReadGuid(body, "bank_account_id").Value);
        return new PaymentExportPayload(reader, template);
    }

    /// <summary>
    /// Fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="command">The command built from this payload.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<ExportSupplierPaymentFileCommand> EnsureTypesAsync(ExportSupplierPaymentFileCommand command, IValidator<ExportSupplierPaymentFileCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(command, validator, cancellationToken);

    /// <summary>
    /// Builds the command.
    /// </summary>
    /// <returns>The command.</returns>
    public ExportSupplierPaymentFileCommand ToCommand() => _template;
}

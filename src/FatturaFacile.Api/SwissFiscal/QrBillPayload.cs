// <copyright file="QrBillPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.SwissFiscal;
using FluentValidation;

namespace FatturaFacile.Api.SwissFiscal;

/// <summary>
/// The fields of a QR-bill request.
/// </summary>
public sealed class QrBillPayload
{
    private readonly JsonFieldReader _reader;

    private QrBillPayload(JsonFieldReader reader, GenerateQrBillCommand command)
    {
        _reader = reader;
        Command = command;
    }

    /// <summary>
    /// Gets the command read from the body.
    /// </summary>
    public GenerateQrBillCommand Command { get; }

    /// <summary>
    /// Reads the payload from a JSON body. The amount may be sent as a number or as a text.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static QrBillPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var command = new GenerateQrBillCommand
        {
            Iban = reader.ReadString(body, "iban").Value,
            Currency = reader.ReadString(body, "currency").Value,
            Amount = Amount(reader, body),
            ReferenceType = reader.ReadString(body, "reference_type").Value,
            Reference = reader.ReadString(body, "reference").Value,
            Message = reader.ReadString(body, "message").Value,
            BillInformation = reader.ReadString(body, "bill_information").Value,
            Language = reader.ReadString(body, "language").Value,
            Format = reader.ReadString(body, "format").Value,
            Creditor = Party(reader, body, "creditor"),
            Debtor = Party(reader, body, "debtor"),
        };
        return new QrBillPayload(reader, command);
    }

    /// <summary>
    /// Fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<GenerateQrBillCommand> EnsureTypesAsync(IValidator<GenerateQrBillCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(Command, validator, cancellationToken);

    private static string? Amount(JsonFieldReader reader, JsonElement body) =>
        body.ValueKind == JsonValueKind.Object && body.TryGetProperty("amount", out var amount) && amount.ValueKind == JsonValueKind.Number
            ? amount.GetRawText()
            : reader.ReadString(body, "amount").Value;

    private static QrBillParty? Party(JsonFieldReader reader, JsonElement body, string name)
    {
        if (reader.ReadObject(body, name).Value is null)
        {
            return null;
        }

        var party = body.GetProperty(name);
        string? Field(string key) => reader.ReadString(party, key, $"{name}.{key}").Value;
        return new QrBillParty(Field("name"), Field("street"), Field("building_number"), Field("postal_code"), Field("town"), Field("country"));
    }
}

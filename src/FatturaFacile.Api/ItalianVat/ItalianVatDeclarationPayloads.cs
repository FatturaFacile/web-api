// <copyright file="ItalianVatDeclarationPayloads.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.ItalianVat.Deduction;
using FatturaFacile.Application.ItalianVat.Lipe;
using FluentValidation;

namespace FatturaFacile.Api.ItalianVat;

/// <summary>
/// Reads the bodies of the LIPE and pro-rata endpoints; a field of the wrong JSON type is reported with the rule violations.
/// </summary>
public static class ItalianVatDeclarationPayloads
{
    /// <summary>Reads the quarter of a new communication.</summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<GenerateItalianVatLipeCommand> ReadGenerateAsync(JsonElement body, IValidator<GenerateItalianVatLipeCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new GenerateItalianVatLipeCommand
        {
            Year = reader.ReadInt(body, "year").Value,
            Quarter = reader.ReadInt(body, "quarter").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a signature.</summary>
    /// <param name="id">The communication.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<AttachItalianVatLipeSignatureCommand> ReadSignatureAsync(Guid id, JsonElement body, IValidator<AttachItalianVatLipeSignatureCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new AttachItalianVatLipeSignatureCommand
        {
            Id = id,
            Signature = reader.ReadString(body, "signature").Value?.Trim(),
            Certificate = reader.ReadString(body, "certificate").Value?.Trim(),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a transmission receipt.</summary>
    /// <param name="id">The communication.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RecordItalianVatLipeTransmissionCommand> ReadTransmissionAsync(Guid id, JsonElement body, IValidator<RecordItalianVatLipeTransmissionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RecordItalianVatLipeTransmissionCommand
        {
            Id = id,
            Protocol = reader.ReadString(body, "protocol").Value?.Trim(),
            TransmittedAt = reader.ReadDate(body, "transmitted_at").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a rejection.</summary>
    /// <param name="id">The communication.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RecordItalianVatLipeRejectionCommand> ReadRejectionAsync(Guid id, JsonElement body, IValidator<RecordItalianVatLipeRejectionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RecordItalianVatLipeRejectionCommand
        {
            Id = id,
            Reason = reader.ReadString(body, "reason").Value?.Trim(),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the operations of a pro-rata.</summary>
    /// <param name="year">The year.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveItalianVatProRataCommand> ReadProRataAsync(int year, JsonElement body, IValidator<SaveItalianVatProRataCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveItalianVatProRataCommand
        {
            Year = year,
            DeductibleOperations = reader.ReadDecimal(body, "deductible_operations").Value,
            TotalOperations = reader.ReadDecimal(body, "total_operations").Value,
            Definitive = reader.ReadBoolean(body, "definitive").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}

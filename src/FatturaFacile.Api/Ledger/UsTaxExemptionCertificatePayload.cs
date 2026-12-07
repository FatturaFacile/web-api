// <copyright file="UsTaxExemptionCertificatePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Ledger.UsTax;
using FluentValidation;

namespace FatturaFacile.Api.Ledger;

/// <summary>
/// The body of an exemption certificate (Laravel "UsTaxExemptionCertificateController@store" and "update"): "contact_id", "state", "jurisdiction_id", "certificate_number", "reason", "issued_on", "expires_on", "is_active" and "notes".
/// </summary>
public sealed class UsTaxExemptionCertificatePayload
{
    private readonly JsonFieldReader _reader;
    private readonly SaveUsTaxExemptionCertificateCommand _command;

    private UsTaxExemptionCertificatePayload(JsonFieldReader reader, SaveUsTaxExemptionCertificateCommand command)
    {
        _reader = reader;
        _command = command;
    }

    /// <summary>
    /// Reads the body; a field of the wrong JSON type is kept as a type error.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static UsTaxExemptionCertificatePayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var command = new SaveUsTaxExemptionCertificateCommand
        {
            ContactId = reader.ReadGuid(body, "contact_id"),
            State = reader.ReadString(body, "state"),
            JurisdictionId = reader.ReadGuid(body, "jurisdiction_id"),
            CertificateNumber = reader.ReadString(body, "certificate_number"),
            Reason = reader.ReadString(body, "reason"),
            IssuedOn = reader.ReadDateOnly(body, "issued_on"),
            ExpiresOn = reader.ReadDateOnly(body, "expires_on"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            Notes = reader.ReadString(body, "notes"),
        };
        return new UsTaxExemptionCertificatePayload(reader, command);
    }

    /// <summary>
    /// Builds the command, failing with the type errors and the rule violations together.
    /// </summary>
    /// <param name="id">The row to update, or <see langword="null"/> to create one.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<SaveUsTaxExemptionCertificateCommand> ToCommandAsync(Guid? id, IValidator<SaveUsTaxExemptionCertificateCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_command with { Id = id }, validator, cancellationToken);
}

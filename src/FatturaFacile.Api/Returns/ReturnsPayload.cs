// <copyright file="ReturnsPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Returns.Settings;
using FatturaFacile.Application.Returns.Warranties;
using FluentValidation;

namespace FatturaFacile.Api.Returns;

/// <summary>
/// Reads the JSON bodies of the returns endpoints, reporting values of the wrong type with the validation errors.
/// </summary>
public static class ReturnsPayload
{
    /// <summary>Reads the body of the settings.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateReturnsSettingsCommand> SettingsAsync(JsonElement body, IValidator<UpdateReturnsSettingsCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateReturnsSettingsCommand { ReturnWindowDays = reader.ReadInt(body, "return_window_days") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a new reason code.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateReasonCodeCommand> NewReasonAsync(JsonElement body, IValidator<CreateReasonCodeCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateReasonCodeCommand
        {
            Code = reader.ReadString(body, "code"),
            Label = reader.ReadString(body, "label"),
            IsDefect = reader.ReadBoolean(body, "is_defect"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a reason code change.</summary>
    /// <param name="id">The reason code.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateReasonCodeCommand> ReasonAsync(Guid id, JsonElement body, IValidator<UpdateReasonCodeCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateReasonCodeCommand
        {
            Id = id,
            Label = reader.ReadString(body, "label"),
            IsDefect = reader.ReadBoolean(body, "is_defect"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a new warranty.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateWarrantyCommand> NewWarrantyAsync(JsonElement body, IValidator<CreateWarrantyCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateWarrantyCommand
        {
            ProductId = reader.ReadGuid(body, "product_id"),
            ContactId = reader.ReadGuid(body, "contact_id"),
            InvoiceId = reader.ReadGuid(body, "invoice_id"),
            SerialNumber = reader.ReadString(body, "serial_number"),
            LotNumber = reader.ReadString(body, "lot_number"),
            StartsOn = reader.ReadDateOnly(body, "starts_on"),
            EndsOn = reader.ReadDateOnly(body, "ends_on"),
            CoverageType = reader.ReadString(body, "coverage_type"),
            CoverageTerms = reader.ReadString(body, "coverage_terms"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a warranty change.</summary>
    /// <param name="id">The warranty.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateWarrantyCommand> WarrantyAsync(Guid id, JsonElement body, IValidator<UpdateWarrantyCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateWarrantyCommand
        {
            Id = id,
            StartsOn = reader.ReadDateOnly(body, "starts_on"),
            EndsOn = reader.ReadDateOnly(body, "ends_on"),
            CoverageType = reader.ReadString(body, "coverage_type"),
            CoverageTerms = reader.ReadString(body, "coverage_terms"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of the voiding of a warranty.</summary>
    /// <param name="id">The warranty.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<VoidWarrantyCommand> VoidAsync(Guid id, JsonElement body, IValidator<VoidWarrantyCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new VoidWarrantyCommand { Id = id, Reason = reader.ReadString(body, "reason") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}

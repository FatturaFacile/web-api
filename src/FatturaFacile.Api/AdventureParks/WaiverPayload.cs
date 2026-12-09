// <copyright file="WaiverPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.AdventureParks.Waivers;
using FluentValidation;

namespace FatturaFacile.Api.AdventureParks;

/// <summary>
/// Reads the signed waiver of the public page, reporting values of the wrong type with the validation errors.
/// </summary>
public static class WaiverPayload
{
    /// <summary>Reads a signed waiver.</summary>
    /// <param name="token">The public token of the booking link.</param>
    /// <param name="body">The body.</param>
    /// <param name="ipAddress">The IP address of the signer.</param>
    /// <param name="userAgent">The user agent of the signer.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SignWaiverCommand> SignAsync(
        string token,
        JsonElement body,
        string? ipAddress,
        string? userAgent,
        IValidator<SignWaiverCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var signer = reader.ReadStructure(body, "signer");
        var command = new SignWaiverCommand
        {
            Token = token,
            Signer = signer.Value is { ValueKind: JsonValueKind.Object } person ? Signer(reader, person) : null,
            Minors = reader.ReadArray(body, "minors").Value?.Select((item, index) => Minor(reader, item, index)).ToList(),
            SignatureData = reader.ReadString(body, "signature_data").Value,
            AcceptedRules = reader.ReadBoolean(body, "accepted_rules").Value,
            Locale = reader.ReadString(body, "locale").Value,
            IpAddress = ipAddress,
            UserAgent = string.IsNullOrEmpty(userAgent) ? null : userAgent,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static WaiverSignerInput Signer(JsonFieldReader reader, JsonElement person) =>
        new(
            reader.ReadString(person, "full_name", "signer.full_name").Value,
            reader.ReadString(person, "fiscal_code", "signer.fiscal_code").Value,
            reader.ReadString(person, "phone", "signer.phone").Value,
            reader.ReadString(person, "email", "signer.email").Value,
            reader.ReadDateOnly(person, "birth_date", "signer.birth_date").Value,
            reader.ReadDecimal(person, "height_cm", "signer.height_cm").Value,
            reader.ReadDecimal(person, "weight_kg", "signer.weight_kg").Value);

    private static WaiverMinorInput Minor(JsonFieldReader reader, JsonElement item, int index)
    {
        var path = string.Create(CultureInfo.InvariantCulture, $"minors.{index}");
        return new WaiverMinorInput(
            reader.ReadString(item, "full_name", path + ".full_name").Value,
            reader.ReadDateOnly(item, "birth_date", path + ".birth_date").Value,
            reader.ReadDecimal(item, "height_cm", path + ".height_cm").Value,
            reader.ReadDecimal(item, "weight_kg", path + ".weight_kg").Value);
    }
}

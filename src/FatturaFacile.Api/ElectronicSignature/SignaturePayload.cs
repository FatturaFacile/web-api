// <copyright file="SignaturePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.ElectronicSignature;
using FluentValidation;

namespace FatturaFacile.Api.ElectronicSignature;

/// <summary>Reads the bodies of the electronic signature endpoints.</summary>
public static class SignaturePayload
{
    private static readonly string[] IdentityKeys = ["id_document_type", "id_document_number", "fiscal_code", "ahv_number"];

    /// <summary>Reads the body of <see cref="DeclinePublicSigningCommand"/>.</summary>
    /// <param name="token">The token of the link.</param>
    /// <param name="body">The request body.</param>
    /// <param name="ip">The network address.</param>
    /// <param name="userAgent">The browser.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<DeclinePublicSigningCommand> DeclineAsync(string token, JsonElement body, string? ip, string? userAgent, IValidator<DeclinePublicSigningCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new DeclinePublicSigningCommand(token, reader.ReadString(body, "reason").Value, ip, userAgent);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="SignPublicSigningCommand"/>.</summary>
    /// <param name="token">The token of the link.</param>
    /// <param name="body">The request body.</param>
    /// <param name="ip">The network address.</param>
    /// <param name="userAgent">The browser.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SignPublicSigningCommand> SignAsync(string token, JsonElement body, string? ip, string? userAgent, IValidator<SignPublicSigningCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SignPublicSigningCommand(
            token,
            reader.ReadBoolean(body, "consent_terms").Value,
            reader.ReadBoolean(body, "consent_legal").Value,
            reader.ReadString(body, "signature_method").Value,
            reader.ReadString(body, "signature_data").Value,
            reader.ReadString(body, "otp").Value,
            ReadIdentity(reader, body),
            ip,
            userAgent);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="RecordGraphometricSignatureCommand"/>.</summary>
    /// <param name="envelopeId">The envelope.</param>
    /// <param name="recipientId">The recipient.</param>
    /// <param name="body">The request body.</param>
    /// <param name="ip">The network address.</param>
    /// <param name="userAgent">The browser.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RecordGraphometricSignatureCommand> GraphometricAsync(
        Guid envelopeId,
        Guid recipientId,
        JsonElement body,
        string? ip,
        string? userAgent,
        IValidator<RecordGraphometricSignatureCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var strokes = reader.ReadArray(body, "strokes").Value?.Select((item, index) =>
        {
            var path = $"strokes.{index.ToString(CultureInfo.InvariantCulture)}";
            return new GraphometricPoint(
                ReadDouble(reader, item, "x", path),
                ReadDouble(reader, item, "y", path),
                ReadDouble(reader, item, "pressure", path),
                ReadDouble(reader, item, "t", path),
                reader.ReadInt(item, "stroke", path + ".stroke").Value,
                ReadDouble(reader, item, "tilt_x", path),
                ReadDouble(reader, item, "tilt_y", path));
        }).ToList();
        GraphometricCanvas? canvas = null;
        if (reader.ReadStructure(body, "canvas").Value is { } canvasBody)
        {
            canvas = new GraphometricCanvas(reader.ReadInt(canvasBody, "width", "canvas.width").Value, reader.ReadInt(canvasBody, "height", "canvas.height").Value);
        }

        GraphometricDevice? device = null;
        if (reader.ReadStructure(body, "device").Value is { } deviceBody)
        {
            device = new GraphometricDevice(reader.ReadString(deviceBody, "name", "device.name").Value, reader.ReadBoolean(deviceBody, "pressure_supported", "device.pressure_supported").Value);
        }

        var command = new RecordGraphometricSignatureCommand(
            envelopeId,
            recipientId,
            strokes,
            canvas,
            device,
            reader.ReadString(body, "image").Value,
            reader.ReadBoolean(body, "consent_terms").Value,
            reader.ReadBoolean(body, "consent_legal").Value,
            ReadIdentity(reader, body),
            ip,
            userAgent);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the file of a request into memory, up to one byte more than the limit so that a larger file is refused.</summary>
    /// <param name="file">The uploaded file.</param>
    /// <param name="limit">The size limit in bytes.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The content.</returns>
    public static Task<byte[]> ReadFileAsync(IFormFile file, int limit, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(file);
        return ReadFileCoreAsync(file, limit, cancellationToken);
    }

    /// <summary>Reads the fields of <see cref="CreateSignatureEnvelopeCommand"/> from a JSON body or from the fields of a form.</summary>
    /// <param name="body">The fields as JSON.</param>
    /// <param name="file">The uploaded file, if any.</param>
    /// <param name="ip">The network address.</param>
    /// <param name="userAgent">The browser.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static async Task<CreateSignatureEnvelopeCommand> CreateAsync(
        JsonElement body,
        IFormFile? file,
        string? ip,
        string? userAgent,
        IValidator<CreateSignatureEnvelopeCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        SignatureUpload? upload = null;
        if (file is not null)
        {
            upload = new SignatureUpload(file.FileName, await ReadFileAsync(file, SignatureDefaults.MaxDocumentBytes, cancellationToken).ConfigureAwait(false));
        }

        var reminders = reader.ReadArray(body, "reminder_days").Value?
            .Select(item => item.ValueKind == JsonValueKind.Number && item.TryGetInt32(out var days) ? days : 0)
            .ToList();
        var recipients = reader.ReadArray(body, "recipients").Value?.Select((item, index) => ReadRecipient(reader, item, $"recipients.{index.ToString(CultureInfo.InvariantCulture)}")).ToList();
        var command = new CreateSignatureEnvelopeCommand(
            reader.ReadString(body, "signable_type").Value,
            reader.ReadGuid(body, "signable_id").Value,
            upload,
            reader.ReadDecimal(body, "amount").Value,
            reader.ReadString(body, "currency").Value,
            reader.ReadString(body, "title").Value,
            reader.ReadString(body, "subject").Value,
            reader.ReadString(body, "message").Value,
            reader.ReadString(body, "required_level").Value,
            reader.ReadString(body, "jurisdiction").Value,
            reader.ReadString(body, "routing_mode").Value,
            reader.ReadGuid(body, "provider_config_id").Value,
            reader.ReadGuid(body, "template_id").Value,
            reader.ReadInt(body, "expiration_days").Value,
            reader.ReadDate(body, "expires_at").Value,
            reminders,
            reader.ReadString(body, "locale").Value,
            reader.ReadBoolean(body, "send").Value ?? false,
            recipients,
            ip,
            userAgent);
        return await reader.EnsureTypesAsync(command, validator, cancellationToken).ConfigureAwait(false);
    }

    private static async Task<byte[]> ReadFileCoreAsync(IFormFile file, int limit, CancellationToken cancellationToken)
    {
        var buffer = new byte[(int)Math.Min(file.Length, limit + 1L)];
        var stream = file.OpenReadStream();
        await using (stream.ConfigureAwait(false))
        {
            await stream.ReadExactlyAsync(buffer, cancellationToken).ConfigureAwait(false);
        }

        return buffer;
    }

    private static SignatureRecipientInput ReadRecipient(JsonFieldReader reader, JsonElement item, string path)
    {
        SignatureIdentityInput? identity = null;
        if (reader.ReadStructure(item, "identity_metadata", path + ".identity_metadata").Value is { } identityBody)
        {
            identity = new SignatureIdentityInput(
                reader.ReadString(identityBody, "fiscal_code", path + ".identity_metadata.fiscal_code").Value,
                reader.ReadString(identityBody, "ahv_number", path + ".identity_metadata.ahv_number").Value,
                reader.ReadString(identityBody, "country", path + ".identity_metadata.country").Value);
        }

        SignatureBox? box = null;
        if (reader.ReadStructure(item, "signature_box", path + ".signature_box").Value is { } boxBody)
        {
            box = new SignatureBox(
                reader.ReadInt(boxBody, "page", path + ".signature_box.page").Value,
                ReadDouble(reader, boxBody, "x", path + ".signature_box"),
                ReadDouble(reader, boxBody, "y", path + ".signature_box"),
                ReadDouble(reader, boxBody, "width", path + ".signature_box"),
                ReadDouble(reader, boxBody, "height", path + ".signature_box"));
        }

        return new SignatureRecipientInput(
            reader.ReadString(item, "full_name", path + ".full_name").Value,
            reader.ReadString(item, "email", path + ".email").Value,
            reader.ReadString(item, "phone", path + ".phone").Value,
            reader.ReadString(item, "role", path + ".role").Value,
            reader.ReadInt(item, "signing_order", path + ".signing_order").Value,
            reader.ReadString(item, "auth_method", path + ".auth_method").Value,
            identity,
            box);
    }

    private static double? ReadDouble(JsonFieldReader reader, JsonElement item, string name, string path) =>
        (double?)reader.ReadDecimal(item, name, path + "." + name).Value;

    private static Dictionary<string, string?>? ReadIdentity(JsonFieldReader reader, JsonElement body)
    {
        if (reader.ReadStructure(body, "identity").Value is not { } identity)
        {
            return null;
        }

        var values = new Dictionary<string, string?>(StringComparer.Ordinal);
        foreach (var key in IdentityKeys)
        {
            var read = reader.ReadString(identity, key, "identity." + key);
            if (read.HasValue)
            {
                values[key] = read.Value;
            }
        }

        return values;
    }
}

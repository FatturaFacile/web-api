// <copyright file="SignatureConfigPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.ElectronicSignature;
using FluentValidation;

namespace FatturaFacile.Api.ElectronicSignature;

/// <summary>Reads the bodies of the provider, template and void routes of the electronic signature module.</summary>
public static class SignatureConfigPayload
{
    /// <summary>Reads the body of <see cref="VoidSignatureEnvelopeCommand"/>.</summary>
    /// <param name="id">The envelope.</param>
    /// <param name="body">The request body; an empty body has no reason.</param>
    /// <param name="ip">The network address.</param>
    /// <param name="userAgent">The browser.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<VoidSignatureEnvelopeCommand> VoidAsync(Guid id, JsonElement body, string? ip, string? userAgent, IValidator<VoidSignatureEnvelopeCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new VoidSignatureEnvelopeCommand(id, reader.ReadString(body, "reason").Value, ip, userAgent);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="SaveSignatureProviderCommand"/>, sent as JSON or as a multipart form with a "certificate" file.</summary>
    /// <param name="id">The configuration to change, or <see langword="null"/> to create one.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveSignatureProviderCommand> ProviderAsync(Guid? id, SignatureRequestBody body, IValidator<SaveSignatureProviderCommand> validator, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        return ProviderCoreAsync(id, body, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="SaveSignatureTemplateCommand"/>.</summary>
    /// <param name="id">The template to change, or <see langword="null"/> to create one.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveSignatureTemplateCommand> TemplateAsync(Guid? id, JsonElement body, IValidator<SaveSignatureTemplateCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var reminders = reader.ReadArray(body, "reminder_days").Value?
            .Select(item => item.ValueKind == JsonValueKind.Number && item.TryGetInt32(out var days) ? days : 0)
            .ToList();
        var command = new SaveSignatureTemplateCommand(
            id,
            reader.ReadString(body, "name").Value,
            reader.ReadString(body, "document_type").Value,
            reader.ReadString(body, "required_level").Value,
            reader.ReadString(body, "jurisdiction").Value,
            reader.ReadGuid(body, "provider_config_id").Value,
            reader.ReadString(body, "routing_mode").Value,
            reader.ReadInt(body, "expiration_days").Value,
            reminders,
            reader.ReadDecimal(body, "min_amount").Value,
            reader.ReadString(body, "amount_currency").Value,
            reader.ReadBoolean(body, "is_active").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static async Task<SaveSignatureProviderCommand> ProviderCoreAsync(Guid? id, SignatureRequestBody body, IValidator<SaveSignatureProviderCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var fields = body.Fields;
        string? baseUrl = null;
        IReadOnlyDictionary<string, string?>? endpoints = null;
        if (reader.ReadStructure(fields, "settings").Value is { } settings)
        {
            baseUrl = reader.ReadString(settings, "base_url", "settings.base_url").Value;
            endpoints = reader.ReadStringMap(settings, "endpoints").Value;
        }

        SignatureUpload? certificate = null;
        if (body.Certificate is { } file)
        {
            certificate = new SignatureUpload(file.FileName, await SignaturePayload.ReadFileAsync(file, 512 * 1024, cancellationToken).ConfigureAwait(false));
        }

        var command = new SaveSignatureProviderCommand(
            id,
            reader.ReadString(fields, "provider").Value,
            reader.ReadString(fields, "jurisdiction").Value,
            reader.ReadString(fields, "name").Value,
            reader.ReadStringMap(fields, "credentials").Value,
            baseUrl,
            endpoints,
            reader.ReadBoolean(fields, "is_sandbox").Value,
            reader.ReadBoolean(fields, "is_active").Value,
            reader.ReadBoolean(fields, "is_default").Value,
            certificate,
            reader.ReadString(fields, "certificate_password").Value);
        return await reader.EnsureTypesAsync(command, validator, cancellationToken).ConfigureAwait(false);
    }
}

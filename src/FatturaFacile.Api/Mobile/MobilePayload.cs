// <copyright file="MobilePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Mobile.Approvals;
using FatturaFacile.Application.Mobile.Auth;
using FatturaFacile.Application.Mobile.Devices;
using FatturaFacile.Application.Mobile.Payslips;
using FluentValidation;

namespace FatturaFacile.Api.Mobile;

/// <summary>
/// Reads the JSON bodies of the mobile app, reporting values of the wrong type with the validation errors.
/// </summary>
public static class MobilePayload
{
    /// <summary>Reads the first step of the PKCE flow.</summary>
    /// <param name="body">The body.</param>
    /// <param name="trustedDeviceToken">The trusted device token of the "X-Trusted-Device-Token" header.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<AuthorizePkceCommand> AuthorizeAsync(JsonElement body, string? trustedDeviceToken, IValidator<AuthorizePkceCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new AuthorizePkceCommand(
            reader.ReadString(body, "email").Value,
            RawString(body, "password"),
            reader.ReadString(body, "code_challenge").Value,
            reader.ReadString(body, "code_challenge_method").Value,
            string.IsNullOrWhiteSpace(trustedDeviceToken) ? null : trustedDeviceToken);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the second step of the PKCE flow.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ExchangePkceCodeCommand> ExchangeAsync(JsonElement body, IValidator<ExchangePkceCodeCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ExchangePkceCodeCommand(
            reader.ReadString(body, "code").Value,
            reader.ReadString(body, "code_verifier").Value,
            reader.ReadString(body, "device_id").Value,
            reader.ReadString(body, "device_name").Value,
            reader.ReadString(body, "platform").Value,
            reader.ReadString(body, "app_version").Value,
            reader.ReadBoolean(body, "biometric_enrolled").Value,
            reader.ReadString(body, "push_token").Value,
            reader.ReadString(body, "push_provider").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the registration of a device.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RegisterDeviceCommand> RegisterDeviceAsync(JsonElement body, IValidator<RegisterDeviceCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RegisterDeviceCommand(
            reader.ReadString(body, "device_id").Value,
            reader.ReadString(body, "device_name").Value,
            reader.ReadString(body, "platform").Value,
            reader.ReadString(body, "app_version").Value,
            reader.ReadBoolean(body, "biometric_enrolled").Value,
            reader.ReadString(body, "push_token").Value,
            reader.ReadString(body, "push_provider").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the biometric status of the current device.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateBiometricCommand> UpdateBiometricAsync(JsonElement body, IValidator<UpdateBiometricCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateBiometricCommand(reader.ReadBoolean(body, "biometric_enrolled").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the push token of the current device.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdatePushTokenCommand> UpdatePushTokenAsync(JsonElement body, IValidator<UpdatePushTokenCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdatePushTokenCommand(
            reader.ReadString(body, "push_token").Value,
            reader.ReadString(body, "push_provider").Value,
            reader.ReadString(body, "app_version").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the offline cache manifest of the current device.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateManifestCommand> UpdateManifestAsync(JsonElement body, IValidator<UpdateManifestCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var items = reader.ReadArray(body, "entities").Value;
        var entries = items?.Select((item, index) => ReadEntry(reader, item, index)).ToList();
        var command = new UpdateManifestCommand(entries);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the decision on an approval step.</summary>
    /// <param name="stepId">The step.</param>
    /// <param name="body">The body.</param>
    /// <param name="headerKey">The "Idempotency-Key" header, used when the body carries no key.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<DecideApprovalCommand> DecideAsync(Guid stepId, JsonElement body, string? headerKey, IValidator<DecideApprovalCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var key = reader.ReadString(body, "idempotency_key").Value;
        if (string.IsNullOrEmpty(key) && !string.IsNullOrWhiteSpace(headerKey))
        {
            key = headerKey;
        }

        var command = new DecideApprovalCommand(
            stepId,
            reader.ReadString(body, "decision").Value,
            reader.ReadString(body, "comment").Value,
            string.IsNullOrEmpty(key) ? null : key);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the multipart form of a document to publish: the form values are typed as JSON so that a value of the wrong type is reported like in the JSON bodies.</summary>
    /// <param name="form">The form fields.</param>
    /// <param name="file">The uploaded file, when one was sent.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<PublishPayslipCommand> PublishPayslipAsync(IFormCollection form, IFormFile? file, IValidator<PublishPayslipCommand> validator, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(form);
        ArgumentNullException.ThrowIfNull(validator);
        return PublishPayslipCoreAsync(form, file, validator, cancellationToken);
    }

    private static async Task<PublishPayslipCommand> PublishPayslipCoreAsync(IFormCollection form, IFormFile? file, IValidator<PublishPayslipCommand> validator, CancellationToken cancellationToken)
    {
        var fields = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["user_id"] = FormText(form, "user_id"),
            ["document_type"] = FormText(form, "document_type"),
            ["period_year"] = FormNumber(form, "period_year"),
            ["period_month"] = FormNumber(form, "period_month"),
            ["title"] = FormText(form, "title"),
            ["country"] = FormText(form, "country"),
        };
        var body = JsonSerializer.SerializeToElement(fields);
        var reader = new JsonFieldReader();
        ReadOnlyMemory<byte>? content = null;
        if (file is { Length: > 0 and <= PublishPayslipCommandValidator.MaxFileBytes })
        {
            await using var stream = new MemoryStream((int)file.Length);
            await file.CopyToAsync(stream, cancellationToken).ConfigureAwait(false);
            content = stream.ToArray();
        }

        var command = new PublishPayslipCommand(
            reader.ReadGuid(body, "user_id").Value,
            reader.ReadString(body, "document_type").Value,
            reader.ReadInt(body, "period_year").Value,
            reader.ReadInt(body, "period_month").Value,
            reader.ReadString(body, "title").Value,
            reader.ReadString(body, "country").Value,
            file is { Length: > 0 } ? file.Length : null,
            content);
        return await reader.EnsureTypesAsync(command, validator, cancellationToken).ConfigureAwait(false);
    }

    private static string? FormText(IFormCollection form, string name) =>
        form.TryGetValue(name, out var values) && !string.IsNullOrWhiteSpace(values.ToString()) ? values.ToString() : null;

    private static object? FormNumber(IFormCollection form, string name)
    {
        var text = FormText(form, name);
        return text is not null && int.TryParse(text, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out var number) ? number : text;
    }

    private static string? RawString(JsonElement body, string name) =>
        body.ValueKind == JsonValueKind.Object && body.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;

    private static ManifestEntryInput ReadEntry(JsonFieldReader reader, JsonElement item, int index)
    {
        var prefix = "entities." + index.ToString(System.Globalization.CultureInfo.InvariantCulture) + ".";
        return new ManifestEntryInput(
            reader.ReadString(item, "entity_name", prefix + "entity_name").Value,
            reader.ReadDate(item, "last_synced_at", prefix + "last_synced_at").Value,
            reader.ReadInt(item, "record_count", prefix + "record_count").Value,
            reader.ReadInt(item, "storage_bytes", prefix + "storage_bytes").Value);
    }
}

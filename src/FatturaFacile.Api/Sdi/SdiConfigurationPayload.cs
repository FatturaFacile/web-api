// <copyright file="SdiConfigurationPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sdi.Setup;
using FluentValidation;

namespace FatturaFacile.Api.Sdi;

/// <summary>
/// The fields of an SDI configuration update, sent as JSON or as a multipart form that may carry the certificate.
/// </summary>
public sealed class SdiConfigurationPayload
{
    private const string CertificateField = "certificate";

    private readonly JsonFieldReader _reader;

    private SdiConfigurationPayload(JsonFieldReader reader, UpdateSdiConfigurationCommand command)
    {
        _reader = reader;
        Command = command;
    }

    /// <summary>
    /// Gets the command read from the request.
    /// </summary>
    public UpdateSdiConfigurationCommand Command { get; }

    /// <summary>
    /// Reads the payload from a request.
    /// </summary>
    /// <param name="request">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The payload.</returns>
    /// <exception cref="RequestValidationException">The certificate is not a file, or the JSON body is not valid.</exception>
    public static Task<SdiConfigurationPayload> ReadAsync(HttpRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return request.HasFormContentType ? ReadFormAsync(request, cancellationToken) : ReadJsonAsync(request, cancellationToken);
    }

    /// <summary>
    /// Fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<UpdateSdiConfigurationCommand> EnsureTypesAsync(IValidator<UpdateSdiConfigurationCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(Command, validator, cancellationToken);

    private static SdiConfigurationPayload Parse(JsonElement body, ReadOnlyMemory<byte>? certificate)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateSdiConfigurationCommand
        {
            TransmitterCountryCode = reader.ReadString(body, "transmitter_country_code"),
            TransmitterFiscalCode = reader.ReadString(body, "transmitter_fiscal_code"),
            ChannelType = reader.ReadString(body, "channel_type"),
            DefaultCodiceDestinatario = reader.ReadString(body, "default_codice_destinatario"),
            PecAddress = reader.ReadString(body, "pec_address"),
            SignatureMode = reader.ReadString(body, "signature_mode"),
            CertificateReference = reader.ReadString(body, "certificate_reference"),
            Certificate = certificate,
            CertificatePassword = reader.ReadString(body, "certificate_password").Value,
            AutoSignOnSend = reader.ReadBoolean(body, "auto_sign_on_send"),
            LegalArchivingEnabled = reader.ReadBoolean(body, "legal_archiving_enabled"),
            SandboxSimulatorEnabled = reader.ReadBoolean(body, "sandbox_simulator_enabled"),
        };
        return new SdiConfigurationPayload(reader, command);
    }

    private static RequestValidationException NotAFile() =>
        RequestValidationException.ForField(CertificateField, "The certificate field must be a file of at most 512 kilobytes.");

    private static async Task<SdiConfigurationPayload> ReadFormAsync(HttpRequest request, CancellationToken cancellationToken)
    {
        var form = await request.ReadFormAsync(cancellationToken).ConfigureAwait(false);
        if (form.ContainsKey(CertificateField))
        {
            throw NotAFile();
        }

        ReadOnlyMemory<byte>? certificate = null;
        if (form.Files.GetFile(CertificateField) is { } file)
        {
            // An oversized file is refused before it is read into memory.
            certificate = file.Length > UpdateSdiConfigurationCommandValidator.CertificateMaxBytes
                ? throw NotAFile()
                : await UploadedBytesReader.ReadAsync(file, cancellationToken).ConfigureAwait(false);
        }

        var fields = form.ToDictionary(pair => pair.Key, pair => pair.Value.ToString(), StringComparer.Ordinal);
        return Parse(JsonSerializer.SerializeToElement(fields), certificate);
    }

    private static async Task<SdiConfigurationPayload> ReadJsonAsync(HttpRequest request, CancellationToken cancellationToken)
    {
        var body = JsonElement.Parse("{}");
        if (request.ContentLength is not 0 && request.HasJsonContentType())
        {
            try
            {
                body = await request.ReadFromJsonAsync<JsonElement>(cancellationToken).ConfigureAwait(false);
            }
            catch (JsonException exception)
            {
                throw new BadHttpRequestException("The body is not valid JSON.", exception);
            }
        }

        return body.ValueKind == JsonValueKind.Object && body.TryGetProperty(CertificateField, out var sent) && sent.ValueKind != JsonValueKind.Null
            ? throw NotAFile()
            : Parse(body, certificate: null);
    }
}

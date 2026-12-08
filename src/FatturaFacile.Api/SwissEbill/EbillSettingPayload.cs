// <copyright file="EbillSettingPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.SwissEbill.Settings;
using FluentValidation;

namespace FatturaFacile.Api.SwissEbill;

/// <summary>
/// The fields of an eBill issuer sent by a client.
/// </summary>
public sealed class EbillSettingPayload
{
    private readonly JsonFieldReader _reader;

    private EbillSettingPayload(JsonFieldReader reader, SaveEbillSettingCommand command)
    {
        _reader = reader;
        Command = command;
    }

    /// <summary>
    /// Gets the command read from the body.
    /// </summary>
    public SaveEbillSettingCommand Command { get; }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="issuerId">The issuer to change, or <see langword="null"/> for the default one.</param>
    /// <param name="newIssuer">Whether a new issuer is added.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static EbillSettingPayload Parse(JsonElement body, Guid? issuerId = null, bool newIssuer = false)
    {
        var reader = new JsonFieldReader();
        var command = new SaveEbillSettingCommand
        {
            IssuerId = issuerId,
            NewIssuer = newIssuer,
            EbillEnabled = reader.ReadBoolean(body, "ebill_enabled"),
            IssuerName = reader.ReadString(body, "issuer_name"),
            BillerId = reader.ReadString(body, "biller_id"),
            Provider = reader.ReadString(body, "provider"),
            ChannelProtocol = reader.ReadString(body, "channel_protocol"),
            ApiBaseUrl = reader.ReadString(body, "api_base_url"),
            ClientId = reader.ReadString(body, "client_id"),
            ClientSecret = reader.ReadString(body, "client_secret").Value,
            SigningCertificatePem = reader.ReadString(body, "signing_certificate_pem").Value,
            PrivateKeyPem = reader.ReadString(body, "private_key_pem").Value,
            WebhookSecret = reader.ReadString(body, "webhook_secret").Value,
            WebhookAuthMode = reader.ReadString(body, "webhook_auth_mode"),
            WebhookMtlsFingerprint = reader.ReadString(body, "webhook_mtls_fingerprint"),
            AutoSendOnInvoiceIssue = reader.ReadBoolean(body, "auto_send_on_invoice_issue"),
            AttachCourtesyPdf = reader.ReadBoolean(body, "attach_courtesy_pdf"),
            DefaultEbinterfaceVersion = reader.ReadString(body, "default_ebinterface_version"),
        };
        return new EbillSettingPayload(reader, command);
    }

    /// <summary>
    /// Fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<SaveEbillSettingCommand> EnsureTypesAsync(IValidator<SaveEbillSettingCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(Command, validator, cancellationToken);
}

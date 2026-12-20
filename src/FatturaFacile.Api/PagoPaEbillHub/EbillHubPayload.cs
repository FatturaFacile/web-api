// <copyright file="EbillHubPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.PagoPaEbillHub;
using FluentValidation;

namespace FatturaFacile.Api.PagoPaEbillHub;

/// <summary>Reads the bodies of the requests of the eBill hub.</summary>
public static class EbillHubPayload
{
    /// <summary>Reads the body of <see cref="SaveEbillBillerCommand"/>.</summary>
    /// <param name="id">The biller profile to change; <see langword="null"/> to create one.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveEbillBillerCommand> BillerAsync(Guid? id, JsonElement body, IValidator<SaveEbillBillerCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveEbillBillerCommand
        {
            Id = id,
            CompanyId = reader.ReadGuid(body, "company_id"),
            BillerId = reader.ReadString(body, "biller_id"),
            BillerName = reader.ReadString(body, "biller_name"),
            UidChe = reader.ReadString(body, "uid_che"),
            VatNumberChe = reader.ReadString(body, "vat_number_che"),
            NetworkPartner = reader.ReadString(body, "network_partner"),
            Provider = reader.ReadString(body, "provider"),
            ApiBaseUrl = reader.ReadString(body, "api_base_url"),
            ClientId = reader.ReadString(body, "client_id"),
            ClientSecret = reader.ReadString(body, "client_secret"),
            SigningCertificatePem = reader.ReadString(body, "signing_certificate_pem"),
            PrivateKeyPem = reader.ReadString(body, "private_key_pem"),
            DefaultIban = reader.ReadString(body, "default_iban"),
            DefaultQrIban = reader.ReadString(body, "default_qr_iban"),
            StandingApprovalEnabled = reader.ReadBoolean(body, "standing_approval_enabled"),
            FallbackChannel = reader.ReadString(body, "fallback_channel"),
            FallbackDelayHours = reader.ReadInt(body, "fallback_delay_hours"),
            AttachCourtesyPdf = reader.ReadBoolean(body, "attach_courtesy_pdf"),
            WebhookSecret = reader.ReadString(body, "webhook_secret"),
            Active = reader.ReadBoolean(body, "active"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="LookupEbillRecipientCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<LookupEbillRecipientCommand> LookupAsync(JsonElement body, IValidator<LookupEbillRecipientCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new LookupEbillRecipientCommand(
            reader.ReadGuid(body, "biller_profile_id").Value,
            reader.ReadGuid(body, "customer_id").Value,
            reader.ReadString(body, "email").Value,
            reader.ReadString(body, "uid").Value,
            reader.ReadString(body, "ebill_account_id").Value,
            reader.ReadBoolean(body, "force_refresh").Value ?? false);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="DispatchEbillCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<DispatchEbillCommand> DispatchAsync(JsonElement body, IValidator<DispatchEbillCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new DispatchEbillCommand(
            reader.ReadGuid(body, "invoice_id").Value,
            reader.ReadGuid(body, "biller_profile_id").Value,
            reader.ReadBoolean(body, "force_fallback").Value ?? false);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}

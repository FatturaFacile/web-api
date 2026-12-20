// <copyright file="SavePagoPaConfigCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.PagoPaEbillHub;
using FluentValidation;

namespace FatturaFacile.Application.PagoPa;

/// <summary>Validates <see cref="SavePagoPaConfigCommand"/>.</summary>
public sealed class SavePagoPaConfigCommandValidator : AbstractValidator<SavePagoPaConfigCommand>
{
    private const int FiscalCodeLength = 11;
    private const int NameMax = 160;
    private const int IdentifierMax = 40;
    private const int CbillMax = 8;
    private const int UrlMax = 255;
    private const int KeyMax = 500;
    private const int PemMax = 20000;
    private const int ServiceMax = 80;
    private const int WebhookSecretMin = 16;
    private const int WebhookSecretMax = 200;

    /// <summary>Initializes a new instance of the <see cref="SavePagoPaConfigCommandValidator"/> class.</summary>
    public SavePagoPaConfigCommandValidator()
    {
        _ = RuleFor(c => c).Custom(Validate);
    }

    private static void Validate(SavePagoPaConfigCommand command, ValidationContext<SavePagoPaConfigCommand> context)
    {
        var creating = command.Id is null;
        PagoPaRules.Text(context, "creditor_fiscal_code", command.CreditorFiscalCode, FiscalCodeLength, required: true, creating);
        PagoPaRules.Pattern(context, "creditor_fiscal_code", command.CreditorFiscalCode, PagoPaPatterns.CreditorFiscalCode);
        PagoPaRules.Text(context, "creditor_name", command.CreditorName, NameMax, required: true, creating);
        PagoPaRules.Text(context, "station_id", command.StationId, IdentifierMax, required: true, creating);
        PagoPaRules.Text(context, "intermediary_id", command.IntermediaryId, IdentifierMax, required: true, creating);
        Code(context, "application_code", command.ApplicationCode);
        PagoPaRules.OneOf(context, "aux_digit", command.AuxDigit, PagoPaAuxDigits.All, required: true, creating);
        PagoPaRules.Pattern(context, "segregation_code", command.SegregationCode, PagoPaPatterns.TwoDigits);
        PagoPaRules.Text(context, "cbill_code", command.CbillCode, CbillMax, required: false, creating);
        PagoPaRules.Pattern(context, "cbill_code", command.CbillCode, PagoPaPatterns.CbillCode);
        PagoPaRules.OneOf(context, "transport", command.Transport, PagoPaTransports.All, required: false, creating);
        PagoPaRules.OneOf(context, "provider", command.Provider, PagoPaProviders.All, required: false, creating);
        PagoPaRules.Url(context, "gpd_base_url", command.GpdBaseUrl, UrlMax);
        PagoPaRules.Url(context, "aca_base_url", command.AcaBaseUrl, UrlMax);
        PagoPaRules.Url(context, "fdr_base_url", command.FdrBaseUrl, UrlMax);
        PagoPaRules.Text(context, "api_key", command.ApiKey, KeyMax, required: false, creating);
        PagoPaRules.Text(context, "mtls_certificate_pem", command.MtlsCertificatePem, PemMax, required: false, creating);
        PagoPaRules.Text(context, "mtls_private_key_pem", command.MtlsPrivateKeyPem, PemMax, required: false, creating);
        PagoPaRules.Text(context, "app_io_service_id", command.AppIoServiceId, ServiceMax, required: false, creating);
        PagoPaRules.Text(context, "app_io_api_key", command.AppIoApiKey, KeyMax, required: false, creating);
        PagoPaRules.Pattern(context, "default_iban", command.DefaultIban, PagoPaPatterns.Iban);
        PagoPaRules.Pattern(context, "secondary_iban", command.SecondaryIban, PagoPaPatterns.Iban);
        PagoPaRules.Splits(context, "split_rules", command.SplitRules.Value);
        PagoPaRules.Flag(context, "is_active", command.IsActive);
        Secret(context, command.WebhookSecret);
    }

    private static void Code(ValidationContext<SavePagoPaConfigCommand> context, string field, Optional<string?> value)
    {
        if (value.HasValue && (value.Value is null || !PagoPaPatterns.TwoDigits.IsMatch(value.Value)))
        {
            context.AddFailure(field, $"The {PagoPaRules.Label(field)} field format is invalid.");
        }
    }

    private static void Secret(ValidationContext<SavePagoPaConfigCommand> context, Optional<string?> value)
    {
        if (!value.HasValue || value.Value is null)
        {
            return;
        }

        if (value.Value.Length < WebhookSecretMin)
        {
            context.AddFailure("webhook_secret", string.Create(CultureInfo.InvariantCulture, $"The webhook secret field must be at least {WebhookSecretMin} characters."));
        }
        else if (value.Value.Length > WebhookSecretMax)
        {
            context.AddFailure("webhook_secret", string.Create(CultureInfo.InvariantCulture, $"The webhook secret field must not be greater than {WebhookSecretMax} characters."));
        }
    }
}

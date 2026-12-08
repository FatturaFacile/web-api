// <copyright file="SaveEbillSettingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.SwissEbill.Common;
using FatturaFacile.Domain.SwissEbill;
using MediatR;

namespace FatturaFacile.Application.SwissEbill.Settings;

/// <summary>
/// Handles <see cref="SaveEbillSettingCommand"/> (Laravel "SaveEbillSettingsHandler"). Secrets are stored encrypted,
/// and a change of the connection settings forgets the last connection test.
/// </summary>
/// <param name="settings">The issuers.</param>
/// <param name="secrets">The secret protector.</param>
public sealed class SaveEbillSettingCommandHandler(EbillSettingStore settings, ISecretProtector secrets)
    : IRequestHandler<SaveEbillSettingCommand, EbillSettingDto>
{
    /// <inheritdoc />
    public Task<EbillSettingDto> Handle(SaveEbillSettingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool Differs(string? current, string? value) => !string.Equals(current ?? string.Empty, value ?? string.Empty, StringComparison.Ordinal);

    private static bool ChangesConnection(EbillSetting setting, SaveEbillSettingCommand request, string? billerId)
    {
        (string? Current, string? Next)[] fields =
        [
            (setting.BillerId, billerId),
            (setting.Provider, request.Provider.Or(setting.Provider)),
            (setting.ChannelProtocol, request.ChannelProtocol.Or(setting.ChannelProtocol)),
            (setting.ApiBaseUrl, request.ApiBaseUrl.Or(setting.ApiBaseUrl)),
            (setting.ClientId, request.ClientId.Or(setting.ClientId)),
        ];
        string?[] credentials = [request.ClientSecret, request.SigningCertificatePem, request.PrivateKeyPem];
        return Array.Exists(fields, f => Differs(f.Current, f.Next)) || Array.Exists(credentials, c => !string.IsNullOrEmpty(c));
    }

    private static string? NextBillerId(EbillSetting setting, SaveEbillSettingCommand request)
    {
        var typed = request.BillerId.Or(setting.BillerId);
        return string.IsNullOrEmpty(typed) ? null : BillerIdValidator.Normalize(typed);
    }

    private static void ApplyPlain(EbillSetting setting, SaveEbillSettingCommand request, string? billerId)
    {
        setting.SetIssuer(request.IssuerName.Or(setting.IssuerName), billerId);
        setting.SetChannel(
            request.Provider.Or(setting.Provider)!,
            request.ChannelProtocol.Or(setting.ChannelProtocol)!,
            request.ApiBaseUrl.Or(setting.ApiBaseUrl),
            request.ClientId.Or(setting.ClientId));
        setting.SetWebhook(request.WebhookAuthMode.Or(setting.WebhookAuthMode)!, request.WebhookMtlsFingerprint.Or(setting.WebhookMtlsFingerprint));
        setting.SetDelivery(
            request.EbillEnabled.Or(setting.EbillEnabled) ?? false,
            request.AutoSendOnInvoiceIssue.Or(setting.AutoSendOnInvoiceIssue) ?? false,
            request.AttachCourtesyPdf.Or(setting.AttachCourtesyPdf) ?? false,
            request.DefaultEbinterfaceVersion.Or(setting.DefaultEbinterfaceVersion)!);
    }

    private async Task<EbillSettingDto> HandleCoreAsync(SaveEbillSettingCommand request, CancellationToken cancellationToken)
    {
        var setting = await TargetAsync(request, cancellationToken).ConfigureAwait(false);
        var billerId = NextBillerId(setting, request);
        var connectionChanged = ChangesConnection(setting, request, billerId);

        ApplyPlain(setting, request, billerId);
        setting.StoreCredentials(Protect(request.ClientSecret), Protect(request.SigningCertificatePem), Protect(request.PrivateKeyPem));
        if (!string.IsNullOrEmpty(request.WebhookSecret) || string.IsNullOrEmpty(setting.WebhookSecret))
        {
            var secret = string.IsNullOrEmpty(request.WebhookSecret) ? EbillWebhookSecrets.Generate() : request.WebhookSecret;
            setting.StoreWebhookSecret(secrets.Protect(secret));
        }

        if (connectionChanged)
        {
            setting.InvalidateConnectionTest();
        }

        return EbillSettingPresenter.Present(setting);
    }

    private Task<EbillSetting> TargetAsync(SaveEbillSettingCommand request, CancellationToken cancellationToken)
    {
        return request switch
        {
            { NewIssuer: true } => settings.CreateAsync(cancellationToken),
            { IssuerId: { } id } => settings.RequireAsync(id, cancellationToken),
            _ => settings.CurrentOrCreateAsync(cancellationToken),
        };
    }

    private string? Protect(string? value) => string.IsNullOrEmpty(value) ? null : secrets.Protect(value);
}

// <copyright file="SaveEbillBillerCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.SwissEbill.Settings;
using FatturaFacile.Domain.PagoPaEbillHub;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PagoPaEbillHub;

/// <summary>
/// Handles <see cref="SaveEbillBillerCommand"/>: the secrets are protected before they are stored, and the expiry of the signing
/// certificate is read from the certificate itself.
/// </summary>
/// <param name="store">The biller profiles.</param>
/// <param name="billers">The biller profiles, to add one.</param>
/// <param name="companies">The companies.</param>
/// <param name="secrets">The secret protector.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveEbillBillerCommandHandler(
    EbillBillerStore store,
    IRepository<EbillBillerProfile> billers,
    IRepository<Company> companies,
    ISecretProtector secrets,
    EbillBillerPresenter presenter,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SaveEbillBillerCommand, EbillBillerDto>
{
    /// <inheritdoc/>
    public Task<EbillBillerDto> Handle(SaveEbillBillerCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static DateTime? ExpiryOf(string pem)
    {
        try
        {
            using var certificate = X509Certificate2.CreateFromPem(pem);
            return certificate.NotAfter.ToUniversalTime();
        }
        catch (CryptographicException)
        {
            return null;
        }
    }

    private static void ApplyPlain(EbillBillerProfile profile, SaveEbillBillerCommand request)
    {
        profile.BillerId = request.BillerId.Or(profile.BillerId) ?? profile.BillerId;
        profile.BillerName = request.BillerName.Or(profile.BillerName) ?? profile.BillerName;
        profile.UidChe = request.UidChe.Or(profile.UidChe);
        profile.VatNumberChe = request.VatNumberChe.Or(profile.VatNumberChe);
        profile.NetworkPartner = request.NetworkPartner.Or(profile.NetworkPartner) ?? profile.NetworkPartner;
        profile.Provider = request.Provider.Or(profile.Provider) ?? profile.Provider;
        profile.ApiBaseUrl = request.ApiBaseUrl.Or(profile.ApiBaseUrl);
        profile.ClientId = request.ClientId.Or(profile.ClientId);
        profile.DefaultIban = request.DefaultIban.Or(profile.DefaultIban);
        profile.DefaultQrIban = request.DefaultQrIban.Or(profile.DefaultQrIban);
        profile.StandingApprovalEnabled = request.StandingApprovalEnabled.Or(profile.StandingApprovalEnabled) ?? profile.StandingApprovalEnabled;
        profile.FallbackChannel = request.FallbackChannel.Or(profile.FallbackChannel) ?? profile.FallbackChannel;
        profile.FallbackDelayHours = request.FallbackDelayHours.Or(profile.FallbackDelayHours) ?? profile.FallbackDelayHours;
        profile.AttachCourtesyPdf = request.AttachCourtesyPdf.Or(profile.AttachCourtesyPdf) ?? profile.AttachCourtesyPdf;
        profile.Active = request.Active.Or(profile.Active) ?? profile.Active;
    }

    private async Task<EbillBillerDto> HandleCoreAsync(SaveEbillBillerCommand request, CancellationToken cancellationToken)
    {
        await CheckCompanyAsync(request, cancellationToken).ConfigureAwait(false);
        var profile = request.Id is { } id
            ? await store.RequireAsync(id, cancellationToken).ConfigureAwait(false)
            : new EbillBillerProfile { WebhookSlug = EbillBillerStore.NewSlug() };
        profile.CompanyId = request.CompanyId.Or(profile.CompanyId);
        ApplyPlain(profile, request);
        ApplySecrets(profile, request);
        if (request.Id is null)
        {
            profile.WebhookSecret ??= secrets.Protect(EbillWebhookSecrets.Generate());
            await billers.AddAsync(profile, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.PresentAsync(profile, cancellationToken).ConfigureAwait(false);
    }

    private async Task CheckCompanyAsync(SaveEbillBillerCommand request, CancellationToken cancellationToken)
    {
        if (request.CompanyId is { HasValue: true, Value: { } companyId })
        {
            var company = await companies.GetByIdAsync(companyId, cancellationToken).ConfigureAwait(false);
            if (company is not { IsDeleted: false })
            {
                throw HubErrors.InvalidCompany();
            }
        }
    }

    private void ApplySecrets(EbillBillerProfile profile, SaveEbillBillerCommand request)
    {
        profile.ClientSecret = Protect(request.ClientSecret, profile.ClientSecret);
        profile.PrivateKeyPem = Protect(request.PrivateKeyPem, profile.PrivateKeyPem);
        profile.WebhookSecret = Protect(request.WebhookSecret, profile.WebhookSecret);
        if (request.SigningCertificatePem.HasValue)
        {
            profile.SigningCertificatePem = Protect(request.SigningCertificatePem, profile.SigningCertificatePem);
            profile.CertificateExpiresAt = request.SigningCertificatePem.Value is { } pem ? ExpiryOf(pem) : null;
        }
    }

    private string? Protect(Optional<string?> value, string? current)
    {
        var protectedValue = value.Value is { Length: > 0 } text ? secrets.Protect(text) : null;
        return value.HasValue ? protectedValue : current;
    }
}

// <copyright file="SaveDocumentSigningSettingsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.DocumentTrust;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>
/// Handles <see cref="SaveDocumentSigningSettingsCommand"/>: owners and administrators choose the driver; a certificate is checked against its
/// private key and must not have expired, and the certificate, key and passphrase are stored protected. The local driver keeps no certificate.
/// </summary>
/// <param name="settings">The signing settings.</param>
/// <param name="access">Who may do what.</param>
/// <param name="engine">The signature engine.</param>
/// <param name="secrets">The secret protector.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveDocumentSigningSettingsCommandHandler(
    IRepository<DocumentSigningSetting> settings,
    TrustAccess access,
    IDocumentSignatureEngine engine,
    ISecretProtector secrets,
    TrustAudit audit,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SaveDocumentSigningSettingsCommand, DocumentSigningSettingsDto>
{
    /// <inheritdoc/>
    public Task<DocumentSigningSettingsDto> Handle(SaveDocumentSigningSettingsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static Dictionary<string, object?> Describe(DocumentSigningSettingsDto view) => new(StringComparer.Ordinal)
    {
        ["driver"] = view.Driver,
        ["has_certificate"] = view.HasCertificate,
        ["certificate_expires_at"] = view.CertificateExpiresAt,
    };

    private async Task<DocumentSigningSettingsDto> HandleCoreAsync(SaveDocumentSigningSettingsCommand request, CancellationToken cancellationToken)
    {
        _ = await access.RequireManagerAsync(cancellationToken).ConfigureAwait(false);
        var now = clock.UtcNow;
        var rows = await settings.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var setting = rows.OrderBy(r => r.CreatedAt).ThenBy(r => r.Id).FirstOrDefault();
        var before = DocumentSigningSettingsPresenter.Present(setting, now);
        var isNew = setting is null;
        setting ??= new DocumentSigningSetting();
        if (string.Equals(request.Driver, SigningDrivers.Cades, StringComparison.Ordinal))
        {
            var passphrase = string.IsNullOrEmpty(request.Passphrase) ? null : request.Passphrase;
            var info = Inspect(request, passphrase, now);
            setting.Driver = SigningDrivers.Cades;
            setting.Certificate = secrets.Protect(request.Certificate!);
            setting.PrivateKey = secrets.Protect(request.PrivateKey!);
            setting.Passphrase = passphrase is null ? null : secrets.Protect(passphrase);
            setting.CertificateExpiresAt = info.NotAfter;
        }
        else
        {
            setting.Driver = SigningDrivers.Local;
            setting.Certificate = null;
            setting.PrivateKey = null;
            setting.Passphrase = null;
            setting.CertificateExpiresAt = null;
        }

        if (isNew)
        {
            await settings.AddAsync(setting, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            settings.Update(setting);
        }

        var after = DocumentSigningSettingsPresenter.Present(setting, now);
        await audit.AppendSigningSettingsAsync(setting, Describe(before), Describe(after), cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return after;
    }

    private SigningCertificateInfo Inspect(SaveDocumentSigningSettingsCommand request, string? passphrase, DateTime now)
    {
        SigningCertificateInfo info;
        try
        {
            info = engine.Inspect(request.Certificate!, request.PrivateKey!, passphrase);
        }
        catch (DocumentSigningException exception)
        {
            throw RequestValidationException.ForField("certificate", exception.Message);
        }

        return info.NotAfter <= now
            ? throw RequestValidationException.ForField("certificate", "The certificate has expired.")
            : info;
    }
}

// <copyright file="SaveAccountCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using AutoMapper;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.CertifiedMail;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// Handles <see cref="SaveAccountCommand"/>.
/// </summary>
/// <param name="accounts">The mailboxes.</param>
/// <param name="secrets">The secret protector.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SaveAccountCommandHandler(
    IRepository<CertifiedMailAccount> accounts,
    ISecretProtector secrets,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<SaveAccountCommand, AccountDto>
{
    /// <inheritdoc/>
    public Task<AccountDto> Handle(SaveAccountCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string CertificateSubject(string pem)
    {
        try
        {
            using var certificate = X509Certificate2.CreateFromPem(pem);
            var subject = certificate.Subject;
            return subject.Length > 255 ? subject[..255] : subject;
        }
        catch (CryptographicException)
        {
            throw CertifiedMailErrors.CertificateInvalid();
        }
    }

    private static void Endpoints(CertifiedMailAccount account, SaveAccountCommand request)
    {
        // The preset fills what the request leaves empty, on creation or when a preset is chosen.
        var preset = request.Id is null || request.Preset.Value is not null ? MailboxPresets.Find(account.Preset) : null;
        account.ImapHost = request.ImapHost.Value ?? preset?.ImapHost ?? (request.ImapHost.HasValue ? null : account.ImapHost);
        account.SmtpHost = request.SmtpHost.Value ?? preset?.SmtpHost ?? (request.SmtpHost.HasValue ? null : account.SmtpHost);
        account.ImapPort = request.ImapPort.Value ?? (preset is null ? (int?)null : MailboxPresets.ImapPort) ?? (request.ImapPort.HasValue ? null : account.ImapPort);
        account.SmtpPort = request.SmtpPort.Value ?? (preset is null ? (int?)null : MailboxPresets.SmtpPort) ?? (request.SmtpPort.HasValue ? null : account.SmtpPort);
        account.ImapEncryption = request.ImapEncryption.Value ?? account.ImapEncryption;
        account.SmtpEncryption = request.SmtpEncryption.Value ?? account.SmtpEncryption;
    }

    private void Secrets(CertifiedMailAccount account, SaveAccountCommand request)
    {
        if (!string.IsNullOrEmpty(request.Password.Value))
        {
            account.PasswordProtected = secrets.Protect(request.Password.Value);
        }

        if (!string.IsNullOrEmpty(request.ApiKey.Value))
        {
            account.ApiKeyProtected = secrets.Protect(request.ApiKey.Value);
        }

        if (!string.IsNullOrEmpty(request.OrganizationCertificate.Value))
        {
            account.OrganizationCertificateSubject = CertificateSubject(request.OrganizationCertificate.Value);
            account.OrganizationCertificateProtected = secrets.Protect(request.OrganizationCertificate.Value);
        }
    }

    private async Task<AccountDto> HandleCoreAsync(SaveAccountCommand request, CancellationToken cancellationToken)
    {
        var account = request.Id is { } id
            ? await accounts.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw CertifiedMailErrors.AccountNotFound()
            : new CertifiedMailAccount();
        account.Preset = request.Preset.Value ?? account.Preset;
        account.ProviderType = request.ProviderType.Value
            ?? (request.Id is null || request.Preset.Value is not null ? MailboxPresets.Find(request.Preset.Value)?.ProviderType : null)
            ?? account.ProviderType;
        account.Jurisdiction = CertifiedMailVocabulary.JurisdictionOf(account.ProviderType);
        account.Name = request.Name.Value ?? account.Name;
#pragma warning disable CA1308 // Addresses are stored lower case.
        account.Address = request.Address.Value?.Trim().ToLowerInvariant() ?? account.Address;
#pragma warning restore CA1308
        var address = account.Address;
        var own = account.Id;
        if (await accounts.AnyAsync(a => a.Address == address && a.Id != own, cancellationToken).ConfigureAwait(false))
        {
            throw CertifiedMailErrors.AddressTaken();
        }

        Endpoints(account, request);
        Secrets(account, request);
        account.Username = request.Username.HasValue ? request.Username.Value : account.Username;
        account.ApiBaseUrl = request.ApiBaseUrl.HasValue ? request.ApiBaseUrl.Value : account.ApiBaseUrl;
        if (request.ComplianceFlags.Value is { } flags)
        {
            account.ComplianceZertes = flags.GetValueOrDefault("zertes");
            account.ComplianceOelLp = flags.GetValueOrDefault("oel_lp");
            account.ComplianceSchkg = flags.GetValueOrDefault("schkg");
            account.ComplianceLp = flags.GetValueOrDefault("lp");
        }

        account.PollingIntervalMinutes = request.PollingIntervalMinutes.Value ?? account.PollingIntervalMinutes;
        account.DefaultAssigneeUserId = request.DefaultAssigneeUserId.HasValue ? request.DefaultAssigneeUserId.Value : account.DefaultAssigneeUserId;
        account.DefaultAssigneeRole = request.DefaultAssigneeRole.HasValue ? request.DefaultAssigneeRole.Value : account.DefaultAssigneeRole;
        account.AutoArchive = request.AutoArchive.Value ?? account.AutoArchive;
        account.IsActive = request.IsActive.Value ?? account.IsActive;
        if (request.Id is null)
        {
            await accounts.AddAsync(account, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<AccountDto>(account);
    }
}

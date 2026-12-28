// <copyright file="IssueCustomsCertificateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sdi.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Customs.OriginCertificates;

/// <summary>Handles <see cref="IssueCustomsCertificateCommand"/>.</summary>
/// <param name="evaluator">The origin evaluation.</param>
/// <param name="store">The certificates.</param>
/// <param name="certificates">The certificate repository.</param>
/// <param name="declarations">The declarations.</param>
/// <param name="addresses">The addresses of the customers.</param>
/// <param name="composer">The customs settings.</param>
/// <param name="tenantLock">The lock that keeps numbers and valid certificates unique.</param>
/// <param name="tenantProvider">The active company.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class IssueCustomsCertificateCommandHandler(
    CustomsCertificateEvaluator evaluator,
    CustomsCertificateStore store,
    IRepository<CustomsOriginCertificate> certificates,
    IRepository<CustomsDeclaration> declarations,
    IRepository<ContactAddress> addresses,
    CustomsMessageComposer composer,
    ISdiProgressiveSequence tenantLock,
    ITenantProvider tenantProvider,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<IssueCustomsCertificateCommand, CustomsCertificateDto>
{
    private const int DescriptionNameMax = 40;

    /// <inheritdoc/>
    public Task<CustomsCertificateDto> Handle(IssueCustomsCertificateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string? Address(params string?[] parts)
    {
        var text = string.Join(", ", parts.Select(p => p?.Trim()).Where(p => !string.IsNullOrEmpty(p)));
        return text.Length == 0 ? null : text;
    }

    private static IReadOnlyList<CustomsCertificateLineDto> Goods(IssueCustomsCertificateCommand request, CustomsCertificateSource source)
    {
        var overrides = (request.Lines.Value ?? []).ToDictionary(l => l.InvoiceItemId!.Value);
        var goods = CustomsCertificateRules.Propose(source.Items, source.Evaluation.ExporterCountry, overrides);
        if (overrides.Keys.Any(id => goods.All(g => g.InvoiceItemId != id)))
        {
            throw CustomsErrors.InvalidReference("lines");
        }

        if (goods.Count == 0)
        {
            throw CustomsErrors.NoPreferentialLines();
        }

        var missing = goods.Where(g => g.HsCode is null).Select(g => g.Description[..Math.Min(g.Description.Length, DescriptionNameMax)]).ToList();

        return missing.Count == 0 ? goods : throw CustomsErrors.TariffCodeMissing(string.Join(", ", missing));
    }

    private async Task<CustomsCertificateDto> HandleCoreAsync(IssueCustomsCertificateCommand request, CancellationToken cancellationToken)
    {
        await tenantLock.LockAsync(tenantProvider.TenantId.GetValueOrDefault(), cancellationToken).ConfigureAwait(false);
        var source = await evaluator.EvaluateAsync(request.InvoiceId.Value!.Value, cancellationToken).ConfigureAwait(false);
        var type = request.CertificateType.Value!;
        if (!CustomsCertificateRules.Allows(type, source.Evaluation))
        {
            throw source.Agreement is null
                ? CustomsErrors.NoTradeAgreement()
                : CustomsErrors.CertificateTypeNotProvided(source.Agreement.Code, CustomsOriginCertificateTypes.ProofCode(type));
        }

        var declarationId = request.DeclarationId.Value;
        if (declarationId is { } declaration && !await declarations.AnyAsync(d => d.Id == declaration, cancellationToken).ConfigureAwait(false))
        {
            throw CustomsErrors.InvalidReference("declaration_id");
        }

        var goods = Goods(request, source);
        var invoiceId = source.Invoice.Id;
        if (await certificates.AnyAsync(c => c.InvoiceId == invoiceId && c.CertificateType == type && c.Status == CustomsOriginCertificateStatuses.Issued, cancellationToken).ConfigureAwait(false))
        {
            throw CustomsErrors.CertificateExists(CustomsOriginCertificateTypes.ProofCode(type));
        }

        var issuedOn = request.IssuedOn.Value ?? DateOnly.FromDateTime(clock.UtcNow);
        var number = await NumberAsync(request.CertificateNumber.Value, type, issuedOn.Year, cancellationToken).ConfigureAwait(false);
        var settings = await composer.SettingsAsync(cancellationToken).ConfigureAwait(false);
        var certificate = new CustomsOriginCertificate
        {
            CertificateType = type,
            CertificateNumber = number,
            InvoiceId = invoiceId,
            DeclarationId = declarationId,
            FreeTradeAgreementId = source.Agreement?.Id,
            AgreementCode = source.Agreement?.Code,
            ExporterName = source.Tenant.LegalName,
            ExporterAddress = Address(settings.DeclarantStreet, $"{settings.DeclarantPostalCode} {settings.DeclarantCity}", settings.DeclarantCountry),
            ExporterCountry = source.Evaluation.ExporterCountry,
            ExporterIdentifier = source.Evaluation.AuthorizationNumber ?? settings.TraderIdentificationNumber ?? source.Tenant.EoriNumber ?? source.Tenant.UidNumber,
            ConsigneeName = source.Consignee?.DisplayName ?? string.Empty,
            ConsigneeAddress = await ConsigneeAddressAsync(source.Consignee, cancellationToken).ConfigureAwait(false),
            ConsigneeCountry = source.Evaluation.ImporterCountry,
            OriginCountry = source.Evaluation.ExporterCountry,
            DestinationCountry = source.Evaluation.ImporterCountry,
            TransportDetails = request.TransportDetails.Value,
            Remarks = request.Remarks.Value,
            InvoiceNumber = source.Invoice.InvoiceNumber,
            InvoiceDate = source.Invoice.Date,
            Currency = source.Invoice.Currency,
            IssuingAuthority = request.IssuingAuthority.Value!,
            IssuingPlace = request.IssuingPlace.Value,
            IssuedOn = issuedOn,
            ValidFrom = issuedOn,
            ValidUntil = issuedOn.AddMonths(CustomsCertificateRules.ValidityMonths),
            Evaluation = JsonSerializer.Serialize(CustomsCertificateEvaluator.Present(source.Evaluation)),
        };
        var lines = await store.AddAsync(certificate, goods, cancellationToken).ConfigureAwait(false);

        // Saved before presenting, so that the answer carries the creation time.
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return store.Present(certificate, lines);
    }

    private async Task<string> NumberAsync(string? requested, string type, int year, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(requested))
        {
            return await store.NextNumberAsync(type, year, cancellationToken).ConfigureAwait(false);
        }

        var taken = await certificates.AnyAsync(c => c.CertificateNumber == requested, cancellationToken).ConfigureAwait(false);
        return taken
            ? throw RequestValidationException.ForField("certificate_number", "The certificate number has already been taken.")
            : requested;
    }

    private async Task<string?> ConsigneeAddressAsync(Contact? consignee, CancellationToken cancellationToken)
    {
        if (consignee is null)
        {
            return null;
        }

        var contactId = consignee.Id;
        var address = (await addresses.ListAsync(a => a.ContactId == contactId, cancellationToken).ConfigureAwait(false))
            .OrderBy(a => string.Equals(a.Type, ContactAddressTypes.Billing, StringComparison.Ordinal) ? 0 : 1)
            .ThenBy(a => a.Id)
            .FirstOrDefault();
        return address is null
            ? null
            : Address($"{address.Street} {address.HouseNumber}", $"{address.PostalCode} {address.City}", address.Country);
    }
}

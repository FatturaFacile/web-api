// <copyright file="ReplaceCustomsCertificateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sdi.Common;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Customs.OriginCertificates;

/// <summary>Handles <see cref="ReplaceCustomsCertificateCommand"/>.</summary>
/// <param name="store">The certificates.</param>
/// <param name="tenantLock">The lock that keeps numbers unique and two changes apart.</param>
/// <param name="tenantProvider">The active company.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ReplaceCustomsCertificateCommandHandler(
    CustomsCertificateStore store,
    ISdiProgressiveSequence tenantLock,
    ITenantProvider tenantProvider,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ReplaceCustomsCertificateCommand, CustomsCertificateDto>
{
    /// <inheritdoc/>
    public Task<CustomsCertificateDto> Handle(ReplaceCustomsCertificateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static CustomsCertificateLineDto Copy(CustomsOriginCertificateLine line) => new()
    {
        InvoiceItemId = line.InvoiceItemId,
        Description = line.Description,
        HsCode = line.HsCode,
        OriginCriterion = line.OriginCriterion,
        OriginCriterionDetail = line.OriginCriterionDetail,
        CountryOfOrigin = line.CountryOfOrigin,
        Quantity = line.Quantity,
        Unit = line.Unit,
        GrossWeightKg = line.GrossWeightKg,
        Value = line.Value,
    };

    private async Task<CustomsCertificateDto> HandleCoreAsync(ReplaceCustomsCertificateCommand request, CancellationToken cancellationToken)
    {
        await tenantLock.LockAsync(tenantProvider.TenantId.GetValueOrDefault(), cancellationToken).ConfigureAwait(false);
        var old = await store.RequireIssuedAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var goods = await store.LinesAsync(old.Id, cancellationToken).ConfigureAwait(false);
        var issuedOn = request.IssuedOn.Value ?? DateOnly.FromDateTime(clock.UtcNow);
        var copy = new CustomsOriginCertificate
        {
            CertificateType = old.CertificateType,
            CertificateNumber = await store.NextNumberAsync(old.CertificateType, issuedOn.Year, cancellationToken).ConfigureAwait(false),
            InvoiceId = old.InvoiceId,
            DeclarationId = old.DeclarationId,
            FreeTradeAgreementId = old.FreeTradeAgreementId,
            AgreementCode = old.AgreementCode,
            ExporterName = old.ExporterName,
            ExporterAddress = old.ExporterAddress,
            ExporterCountry = old.ExporterCountry,
            ExporterIdentifier = old.ExporterIdentifier,
            ConsigneeName = old.ConsigneeName,
            ConsigneeAddress = old.ConsigneeAddress,
            ConsigneeCountry = old.ConsigneeCountry,
            OriginCountry = old.OriginCountry,
            DestinationCountry = old.DestinationCountry,
            InvoiceNumber = old.InvoiceNumber,
            InvoiceDate = old.InvoiceDate,
            Currency = old.Currency,
            Evaluation = old.Evaluation,
            TransportDetails = request.TransportDetails.Or(old.TransportDetails),
            Remarks = request.Remarks.Or(old.Remarks),
            IssuingAuthority = request.IssuingAuthority.Or(old.IssuingAuthority)!,
            IssuingPlace = request.IssuingPlace.Or(old.IssuingPlace),
            IssuedOn = issuedOn,
            ValidFrom = issuedOn,
            ValidUntil = issuedOn.AddMonths(CustomsCertificateRules.ValidityMonths),
            ReplacesId = old.Id,
        };
        var lines = await store.AddAsync(copy, [.. goods.Select(Copy)], cancellationToken).ConfigureAwait(false);

        old.Status = CustomsOriginCertificateStatuses.Replaced;
        old.ReplacedById = copy.Id;
        old.CancelledAt = clock.UtcNow;
        old.CancellationReason = request.Reason.Value;

        // Saved before presenting, so that the answer carries the creation time.
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return store.Present(copy, lines);
    }
}

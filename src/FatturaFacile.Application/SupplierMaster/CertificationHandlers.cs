// <copyright file="CertificationHandlers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Procurement.Suppliers;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>The certificate vault (Laravel "CertificationService"); every change is audited and re-rates the supplier.</summary>
/// <param name="access">The supplier access.</param>
/// <param name="vault">The vault.</param>
/// <param name="documents">The documents.</param>
/// <param name="rating">The rating.</param>
/// <param name="audit">The audit ledger.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CertificationHandlers(
    SupplierAccess access,
    SupplierVault vault,
    IRepository<SupplierDocument> documents,
    VendorRatingService rating,
    SupplierComplianceAudit audit,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<GetSupplierCertificationsQuery, CertificationVaultDto>,
      IRequestHandler<AddCertificationCommand, SupplierCertificationDto>,
      IRequestHandler<UpdateCertificationCommand, SupplierCertificationDto>,
      IRequestHandler<VerifyCertificationCommand, SupplierCertificationDto>,
      IRequestHandler<RemoveCertificationCommand>
{
    /// <inheritdoc/>
    public Task<CertificationVaultDto> Handle(GetSupplierCertificationsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return GetSupplierCertificationsCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<SupplierCertificationDto> Handle(AddCertificationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return AddCertificationCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<SupplierCertificationDto> Handle(UpdateCertificationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return UpdateCertificationCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<SupplierCertificationDto> Handle(VerifyCertificationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return VerifyCertificationCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task Handle(RemoveCertificationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return RemoveCertificationCoreAsync(request, cancellationToken);
    }

    private async Task<(Supplier Supplier, SupplierDocument Document)> RequireAsync(Guid id, CancellationToken cancellationToken)
    {
        var document = await documents.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw SupplierMasterErrors.CertificationMissing();
        var supplier = await access.RequireEditableAsync(document.SupplierId, cancellationToken).ConfigureAwait(false);
        return (supplier, document);
    }

    private async Task<SupplierCertificationDto> CommitAsync(Supplier supplier, SupplierDocument document, string action, CancellationToken cancellationToken)
    {
        var values = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["supplier_id"] = supplier.Id,
            ["document_type"] = document.DocumentType,
            ["expires_at"] = document.ExpiresAt,
            ["verification_status"] = document.VerificationStatus,
        };
        await audit.RecordAsync(action, nameof(SupplierDocument), document.Id, values, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        _ = await rating.RecalculateAsync(supplier, "certification_changed", force: false, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var today = await vault.TodayAsync(cancellationToken).ConfigureAwait(false);
        return SupplierCertificationDto.From(document, today);
    }

    private async Task<CertificationVaultDto> GetSupplierCertificationsCoreAsync(GetSupplierCertificationsQuery request, CancellationToken cancellationToken)
    {
        var supplier = await access.RequireAsync(request.SupplierId, cancellationToken).ConfigureAwait(false);
        var state = await vault.ReadAsync(supplier, cancellationToken).ConfigureAwait(false);
        var today = await vault.TodayAsync(cancellationToken).ConfigureAwait(false);
        var id = supplier.Id;
        var held = await documents.ListAsync(d => d.SupplierId == id, cancellationToken).ConfigureAwait(false);
        var data = held
            .OrderBy(d => d.DocumentType, StringComparer.Ordinal)
            .ThenByDescending(d => d.ExpiresAt)
            .Select(d => SupplierCertificationDto.From(d, today))
            .ToList();
        return new CertificationVaultDto(data, state.Matrix, state.BlockingIssues, state.Country);
    }

    private async Task<SupplierCertificationDto> AddCertificationCoreAsync(AddCertificationCommand request, CancellationToken cancellationToken)
    {
        var input = request.Input;
        var supplier = await access.RequireEditableAsync(request.SupplierId, cancellationToken).ConfigureAwait(false);
        var type = input.DocumentType!;
        var profile = await vault.ProfileAsync(supplier.Id, cancellationToken).ConfigureAwait(false);
        var country = input.CountryCode?.ToUpperInvariant() ?? CertificationRules.Country(profile?.CountryCode, supplier.VatNumber);
        var expires = input.ExpiresAt
            ?? (input.IssuedAt is { } issued && SupplierMasterRules.DefaultValidityMonths(type) is { } months ? issued.AddMonths(months) : null);
        var document = new SupplierDocument(supplier.Id, type);
        document.Describe(input.CertificateNumber, input.IssuedAt, expires, input.IsMandatory ?? false, input.AttachmentId, input.Notes);
        document.Certify(country, input.IssuingAuthority, input.IsBlocking ?? false);
        await documents.AddAsync(document, cancellationToken).ConfigureAwait(false);
        return await CommitAsync(supplier, document, "SUPPLIER_CERTIFICATION_ADDED", cancellationToken).ConfigureAwait(false);
    }

    private async Task<SupplierCertificationDto> UpdateCertificationCoreAsync(UpdateCertificationCommand request, CancellationToken cancellationToken)
    {
        var input = request.Input;
        var (supplier, document) = await RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var before = document.ExpiresAt;
        if (input.DocumentType is { } type)
        {
            document.Retype(type);
        }

        document.Describe(
            input.CertificateNumber ?? document.Reference,
            input.IssuedAt ?? document.IssuedAt,
            input.ExpiresAt ?? document.ExpiresAt,
            input.IsMandatory ?? document.IsMandatory,
            input.AttachmentId ?? document.AttachmentId,
            input.Notes ?? document.Notes);
        document.Certify(
            input.CountryCode?.ToUpperInvariant() ?? document.CountryCode,
            input.IssuingAuthority ?? document.IssuingAuthority,
            input.IsBlocking ?? document.IsBlocking);
        if (document.ExpiresAt != before)
        {
            document.Verify("pending", by: null, at: null);
        }

        documents.Update(document);
        return await CommitAsync(supplier, document, "SUPPLIER_CERTIFICATION_UPDATED", cancellationToken).ConfigureAwait(false);
    }

    private async Task<SupplierCertificationDto> VerifyCertificationCoreAsync(VerifyCertificationCommand request, CancellationToken cancellationToken)
    {
        var (supplier, document) = await RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        document.Verify(request.Status!, currentUser.UserId, clock.UtcNow);
        documents.Update(document);
        return await CommitAsync(supplier, document, "SUPPLIER_CERTIFICATION_VERIFIED", cancellationToken).ConfigureAwait(false);
    }

    private async Task RemoveCertificationCoreAsync(RemoveCertificationCommand request, CancellationToken cancellationToken)
    {
        var (supplier, document) = await RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        documents.Remove(document);
        _ = await CommitAsync(supplier, document, "SUPPLIER_CERTIFICATION_REMOVED", cancellationToken).ConfigureAwait(false);
    }
}

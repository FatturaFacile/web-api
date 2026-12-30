// <copyright file="GenerateDonorCertificatesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.DonorCertificates;

/// <summary>Handles <see cref="GenerateDonorCertificatesCommand"/>.</summary>
/// <param name="gate">The capability gate.</param>
/// <param name="donations">The donations.</param>
/// <param name="donors">The donors.</param>
/// <param name="certificates">The certificates.</param>
/// <param name="jurisdiction">The jurisdiction.</param>
/// <param name="sequence">The numbering.</param>
/// <param name="protector">The protector of the donor data.</param>
/// <param name="timeProvider">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class GenerateDonorCertificatesCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationDonation> donations,
    IRepository<AssociationDonor> donors,
    IRepository<AssociationDonorTaxCertificate> certificates,
    AssociationJurisdiction jurisdiction,
    IDocumentSequence sequence,
    ISecretProtector protector,
    TimeProvider timeProvider,
    IUnitOfWork unitOfWork)
    : IRequestHandler<GenerateDonorCertificatesCommand, GeneratedDonorCertificatesDto>
{
    private const string CertificateSequence = "association_donor_certificate";

    /// <inheritdoc/>
    public Task<GeneratedDonorCertificatesDto> Handle(GenerateDonorCertificatesCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GeneratedDonorCertificatesDto> HandleCoreAsync(GenerateDonorCertificatesCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireFinanceAsync(cancellationToken).ConfigureAwait(false);
        if (request.DonorIds is { Count: > 0 } wanted)
        {
            var distinct = wanted.Distinct().ToList();
            var found = await donors.ListAsync(d => distinct.Contains(d.Id), cancellationToken).ConfigureAwait(false);
            if (found.Count != distinct.Count)
            {
                throw RequestValidationException.ForField("donor_ids", "The selected donor_ids does not exist.");
            }
        }

        var year = request.Year!.Value;
        var pending = await PendingDonations.ListAsync(donations, year, donorId: null, cancellationToken).ConfigureAwait(false);
        var ids = pending.Select(d => d.DonorId!.Value).Distinct().ToList();
        var people = (await donors.ListAsync(d => ids.Contains(d.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(d => d.Id);
        var current = await jurisdiction.CurrentAsync(cancellationToken).ConfigureAwait(false);
        var settings = await jurisdiction.SettingsAsync(cancellationToken).ConfigureAwait(false);
        var issuedOn = request.IssuedOn ?? DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);
        var issued = new List<DonorCertificateDto>();
        var skipped = new List<SkippedDonorDto>();

        foreach (var group in pending.GroupBy(d => d.DonorId!.Value))
        {
            if (!people.TryGetValue(group.Key, out var donor) || request.DonorIds?.Contains(group.Key) == false)
            {
                continue;
            }

            var deductible = group.Where(d => d.IsTaxDeductible).Sum(d => d.Amount);
            if (deductible <= 0)
            {
                skipped.Add(new SkippedDonorDto(group.Key, "nothing_deductible"));
                continue;
            }

            if (string.Equals(current, AssociationJurisdiction.Italy, StringComparison.Ordinal) && donor.TaxCodeProtected is null)
            {
                skipped.Add(new SkippedDonorDto(group.Key, "tax_code_missing"));
                continue;
            }

            var holder = new DonorCertificateHolder(
                protector.Unprotect(donor.NameProtected),
                donor.TaxCodeProtected is null ? null : protector.Unprotect(donor.TaxCodeProtected),
                donor.AddressProtected is null ? null : protector.Unprotect(donor.AddressProtected));
            var certificate = new AssociationDonorTaxCertificate
            {
                DonorId = group.Key,
                FiscalYear = year,
                Jurisdiction = current,
                TotalDeductibleAmount = deductible,
                TotalNonDeductibleAmount = group.Where(d => !d.IsTaxDeductible).Sum(d => d.Amount),
                DonationsCount = group.Count(),
                IssuedOn = issuedOn,
                HolderProtected = protector.Protect(JsonSerializer.Serialize(holder)),
            };
            await IssueAsync(certificate, settings.CertificatePrefix, [.. group.Select(d => d.Id)], cancellationToken).ConfigureAwait(false);
            issued.Add(DonorCertificateDto.From(certificate, protector));
        }

        return new GeneratedDonorCertificatesDto(issued, skipped);
    }

    private async Task IssueAsync(AssociationDonorTaxCertificate certificate, string prefix, List<Guid> donationIds, CancellationToken cancellationToken)
    {
        var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        await using (transaction.ConfigureAwait(false))
        {
            // The number is reserved first: the lock of the sequence serialises concurrent issues before the donations are read again.
            var number = await sequence.NextAsync(CertificateSequence, certificate.FiscalYear, cancellationToken).ConfigureAwait(false);
            var open = await donations.ListAsync(d => donationIds.Contains(d.Id) && d.CertificateId == null, cancellationToken).ConfigureAwait(false);
            if (open.Count != donationIds.Count)
            {
                throw AssociationErrors.Conflict("association_finance.certificate_donations_changed", "The donations changed during the issue. Try again.");
            }

            certificate.SequentialNumber = number.SequentialNumber;
            certificate.CertificateNumber = string.Create(CultureInfo.InvariantCulture, $"{prefix}{certificate.FiscalYear}-{number.SequentialNumber:0000}");
            await certificates.AddAsync(certificate, cancellationToken).ConfigureAwait(false);
            foreach (var listed in open)
            {
                // Loaded tracked: the certificate guards against concurrent changes, so its stored value must be known on save
                var donation = await donations.GetByIdAsync(listed.Id, cancellationToken).ConfigureAwait(false) ?? listed;
                donation.CertificateId = certificate.Id;
            }

            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
        }
    }
}

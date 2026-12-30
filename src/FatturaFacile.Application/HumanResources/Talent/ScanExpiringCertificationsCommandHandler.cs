// <copyright file="ScanExpiringCertificationsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Talent;

/// <summary>Handles <see cref="ScanExpiringCertificationsCommand"/>: a certification is alerted once per change of status, so a daily scan does not repeat itself.</summary>
/// <param name="certifications">The certifications.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
public sealed class ScanExpiringCertificationsCommandHandler(IRepository<Certification> certifications, IUnitOfWork unitOfWork, TimeProvider clock)
    : IRequestHandler<ScanExpiringCertificationsCommand, CertificationScanDto>
{
    private static readonly string[] Watched = [CertificationStatuses.Active, CertificationStatuses.ExpiringSoon];

    /// <inheritdoc/>
    public Task<CertificationScanDto> Handle(ScanExpiringCertificationsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CertificationScanDto> HandleCoreAsync(ScanExpiringCertificationsCommand request, CancellationToken cancellationToken)
    {
        var now = clock.GetUtcNow().UtcDateTime;
        var today = DateOnly.FromDateTime(now);
        var horizon = today.AddDays(request.WithinDays.Or(fallback: null) ?? TrainingRules.DefaultExpiryHorizonDays);
        var due = await certifications.ListAsync(
            x => x.EmployeeId != null && x.ExpiryDate != null && x.ExpiryDate <= horizon && Watched.Contains(x.Status),
            cancellationToken).ConfigureAwait(false);
        var alerted = 0;
        foreach (var certification in due)
        {
            var status = certification.ExpiryDate!.Value < today ? CertificationStatuses.Expired : CertificationStatuses.ExpiringSoon;
            if (string.Equals(certification.Status, status, StringComparison.Ordinal) && certification.RenewalAlertSentAt is not null)
            {
                continue;
            }

            certification.Status = status;
            certification.RenewalAlertSentAt = now;
            certifications.Update(certification);
            alerted++;
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new CertificationScanDto { ExpiringCertificationsAlerted = alerted };
    }
}

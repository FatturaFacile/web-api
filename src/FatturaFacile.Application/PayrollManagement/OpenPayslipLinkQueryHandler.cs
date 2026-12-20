// <copyright file="OpenPayslipLinkQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>
/// Handles <see cref="OpenPayslipLinkQuery"/>. The link is found across the companies by the hash of its token; a link that is unknown, expired,
/// locked or opened with another birth date answers "not found", and five wrong birth dates lock the link.
/// </summary>
/// <param name="crossTenant">The reader of the links of every company.</param>
/// <param name="links">The links of the current company.</param>
/// <param name="payslips">The payslips.</param>
/// <param name="profiles">The employee profiles.</param>
/// <param name="presenter">The presenter of the payslips.</param>
/// <param name="tenant">The current company.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
public sealed class OpenPayslipLinkQueryHandler(
    ICrossTenantReader<PayrollPayslipLink> crossTenant,
    IRepository<PayrollPayslipLink> links,
    IRepository<PayrollPayslip> payslips,
    IRepository<PayrollEmployeeProfile> profiles,
    PayrollPayslipPresenter presenter,
    ITenantProvider tenant,
    IUnitOfWork unitOfWork,
    IDateTimeProvider clock) : IRequestHandler<OpenPayslipLinkQuery, PayrollPayslipDto>
{
    /// <inheritdoc/>
    public Task<PayrollPayslipDto> Handle(OpenPayslipLinkQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PayrollPayslipDto> HandleCoreAsync(OpenPayslipLinkQuery request, CancellationToken cancellationToken)
    {
        var token = request.Token?.Trim();
        if (string.IsNullOrEmpty(token))
        {
            throw PayrollErrors.PayslipLinkInvalid();
        }

        var hash = PayslipLinks.Hash(token);
        var found = await crossTenant.ListAsync(l => l.TokenHash == hash, cancellationToken).ConfigureAwait(false);
        if (found.Count == 0 || found[0].TenantId is not { } tenantId)
        {
            throw PayrollErrors.PayslipLinkInvalid();
        }

        tenant.SetTenant(tenantId);
        var link = await links.GetByIdAsync(found[0].Id, cancellationToken).ConfigureAwait(false) ?? throw PayrollErrors.PayslipLinkInvalid();
        var now = clock.UtcNow;
        if (link.ExpiresAt <= now || link.FailedAttempts >= PayrollPayslipLink.MaximumFailedAttempts)
        {
            throw PayrollErrors.PayslipLinkInvalid();
        }

        var profile = (await profiles.ListAsync(p => p.EmployeeId == link.EmployeeId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (profile?.BirthDate is not { } birthDate || birthDate != request.BirthDate)
        {
            link.FailedAttempts++;
            links.Update(link);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            throw PayrollErrors.PayslipLinkInvalid();
        }

        var payslip = await payslips.GetByIdAsync(link.PayslipId, cancellationToken).ConfigureAwait(false) ?? throw PayrollErrors.PayslipLinkInvalid();
        link.OpenedAt = now;
        link.FailedAttempts = 0;
        links.Update(link);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var presented = await presenter.PresentAsync([payslip], withLines: true, cancellationToken).ConfigureAwait(false);
        return presented[payslip.Id];
    }
}

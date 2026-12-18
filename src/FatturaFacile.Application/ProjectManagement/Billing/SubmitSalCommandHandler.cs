// <copyright file="SubmitSalCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>Handles <see cref="SubmitSalCommand"/>: only a draft certificate can be sent for approval.</summary>
/// <param name="projects">The projects.</param>
/// <param name="access">The management rights.</param>
/// <param name="sals">The SAL certificates of a project.</param>
/// <param name="certificates">The certificate store.</param>
/// <param name="journal">The audit trail.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SubmitSalCommandHandler(
    ProjectBook projects,
    PrjAccess access,
    SalBook sals,
    IRepository<PrjSalCertificate> certificates,
    PrjJournal journal,
    IUnitOfWork unitOfWork) : IRequestHandler<SubmitSalCommand, SalCertificateDto>
{
    /// <inheritdoc/>
    public Task<SalCertificateDto> Handle(SubmitSalCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SalCertificateDto> HandleCoreAsync(SubmitSalCommand request, CancellationToken cancellationToken)
    {
        var project = await projects.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        await access.EnsureCanManageAsync(project, cancellationToken).ConfigureAwait(false);
        var sal = await sals.RequireAsync(project.Id, request.SalId, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(sal.Status, PrjBillingVocabulary.SalDraft, StringComparison.Ordinal))
        {
            throw BillingErrors.SalInvalidTransition(sal.Status);
        }

        sal.Status = PrjBillingVocabulary.SalPendingApproval;
        certificates.Update(sal);
        await journal.RecordAsync(project, "sal_submitted", string.Create(CultureInfo.InvariantCulture, $"SAL {sal.SalNumber} sent to the customer for approval"), before: null, after: null, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return SalCertificateDto.From(sal);
    }
}

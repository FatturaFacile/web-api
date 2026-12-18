// <copyright file="CancelSalCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>Handles <see cref="CancelSalCommand"/>: a certificate that is open can be cancelled, an invoiced one cannot.</summary>
/// <param name="projects">The projects.</param>
/// <param name="access">The management rights.</param>
/// <param name="book">The billing contracts.</param>
/// <param name="sals">The SAL certificates of a project.</param>
/// <param name="certificates">The certificate store.</param>
/// <param name="contracts">The contract store.</param>
/// <param name="journal">The audit trail.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CancelSalCommandHandler(
    ProjectBook projects,
    PrjAccess access,
    BillingBook book,
    SalBook sals,
    IRepository<PrjSalCertificate> certificates,
    IRepository<PrjBillingContract> contracts,
    PrjJournal journal,
    IUnitOfWork unitOfWork) : IRequestHandler<CancelSalCommand, SalCertificateDto>
{
    /// <inheritdoc/>
    public Task<SalCertificateDto> Handle(CancelSalCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SalCertificateDto> HandleCoreAsync(CancelSalCommand request, CancellationToken cancellationToken)
    {
        var project = await projects.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        await access.EnsureCanManageAsync(project, cancellationToken).ConfigureAwait(false);
        var sal = await sals.RequireAsync(project.Id, request.SalId, cancellationToken).ConfigureAwait(false);
        var contract = await book.RequireAsync(project.Id, cancellationToken).ConfigureAwait(false);
        if (!PrjBillingVocabulary.OpenSalStatuses.Contains(sal.Status, StringComparer.Ordinal))
        {
            throw BillingErrors.SalInvalidTransition(sal.Status);
        }

        sal.Status = PrjBillingVocabulary.SalCancelled;
        sal.Notes = request.Reason.Value ?? sal.Notes;
        certificates.Update(sal);
        contract.AdvanceRecoupedAmount = Math.Max(0m, await book.AdvanceRecoupedAsync(contract, cancellationToken).ConfigureAwait(false) - sal.AdvanceDeductionAmount);
        contracts.Update(contract);
        await journal.RecordAsync(
            project,
            "sal_cancelled",
            string.Create(CultureInfo.InvariantCulture, $"SAL {sal.SalNumber} cancelled"),
            before: null,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["reason"] = request.Reason.Value },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return SalCertificateDto.From(sal);
    }
}

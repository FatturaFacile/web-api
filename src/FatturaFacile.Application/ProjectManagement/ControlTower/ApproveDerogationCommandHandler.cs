// <copyright file="ApproveDerogationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.ProjectManagement.Evm;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.ControlTower;

/// <summary>Handles <see cref="ApproveDerogationCommand"/>: only a pending derogation can be approved.</summary>
/// <param name="book">The projects.</param>
/// <param name="access">The management rights.</param>
/// <param name="derogations">The derogations.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
public sealed class ApproveDerogationCommandHandler(
    ProjectBook book,
    PrjAccess access,
    IRepository<PrjPoBudgetDerogation> derogations,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork,
    TimeProvider clock) : IRequestHandler<ApproveDerogationCommand, DerogationDto>
{
    /// <inheritdoc/>
    public Task<DerogationDto> Handle(ApproveDerogationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DerogationDto> HandleCoreAsync(ApproveDerogationCommand request, CancellationToken cancellationToken)
    {
        var project = await book.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        await access.EnsureCanManageAsync(project, cancellationToken).ConfigureAwait(false);
        var derogation = (await derogations.ListAsync(d => d.Id == request.DerogationId && d.ProjectId == project.Id, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            ?? throw EvmErrors.DerogationNotFound();
        if (!string.Equals(derogation.Status, PrjLedgerVocabulary.DerogationPending, StringComparison.Ordinal))
        {
            throw EvmErrors.ApproveOnlyPending(derogation.Status);
        }

        derogation.Status = PrjLedgerVocabulary.DerogationApproved;
        derogation.DecidedBy = currentUser.UserId;
        derogation.DecidedAt = clock.GetUtcNow().UtcDateTime;
        derogation.DecisionNotes = request.DecisionNotes.Value;
        derogations.Update(derogation);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return DerogationDto.From(derogation);
    }
}

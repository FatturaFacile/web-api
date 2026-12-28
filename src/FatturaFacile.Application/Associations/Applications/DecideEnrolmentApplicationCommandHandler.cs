// <copyright file="DecideEnrolmentApplicationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Applications;

/// <summary>Handles <see cref="DecideEnrolmentApplicationCommand"/>.</summary>
/// <param name="applications">The applications.</param>
/// <param name="decider">The decision.</param>
/// <param name="areaLinks">The area links.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DecideEnrolmentApplicationCommandHandler(
    IRepository<AssociationEnrolmentApplication> applications,
    AssociationApplicationDecider decider,
    AssociationAreaLinkSender areaLinks,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DecideEnrolmentApplicationCommand, EnrolmentApplicationDto>
{
    /// <inheritdoc/>
    public Task<EnrolmentApplicationDto> Handle(DecideEnrolmentApplicationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EnrolmentApplicationDto> HandleCoreAsync(DecideEnrolmentApplicationCommand request, CancellationToken cancellationToken)
    {
        var application = await applications.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Application not found.");
        if (application.Status is not (AssociationEnrolmentApplication.SubmittedStatus or AssociationEnrolmentApplication.PendingBoardStatus))
        {
            throw AssociationErrors.Conflict("associations.application_already_decided", "This application has already been decided.");
        }

        AssociationMember? welcomed;
        var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        await using (transaction.ConfigureAwait(false))
        {
            welcomed = await decider.DecideAsync(
                application.Id,
                request.Approved,
                currentUser.UserId,
                request.Reference ?? application.DecisionReference,
                request.Notes,
                cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
        }

        if (welcomed is not null)
        {
            await areaLinks.SendAsync(welcomed, cancellationToken).ConfigureAwait(false);
        }

        return EnrolmentApplicationMapping.ToDto(application);
    }
}

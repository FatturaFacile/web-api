// <copyright file="SubmitChangeRequestCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.HumanResources.Dossier;
using FatturaFacile.Application.HumanResources.SelfService;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.ChangeRequests;

/// <summary>Handles <see cref="SubmitChangeRequestCommand"/>.</summary>
/// <param name="own">The own record.</param>
/// <param name="requests">The change requests.</param>
/// <param name="views">The views.</param>
/// <param name="recorder">The audit recorder.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SubmitChangeRequestCommandHandler(
    OwnEmployee own,
    IRepository<ProfileChangeRequest> requests,
    ChangeRequestViews views,
    DossierRecorder recorder,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork) : IRequestHandler<SubmitChangeRequestCommand, ProfileChangeRequestDto>
{
    /// <inheritdoc/>
    public Task<ProfileChangeRequestDto> Handle(SubmitChangeRequestCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ProfileChangeRequestDto> HandleCoreAsync(SubmitChangeRequestCommand request, CancellationToken cancellationToken)
    {
        var employee = await own.GetAsync(cancellationToken).ConfigureAwait(false);
        var change = new ProfileChangeRequest
        {
            EmployeeId = employee.Id,
            RequestedByUserId = currentUser.UserId,
            FieldGroup = request.FieldGroup.Or(fallback: null) is { Length: > 0 } group ? group : "personal_details",
            ProposedPayload = views.Protect(request.ProposedPayload.Value!),
        };
        await requests.AddAsync(change, cancellationToken).ConfigureAwait(false);
        await recorder.AppendAsync("HR_PROFILE_CHANGE_REQUESTED", nameof(ProfileChangeRequest), change.Id, employee.Id, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return views.View(change, employee.FullName);
    }
}

// <copyright file="CancelOwnLeaveRequestCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Application.HumanResources.Leave;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.SelfService;

/// <summary>Handles <see cref="CancelOwnLeaveRequestCommand"/>: the request must be one of the own employee.</summary>
/// <param name="own">The own employee.</param>
/// <param name="requests">The requests.</param>
/// <param name="sender">The sender.</param>
public sealed class CancelOwnLeaveRequestCommandHandler(OwnEmployee own, IRepository<LeaveRequest> requests, ISender sender)
    : IRequestHandler<CancelOwnLeaveRequestCommand, LeaveRequestDto>
{
    /// <inheritdoc/>
    public Task<LeaveRequestDto> Handle(CancelOwnLeaveRequestCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LeaveRequestDto> HandleCoreAsync(CancelOwnLeaveRequestCommand request, CancellationToken cancellationToken)
    {
        var employee = await own.GetAsync(cancellationToken).ConfigureAwait(false);
        var found = await requests.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return found is null || found.EmployeeId != employee.Id
            ? throw HrErrors.LeaveRequestNotFound()
            : await sender.Send(new CancelLeaveRequestCommand { Id = request.Id, Reason = request.Reason }, cancellationToken).ConfigureAwait(false);
    }
}

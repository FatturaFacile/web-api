// <copyright file="SubmitOwnLeaveRequestCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Leave;
using MediatR;

namespace FatturaFacile.Application.HumanResources.SelfService;

/// <summary>Handles <see cref="SubmitOwnLeaveRequestCommand"/>: the request is booked in the leave book like any other.</summary>
/// <param name="own">The own employee.</param>
/// <param name="sender">The sender.</param>
public sealed class SubmitOwnLeaveRequestCommandHandler(OwnEmployee own, ISender sender)
    : IRequestHandler<SubmitOwnLeaveRequestCommand, LeaveRequestDto>
{
    /// <inheritdoc/>
    public Task<LeaveRequestDto> Handle(SubmitOwnLeaveRequestCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LeaveRequestDto> HandleCoreAsync(SubmitOwnLeaveRequestCommand request, CancellationToken cancellationToken)
    {
        var employee = await own.GetAsync(cancellationToken).ConfigureAwait(false);
        return await sender.Send(
            new SubmitLeaveRequestCommand
            {
                EmployeeId = new(employee.Id),
                LeaveTypeId = request.LeaveTypeId,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                TotalHours = request.TotalHours,
                Reason = request.Reason,
                MedicalCertificateRef = request.MedicalCertificateRef,
            },
            cancellationToken).ConfigureAwait(false);
    }
}

// <copyright file="CancelRequestCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Handles <see cref="CancelRequestCommand"/>: the employee of the request, or a user who decides leave requests, may cancel.</summary>
/// <param name="book">The request book.</param>
/// <param name="employees">The employees.</param>
/// <param name="views">The request views.</param>
/// <param name="secrets">The protector of the sensitive fields.</param>
/// <param name="actors">The actors.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CancelRequestCommandHandler(LmRequestBook book, IRepository<Employee> employees, LmRequestViews views, LmSecrets secrets, LmActors actors, IUnitOfWork unitOfWork)
    : IRequestHandler<CancelRequestCommand, LmRequestDto>
{
    private const string DefaultReason = "Cancelled";

    /// <inheritdoc/>
    public Task<LmRequestDto> Handle(CancelRequestCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LmRequestDto> HandleCoreAsync(CancelRequestCommand command, CancellationToken cancellationToken)
    {
        var leave = await book.RequestAsync(command.Id, cancellationToken).ConfigureAwait(false);
        var me = actors.RequireUserId();
        if (!await actors.CanDecideAsync(cancellationToken).ConfigureAwait(false)
            && !await employees.AnyAsync(x => x.Id == leave.EmployeeId && x.UserId == me, cancellationToken).ConfigureAwait(false))
        {
            throw LmErrors.Forbidden();
        }

        var reason = string.IsNullOrWhiteSpace(command.Reason) ? DefaultReason : command.Reason;
        await book.CancelAsync(leave, secrets.Protect(reason)!, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await views.ViewAsync(leave, cancellationToken).ConfigureAwait(false);
    }
}

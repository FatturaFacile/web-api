// <copyright file="GetRequestQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Handles <see cref="GetRequestQuery"/>.</summary>
/// <param name="book">The request book.</param>
/// <param name="employees">The employees.</param>
/// <param name="views">The request views.</param>
/// <param name="actors">The actors.</param>
public sealed class GetRequestQueryHandler(LmRequestBook book, IRepository<Employee> employees, LmRequestViews views, LmActors actors)
    : IRequestHandler<GetRequestQuery, LmRequestDto>
{
    /// <inheritdoc/>
    public Task<LmRequestDto> Handle(GetRequestQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LmRequestDto> HandleCoreAsync(GetRequestQuery query, CancellationToken cancellationToken)
    {
        var leave = await book.RequestAsync(query.Id, cancellationToken).ConfigureAwait(false);
        if (!await actors.IsManagerAsync(cancellationToken).ConfigureAwait(false))
        {
            var me = actors.RequireUserId();
            if (!await employees.AnyAsync(x => x.Id == leave.EmployeeId && x.UserId == me, cancellationToken).ConfigureAwait(false))
            {
                throw LmErrors.Forbidden();
            }
        }

        return await views.ViewAsync(leave, cancellationToken).ConfigureAwait(false);
    }
}

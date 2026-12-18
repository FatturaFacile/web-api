// <copyright file="GetTimeBankBalanceQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.WorkingTime;
using MediatR;

namespace FatturaFacile.Application.HumanResources.TimeBank;

/// <summary>Handles <see cref="GetTimeBankBalanceQuery"/>: everybody reads their own balance, the managers anybody's.</summary>
/// <param name="actors">The actors.</param>
/// <param name="book">The time bank.</param>
public sealed class GetTimeBankBalanceQueryHandler(TimeActors actors, TimeBankBook book) : IRequestHandler<GetTimeBankBalanceQuery, TimeBankBalanceDto>
{
    /// <inheritdoc/>
    public Task<TimeBankBalanceDto> Handle(GetTimeBankBalanceQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TimeBankBalanceDto> HandleCoreAsync(GetTimeBankBalanceQuery request, CancellationToken cancellationToken)
    {
        var employeeId = request.EmployeeId ?? actors.RequireUserId();
        await actors.EnsureCanReachAsync(employeeId, cancellationToken).ConfigureAwait(false);
        await actors.EnsureMemberAsync(employeeId, cancellationToken).ConfigureAwait(false);
        return await book.BalanceAsync(employeeId, asOf: null, cancellationToken).ConfigureAwait(false);
    }
}

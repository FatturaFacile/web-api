// <copyright file="TakeTimeBankTimeOffCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Domain.HumanResources;
using MediatR;

namespace FatturaFacile.Application.HumanResources.TimeBank;

/// <summary>Handles <see cref="TakeTimeBankTimeOffCommand"/>: only the managers of the working time book time off.</summary>
/// <param name="actors">The actors.</param>
/// <param name="book">The time bank.</param>
/// <param name="mapper">The mapper.</param>
public sealed class TakeTimeBankTimeOffCommandHandler(TimeActors actors, TimeBankBook book, IMapper mapper) : IRequestHandler<TakeTimeBankTimeOffCommand, TimeBankEntryDto>
{
    /// <inheritdoc/>
    public Task<TimeBankEntryDto> Handle(TakeTimeBankTimeOffCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TimeBankEntryDto> HandleCoreAsync(TakeTimeBankTimeOffCommand request, CancellationToken cancellationToken)
    {
        await actors.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var employeeId = request.EmployeeId.Value!.Value;
        await actors.EnsureMemberAsync(employeeId, cancellationToken).ConfigureAwait(false);
        var date = request.Date.Value!.Value;
        var entry = await book.WriteAsync(employeeId, date, () => TakeAsync(request, employeeId, date, cancellationToken), cancellationToken).ConfigureAwait(false);
        return mapper.Map<TimeBankEntryDto>(entry);
    }

    private async Task<TimeBankEntry> TakeAsync(TakeTimeBankTimeOffCommand request, Guid employeeId, DateOnly date, CancellationToken cancellationToken)
    {
        var minutes = request.Minutes.Value!.Value;
        var balance = await book.BalanceAsync(employeeId, date, cancellationToken).ConfigureAwait(false);
        if (balance.BalanceMinutes < minutes)
        {
            throw TimeBankErrors.InsufficientBalance();
        }

        var line = new TimeBankLine(employeeId, TimeBankEntryTypes.TimeOffDebit, -minutes, date, Reason: request.Reason.Value);
        return await book.AppendAsync(line, cancellationToken).ConfigureAwait(false);
    }
}

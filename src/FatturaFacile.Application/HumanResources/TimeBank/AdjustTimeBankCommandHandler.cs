// <copyright file="AdjustTimeBankCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Domain.HumanResources;
using MediatR;

namespace FatturaFacile.Application.HumanResources.TimeBank;

/// <summary>Handles <see cref="AdjustTimeBankCommand"/>: only the managers of the working time adjust a bank.</summary>
/// <param name="actors">The actors.</param>
/// <param name="book">The time bank.</param>
/// <param name="mapper">The mapper.</param>
public sealed class AdjustTimeBankCommandHandler(TimeActors actors, TimeBankBook book, IMapper mapper) : IRequestHandler<AdjustTimeBankCommand, TimeBankEntryDto>
{
    /// <inheritdoc/>
    public Task<TimeBankEntryDto> Handle(AdjustTimeBankCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TimeBankEntryDto> HandleCoreAsync(AdjustTimeBankCommand request, CancellationToken cancellationToken)
    {
        await actors.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var employeeId = request.EmployeeId.Value!.Value;
        await actors.EnsureMemberAsync(employeeId, cancellationToken).ConfigureAwait(false);
        var date = request.Date.Or(fallback: null) ?? book.Today;
        var line = new TimeBankLine(employeeId, TimeBankEntryTypes.Adjustment, request.Minutes.Value!.Value, date, Reason: request.Reason.Value);
        var entry = await book.WriteAsync(employeeId, date, () => book.AppendAsync(line, cancellationToken), cancellationToken).ConfigureAwait(false);
        return mapper.Map<TimeBankEntryDto>(entry);
    }
}

// <copyright file="OpenTimeBankCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.TimeBank;

/// <summary>Handles <see cref="OpenTimeBankCommand"/>: only the managers of the working time open a bank.</summary>
/// <param name="actors">The actors.</param>
/// <param name="book">The time bank.</param>
/// <param name="entries">The ledger.</param>
/// <param name="mapper">The mapper.</param>
public sealed class OpenTimeBankCommandHandler(TimeActors actors, TimeBankBook book, IRepository<TimeBankEntry> entries, IMapper mapper) : IRequestHandler<OpenTimeBankCommand, TimeBankEntryDto>
{
    /// <inheritdoc/>
    public Task<TimeBankEntryDto> Handle(OpenTimeBankCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TimeBankEntryDto> HandleCoreAsync(OpenTimeBankCommand request, CancellationToken cancellationToken)
    {
        await actors.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var employeeId = request.EmployeeId.Value!.Value;
        await actors.EnsureMemberAsync(employeeId, cancellationToken).ConfigureAwait(false);
        var asOf = request.AsOf.Value!.Value;
        var entry = await book.WriteAsync(employeeId, asOf, () => OpenAsync(request, employeeId, asOf, cancellationToken), cancellationToken).ConfigureAwait(false);
        return mapper.Map<TimeBankEntryDto>(entry);
    }

    private async Task<TimeBankEntry> OpenAsync(OpenTimeBankCommand request, Guid employeeId, DateOnly asOf, CancellationToken cancellationToken)
    {
        if (await entries.AnyAsync(x => x.UserId == employeeId && x.EntryType == TimeBankEntryTypes.Opening, cancellationToken).ConfigureAwait(false))
        {
            throw TimeBankErrors.OpeningExists();
        }

        var line = new TimeBankLine(employeeId, TimeBankEntryTypes.Opening, request.Minutes.Value!.Value, asOf, Reason: request.Reason.Value);
        return await book.AppendAsync(line, cancellationToken).ConfigureAwait(false);
    }
}

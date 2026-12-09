// <copyright file="RecordDailyCheckCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AdventureParks.DailyChecks;

/// <summary>
/// Handles <see cref="RecordDailyCheckCommand"/>.
/// </summary>
/// <param name="checks">The checks.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RecordDailyCheckCommandHandler(IRepository<DailyCourseCheck> checks, IUnitOfWork unitOfWork)
    : IRequestHandler<RecordDailyCheckCommand, DailyCheckDto>
{
    /// <inheritdoc/>
    public Task<DailyCheckDto> Handle(RecordDailyCheckCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DailyCheckDto> HandleCoreAsync(RecordDailyCheckCommand command, CancellationToken cancellationToken)
    {
        var check = new DailyCourseCheck(command.CheckDate!.Value, command.CheckedByName!)
        {
            Signature = command.Signature,
            Notes = command.Notes,
        };
        check.Record([.. command.Items!.Select(item => new DailyCheckItem(item.Key!, item.Ok!.Value, item.Notes))]);

        await checks.AddAsync(check, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return DailyCheckDto.From(check);
    }
}

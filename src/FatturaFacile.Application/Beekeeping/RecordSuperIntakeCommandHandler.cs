// <copyright file="RecordSuperIntakeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Beekeeping;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Handles <see cref="RecordSuperIntakeCommand"/>.
/// </summary>
/// <param name="intakes">The intakes.</param>
/// <param name="apiaries">The apiaries.</param>
/// <param name="guard">The withdrawal guard.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RecordSuperIntakeCommandHandler(
    IRepository<SuperIntake> intakes,
    IRepository<Apiary> apiaries,
    WithdrawalGuard guard,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RecordSuperIntakeCommand, SuperIntakeDto>
{
    /// <inheritdoc/>
    public Task<SuperIntakeDto> Handle(RecordSuperIntakeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SuperIntakeDto> HandleCoreAsync(RecordSuperIntakeCommand request, CancellationToken cancellationToken)
    {
        var apiaryId = request.ApiaryId!.Value;
        if (!await apiaries.AnyAsync(a => a.Id == apiaryId, cancellationToken).ConfigureAwait(false))
        {
            throw BeekeepingErrors.UnknownApiary();
        }

        var harvestedOn = request.HarvestedOn!.Value;
        await guard.EnsureCanHarvestAsync(apiaryId, harvestedOn, cancellationToken).ConfigureAwait(false);

        var intake = new SuperIntake
        {
            ApiaryId = apiaryId,
            HarvestedOn = harvestedOn,
            BotanicalOrigin = request.BotanicalOrigin!,
            SupersCount = request.SupersCount!.Value,
            GrossWeightKg = request.GrossWeightKg!.Value,
            NetWeightKg = request.NetWeightKg!.Value,
            Notes = request.Notes,
        };
        await intakes.AddAsync(intake, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return HoneyViews.ToIntakeView(intake);
    }
}

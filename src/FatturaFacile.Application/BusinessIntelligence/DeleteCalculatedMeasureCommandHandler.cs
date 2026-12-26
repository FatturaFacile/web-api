// <copyright file="DeleteCalculatedMeasureCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BusinessIntelligence;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Deletes a calculated measure.</summary>
/// <param name="measures">The calculated measures.</param>
public sealed class DeleteCalculatedMeasureCommandHandler(IRepository<BiCalculatedMeasure> measures)
    : IRequestHandler<DeleteCalculatedMeasureCommand, Unit>
{
    /// <inheritdoc />
    public Task<Unit> Handle(DeleteCalculatedMeasureCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteCalculatedMeasureCommand request, CancellationToken cancellationToken)
    {
        var measure = await measures.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw BiErrors.CalculatedMeasureNotFound();
        measures.Remove(measure);
        return Unit.Value;
    }
}

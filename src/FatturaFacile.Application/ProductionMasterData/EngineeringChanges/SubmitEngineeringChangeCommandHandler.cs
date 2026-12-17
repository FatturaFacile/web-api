// <copyright file="SubmitEngineeringChangeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionMasterData.EngineeringChanges;

/// <summary>Submits a draft change.</summary>
/// <param name="workflow">The change workflow.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SubmitEngineeringChangeCommandHandler(EngineeringChangeWorkflow workflow, IUnitOfWork unitOfWork)
    : IRequestHandler<SubmitEngineeringChangeCommand, EngineeringChangeDto>
{
    /// <inheritdoc/>
    public Task<EngineeringChangeDto> Handle(SubmitEngineeringChangeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EngineeringChangeDto> HandleCoreAsync(SubmitEngineeringChangeCommand request, CancellationToken cancellationToken)
    {
        var change = await workflow.RequireAsync(request.Id, ManufacturingEngineeringChange.Draft, cancellationToken).ConfigureAwait(false);
        workflow.Submit(change);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return workflow.Describe(change);
    }
}

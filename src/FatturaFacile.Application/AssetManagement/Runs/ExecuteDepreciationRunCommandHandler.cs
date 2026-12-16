// <copyright file="ExecuteDepreciationRunCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AssetManagement.Runs;

/// <summary>
/// Handles <see cref="ExecuteDepreciationRunCommand"/> (Laravel "DepreciationController::executeRun"). Two requests that race for the same
/// period are told apart by the unique index of the runs: the loser answers like a repeated request.
/// </summary>
/// <param name="engine">The depreciation engine.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ExecuteDepreciationRunCommandHandler(DepreciationEngine engine, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<ExecuteDepreciationRunCommand, DepreciationRunDto>
{
    /// <inheritdoc/>
    public Task<DepreciationRunDto> Handle(ExecuteDepreciationRunCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DepreciationRunDto> HandleCoreAsync(ExecuteDepreciationRunCommand request, CancellationToken cancellationToken)
    {
        var parameters = DepreciationRunRequest.From(request);
        var outcome = await engine.ExecuteAsync(parameters, cancellationToken).ConfigureAwait(false);
        try
        {
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (UniqueConstraintViolationException)
        {
            throw AssetManagementErrors.DepreciationRunExists(parameters.PeriodCode, parameters.LedgerType);
        }

        return mapper.Map<DepreciationRunDto>(outcome.Run);
    }
}

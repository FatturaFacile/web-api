// <copyright file="DeleteFiscalParameterCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AgentCommissions.Common;
using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AgentCommissions.FiscalParameters;

/// <summary>
/// Handles <see cref="DeleteFiscalParameterCommand"/>.
/// </summary>
/// <param name="parameters">The fiscal parameters.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteFiscalParameterCommandHandler(IRepository<FiscalParameter> parameters, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteFiscalParameterCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteFiscalParameterCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteFiscalParameterCommand command, CancellationToken cancellationToken)
    {
        var parameter = await parameters.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false);
        if (parameter?.IsOverride != true)
        {
            throw AgentCommissionsErrors.FiscalParameter();
        }

        parameters.Remove(parameter);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}

// <copyright file="SaveFiscalParameterCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AgentCommissions.FiscalParameters;

/// <summary>
/// Handles <see cref="SaveFiscalParameterCommand"/> (Laravel "AgentRegistryService::saveFiscalOverride").
/// </summary>
/// <param name="parameters">The fiscal parameters.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveFiscalParameterCommandHandler(IRepository<FiscalParameter> parameters, IUnitOfWork unitOfWork)
    : IRequestHandler<SaveFiscalParameterCommand, FiscalParameterDto>
{
    /// <inheritdoc/>
    public Task<FiscalParameterDto> Handle(SaveFiscalParameterCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FiscalParameterDto> HandleCoreAsync(SaveFiscalParameterCommand command, CancellationToken cancellationToken)
    {
        var code = command.Code.Value!;
        var mandate = command.MandateType.Value;
        var year = command.Year.Value;
        var value = command.Value.Value is { } sent ? CommissionMath.Round(sent, FiscalParameterDto.ValueScale) : (decimal?)null;

        // The visible rows are the ones of the company and the statutory defaults; only a row with a tenant is an override.
        var found = (await parameters
                .ListAsync(p => p.TenantId != null && p.Code == code && p.MandateType == mandate && p.Year == year, cancellationToken)
                .ConfigureAwait(false))
            .OrderBy(p => p.Id.ToString(), StringComparer.Ordinal)
            .FirstOrDefault();
        var parameter = found is null ? null : await parameters.GetByIdAsync(found.Id, cancellationToken).ConfigureAwait(false);
        if (parameter is null)
        {
            parameter = new FiscalParameter(code, mandate, year);
            await parameters.AddAsync(parameter, cancellationToken).ConfigureAwait(false);
        }

        parameter.SetValues(value, command.Payload.Value);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return FiscalParameterDto.From(parameter);
    }
}

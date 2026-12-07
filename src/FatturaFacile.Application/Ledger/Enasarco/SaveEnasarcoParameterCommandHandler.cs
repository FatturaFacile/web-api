// <copyright file="SaveEnasarcoParameterCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Enasarco;

/// <summary>
/// Handles <see cref="SaveEnasarcoParameterCommand"/>: needs accounting access (Laravel policy "calculate"); the parameters of the
/// year and agent type are created, or replaced when they exist.
/// </summary>
/// <param name="access">The accounting access check.</param>
/// <param name="parameters">The parameter repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveEnasarcoParameterCommandHandler(LedgerAccountingAccess access, IRepository<EnasarcoParameter> parameters, IUnitOfWork unitOfWork)
    : IRequestHandler<SaveEnasarcoParameterCommand, EnasarcoParameterDto>
{
    /// <inheritdoc/>
    public Task<EnasarcoParameterDto> Handle(SaveEnasarcoParameterCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EnasarcoParameterDto> HandleCoreAsync(SaveEnasarcoParameterCommand request, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var year = request.Year.GetValueOrDefault();
        var type = request.AgentType!;
        var existing = (await parameters.ListAsync(p => p.Year == year && p.AgentType == type, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var parameter = existing ?? new EnasarcoParameter(year, type);
        parameter.Apply(
            request.RatePercent.GetValueOrDefault(),
            request.AgentSharePercent.GetValueOrDefault(),
            request.AnnualCeiling.GetValueOrDefault(),
            request.MinimumContribution.GetValueOrDefault(),
            request.Source!);
        if (existing is null)
        {
            await parameters.AddAsync(parameter, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            parameters.Update(parameter);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return EnasarcoParameterDto.From(parameter);
    }
}

// <copyright file="SaveDimensionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Dimensions;

/// <summary>
/// Handles <see cref="SaveDimensionCommand"/>: a new center is active unless the request says otherwise; a change only touches the
/// fields that were sent.
/// </summary>
/// <param name="costCenters">The cost center repository.</param>
/// <param name="profitCenters">The profit center repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveDimensionCommandHandler(IRepository<CostCenter> costCenters, IRepository<ProfitCenter> profitCenters, IUnitOfWork unitOfWork)
    : IRequestHandler<SaveDimensionCommand, DimensionDto>
{
    /// <inheritdoc/>
    public Task<DimensionDto> Handle(SaveDimensionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return request.Kind == DimensionKind.CostCenter
            ? SaveAsync(request, costCenters, (code, name) => new CostCenter(code, name), LedgerErrors.CostCenterMissing, cancellationToken)
            : SaveAsync(request, profitCenters, (code, name) => new ProfitCenter(code, name), LedgerErrors.ProfitCenterMissing, cancellationToken);
    }

    private async Task<DimensionDto> SaveAsync<T>(
        SaveDimensionCommand command,
        IRepository<T> repository,
        Func<string, string, T> create,
        Func<EntityNotFoundException> missing,
        CancellationToken cancellationToken)
        where T : class, IAnalysisDimension
    {
        var code = command.Code.Value;
        var name = command.Name.Value;
        var isActive = command.IsActive.Value;
        T center;
        if (command.Id is { } id)
        {
            center = await repository.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw missing();
            center.Apply(code, name, isActive);
        }
        else
        {
            center = create(code ?? string.Empty, name ?? string.Empty);
            center.Apply(code: null, name: null, isActive);
            await repository.AddAsync(center, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return DimensionDto.From(center);
    }
}

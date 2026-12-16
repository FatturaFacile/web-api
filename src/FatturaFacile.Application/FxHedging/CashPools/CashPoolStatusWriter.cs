// <copyright file="CashPoolStatusWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.FxHedging.Common;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.FxHedging;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.FxHedging.CashPools;

/// <summary>Moves a pool that is not closed to the suspended or the closed status (Laravel "CashPoolService::setStatus").</summary>
/// <param name="reader">The pool reader.</param>
/// <param name="pools">The pools.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CashPoolStatusWriter(CashPoolReader reader, IRepository<FxCashPool> pools, IUnitOfWork unitOfWork, IMapper mapper)
{
    /// <summary>Sets the status of a pool and saves it.</summary>
    /// <param name="id">The pool.</param>
    /// <param name="status">The new status.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The pool with its new status.</returns>
    /// <exception cref="EntityNotFoundException">The pool does not exist.</exception>
    /// <exception cref="BusinessRuleViolationException">The pool is closed.</exception>
    public async Task<CashPoolDto> SetAsync(Guid id, string status, CancellationToken cancellationToken)
    {
        var pool = await reader.FindAsync(id, cancellationToken).ConfigureAwait(false);
        if (string.Equals(pool.Status, FxPoolStatuses.Closed, StringComparison.Ordinal))
        {
            throw FxHedgingErrors.PoolClosed();
        }

        pool.Status = status;
        pools.Update(pool);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<CashPoolDto>(pool);
    }
}

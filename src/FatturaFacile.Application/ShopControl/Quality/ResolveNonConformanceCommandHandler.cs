// <copyright file="ResolveNonConformanceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ShopControl.Quality;

/// <summary>Handles <see cref="ResolveNonConformanceCommand"/>.</summary>
/// <param name="nonConformances">The non-conformances.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="currentUser">The user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ResolveNonConformanceCommandHandler(
    IRepository<ManufacturingNonConformance> nonConformances,
    IMapper mapper,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<ResolveNonConformanceCommand, ProductionNonConformanceDto>
{
    /// <inheritdoc/>
    public Task<ProductionNonConformanceDto> Handle(ResolveNonConformanceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ProductionNonConformanceDto> HandleCoreAsync(ResolveNonConformanceCommand request, CancellationToken cancellationToken)
    {
        var found = await nonConformances.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw ShopControlErrors.NonConformanceNotFound();
        if (!string.Equals(found.Status, "open", StringComparison.Ordinal))
        {
            throw ShopControlErrors.NonConformanceClosed(found.NcNumber);
        }

        found.Disposition = request.Disposition.Value!;
        found.CorrectiveAction = request.CorrectiveAction.Value;
        found.Status = "closed";
        found.ResolvedBy = currentUser.UserId;
        found.ResolvedAt = clock.UtcNow;
        nonConformances.Update(found);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ProductionNonConformanceDto>(found);
    }
}

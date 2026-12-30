// <copyright file="DeleteBenchmarkCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TransferPricing;
using MediatR;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Handles <see cref="DeleteBenchmarkCommand"/>.</summary>
/// <param name="corridors">The benchmark studies.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteBenchmarkCommandHandler(IRepository<BenchmarkCorridor> corridors, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteBenchmarkCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteBenchmarkCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteBenchmarkCommand request, CancellationToken cancellationToken)
    {
        var corridor = await corridors.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw TransferPricingErrors.CorridorNotFound();
        if (corridor.TenantId is null)
        {
            throw TransferPricingErrors.GlobalReadOnly();
        }

        corridors.Remove(corridor);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}

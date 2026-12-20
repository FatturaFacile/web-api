// <copyright file="DeletePagoPaConfigCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PagoPaEbillHub;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PagoPa;

/// <summary>Handles <see cref="DeletePagoPaConfigCommand"/>.</summary>
/// <param name="store">The configurations.</param>
/// <param name="configs">The configurations, to remove one.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeletePagoPaConfigCommandHandler(PagoPaConfigStore store, IRepository<PagoPaIntermediaryConfig> configs, IUnitOfWork unitOfWork)
    : IRequestHandler<DeletePagoPaConfigCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeletePagoPaConfigCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeletePagoPaConfigCommand request, CancellationToken cancellationToken)
    {
        var config = await store.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        configs.Remove(config);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}

// <copyright file="DeleteHiveCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Beekeeping;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Handles <see cref="DeleteHiveCommand"/>.
/// </summary>
/// <param name="hives">The hives.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteHiveCommandHandler(IRepository<Hive> hives, IUnitOfWork unitOfWork) : IRequestHandler<DeleteHiveCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteHiveCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteHiveCommand request, CancellationToken cancellationToken)
    {
        var hive = await hives.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw BeekeepingErrors.HiveNotFound();
        hives.Remove(hive);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}

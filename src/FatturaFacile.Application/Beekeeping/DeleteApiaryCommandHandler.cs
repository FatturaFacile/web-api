// <copyright file="DeleteApiaryCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Beekeeping;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Handles <see cref="DeleteApiaryCommand"/>.
/// </summary>
/// <param name="apiaries">The apiaries.</param>
/// <param name="hives">The hives.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteApiaryCommandHandler(IRepository<Apiary> apiaries, IRepository<Hive> hives, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteApiaryCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteApiaryCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteApiaryCommand request, CancellationToken cancellationToken)
    {
        var id = request.Id;
        var apiary = await apiaries.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw BeekeepingErrors.ApiaryNotFound();
        if (await hives.AnyAsync(h => h.ApiaryId == id, cancellationToken).ConfigureAwait(false))
        {
            throw BeekeepingErrors.ApiaryHasHives();
        }

        apiaries.Remove(apiary);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}

// <copyright file="DeleteCmmsSparePartCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Cmms;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Cmms.SpareParts;

/// <summary>Handles <see cref="DeleteCmmsSparePartCommand"/>.</summary>
/// <param name="book">The spare part reader.</param>
/// <param name="spareParts">The spare parts.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteCmmsSparePartCommandHandler(CmmsSparePartBook book, IRepository<CmmsSparePart> spareParts, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteCmmsSparePartCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteCmmsSparePartCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteCmmsSparePartCommand request, CancellationToken cancellationToken)
    {
        spareParts.Remove(await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false));
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}

// <copyright file="UpdateCmmsSparePartCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Cmms;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Cmms.SpareParts;

/// <summary>Handles <see cref="UpdateCmmsSparePartCommand"/>.</summary>
/// <param name="book">The spare part reader.</param>
/// <param name="spareParts">The spare parts.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateCmmsSparePartCommandHandler(CmmsSparePartBook book, IRepository<CmmsSparePart> spareParts, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateCmmsSparePartCommand, CmmsSparePartDto>
{
    /// <inheritdoc/>
    public Task<CmmsSparePartDto> Handle(UpdateCmmsSparePartCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CmmsSparePartDto> HandleCoreAsync(UpdateCmmsSparePartCommand request, CancellationToken cancellationToken)
    {
        var part = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        await book.ApplyAsync(part, request, cancellationToken).ConfigureAwait(false);
        spareParts.Update(part);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(part, cancellationToken).ConfigureAwait(false);
    }
}

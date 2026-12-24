// <copyright file="SubmitOssReturnCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TaxEngine;
using MediatR;

namespace FatturaFacile.Application.TaxEngine;

/// <summary>Handles <see cref="SubmitOssReturnCommand"/>.</summary>
/// <param name="store">The returns.</param>
/// <param name="returns">The returns repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SubmitOssReturnCommandHandler(OssReturnStore store, IRepository<TaxEngineOssReturn> returns, IUnitOfWork unitOfWork)
    : IRequestHandler<SubmitOssReturnCommand, OssReturnDto>
{
    /// <inheritdoc/>
    public Task<OssReturnDto> Handle(SubmitOssReturnCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OssReturnDto> HandleCoreAsync(SubmitOssReturnCommand request, CancellationToken cancellationToken)
    {
        var row = await store.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(row.Status, OssReturnStatuses.Exported, StringComparison.Ordinal))
        {
            throw TaxEngineErrors.ReturnNotExported();
        }

        row.Status = OssReturnStatuses.Submitted;
        returns.Update(row);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await store.PresentAsync(row, cancellationToken).ConfigureAwait(false);
    }
}

// <copyright file="CreateBatchCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using MediatR;

namespace FatturaFacile.Application.DebtCollection.Batches;

/// <summary>Handles <see cref="CreateBatchCommand"/>.</summary>
/// <param name="dispatcher">The batch dispatcher.</param>
/// <param name="reader">The batch reader.</param>
public sealed class CreateBatchCommandHandler(BatchDispatcher dispatcher, BatchReader reader) : IRequestHandler<CreateBatchCommand, BatchDto>
{
    /// <inheritdoc/>
    public Task<BatchDto> Handle(CreateBatchCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BatchDto> HandleCoreAsync(CreateBatchCommand request, CancellationToken cancellationToken)
    {
        var batch = await dispatcher.CreateAsync(ClmValidation.ParseUuids(request.NoticeIds.Value), request.Channel.Value!, cancellationToken).ConfigureAwait(false);
        return await reader.PresentAsync(batch, cancellationToken).ConfigureAwait(false);
    }
}

// <copyright file="PreloadUsSalesTaxCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.UsTax;

/// <summary>
/// Handles <see cref="PreloadUsSalesTaxCommand"/>: needs accounting access (Laravel policy "manageSettings").
/// </summary>
/// <param name="access">The accounting access check.</param>
/// <param name="preload">The preload service.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class PreloadUsSalesTaxCommandHandler(LedgerAccountingAccess access, UsSalesTaxPreloadService preload, IUnitOfWork unitOfWork)
    : IRequestHandler<PreloadUsSalesTaxCommand, UsTaxPreloadDto>
{
    /// <inheritdoc/>
    public Task<UsTaxPreloadDto> Handle(PreloadUsSalesTaxCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<UsTaxPreloadDto> HandleCoreAsync(PreloadUsSalesTaxCommand request, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var result = await preload.PreloadAsync(request.States, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return result;
    }
}

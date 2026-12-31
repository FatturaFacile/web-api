// <copyright file="CancelCustomsDeclarationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Customs;

/// <summary>Handles <see cref="CancelCustomsDeclarationCommand"/>.</summary>
/// <param name="store">The declarations.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CancelCustomsDeclarationCommandHandler(CustomsDeclarationStore store, IUnitOfWork unitOfWork)
    : IRequestHandler<CancelCustomsDeclarationCommand, CustomsDeclarationDto>
{
    /// <inheritdoc/>
    public Task<CustomsDeclarationDto> Handle(CancelCustomsDeclarationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CustomsDeclarationDto> HandleCoreAsync(CancelCustomsDeclarationCommand request, CancellationToken cancellationToken)
    {
        var declaration = await store.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!CustomsDeclarationStatuses.IsEditable(declaration.Status))
        {
            throw CustomsErrors.DeclarationNotCancellable();
        }

        declaration.Status = CustomsDeclarationStatuses.Cancelled;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return store.Present(declaration, lines: null);
    }
}

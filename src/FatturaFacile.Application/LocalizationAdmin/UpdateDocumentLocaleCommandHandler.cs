// <copyright file="UpdateDocumentLocaleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Handles <see cref="UpdateDocumentLocaleCommand"/>.</summary>
/// <param name="store">The store.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateDocumentLocaleCommandHandler(DocumentLocaleStore store, IUnitOfWork unitOfWork) : IRequestHandler<UpdateDocumentLocaleCommand, DocumentLocaleDto>
{
    /// <inheritdoc/>
    public Task<DocumentLocaleDto> Handle(UpdateDocumentLocaleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DocumentLocaleDto> HandleCoreAsync(UpdateDocumentLocaleCommand request, CancellationToken cancellationToken)
    {
        var result = await store.AccessAsync(request.Type, request.Id, request.Locale, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return result;
    }
}

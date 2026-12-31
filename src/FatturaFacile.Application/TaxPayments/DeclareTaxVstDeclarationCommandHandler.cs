// <copyright file="DeclareTaxVstDeclarationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TaxPayments;
using MediatR;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Handles <see cref="DeclareTaxVstDeclarationCommand"/>.</summary>
/// <param name="store">The records.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeclareTaxVstDeclarationCommandHandler(TaxVstStore store, IUnitOfWork unitOfWork)
    : IRequestHandler<DeclareTaxVstDeclarationCommand, TaxVstDeclarationDto>
{
    /// <inheritdoc/>
    public Task<TaxVstDeclarationDto> Handle(DeclareTaxVstDeclarationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TaxVstDeclarationDto> HandleCoreAsync(DeclareTaxVstDeclarationCommand request, CancellationToken cancellationToken)
    {
        var declaration = await store.RequireDeclarationAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(declaration.Status, TaxVstStatuses.Draft, StringComparison.Ordinal))
        {
            throw TaxVstErrors.AlreadyDeclared();
        }

        declaration.Status = TaxVstStatuses.Declared;
        declaration.DeclaredAt = store.Now;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return store.Present(declaration);
    }
}

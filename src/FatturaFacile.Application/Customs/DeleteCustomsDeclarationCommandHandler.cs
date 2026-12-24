// <copyright file="DeleteCustomsDeclarationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Customs;

/// <summary>Handles <see cref="DeleteCustomsDeclarationCommand"/>.</summary>
/// <param name="store">The declarations.</param>
/// <param name="declarations">The declarations, to remove one.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteCustomsDeclarationCommandHandler(CustomsDeclarationStore store, IRepository<CustomsDeclaration> declarations, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteCustomsDeclarationCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteCustomsDeclarationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteCustomsDeclarationCommand request, CancellationToken cancellationToken)
    {
        var declaration = await store.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (declaration.SubmittedAt is not null)
        {
            throw CustomsErrors.DeclarationSubmitted();
        }

        declarations.Remove(declaration);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}

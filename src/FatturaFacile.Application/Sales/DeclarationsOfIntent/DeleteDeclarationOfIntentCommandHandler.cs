// <copyright file="DeleteDeclarationOfIntentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.DeclarationsOfIntent;

/// <summary>
/// Handles <see cref="DeleteDeclarationOfIntentCommand"/> (Laravel "DeclarationOfIntentController::destroy"): a declaration
/// whose ceiling was already consumed by invoices is a fiscal record and cannot be deleted.
/// </summary>
/// <param name="declarations">The declaration repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteDeclarationOfIntentCommandHandler(IRepository<DeclarationOfIntent> declarations, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteDeclarationOfIntentCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteDeclarationOfIntentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var declaration = await declarations.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(DeclarationOfIntent), id);
        declaration.EnsureDeletable();
        declarations.Remove(declaration);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}

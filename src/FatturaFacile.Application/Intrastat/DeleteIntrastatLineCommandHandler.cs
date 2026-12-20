// <copyright file="DeleteIntrastatLineCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Intrastat;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Intrastat;

/// <summary>Handles <see cref="DeleteIntrastatLineCommand"/>; a validated declaration goes back to draft.</summary>
/// <param name="store">The declarations and the lines.</param>
/// <param name="lines">The lines, to remove one.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteIntrastatLineCommandHandler(IntrastatDeclarationStore store, IRepository<IntrastatDeclarationLine> lines, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteIntrastatLineCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteIntrastatLineCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteIntrastatLineCommand request, CancellationToken cancellationToken)
    {
        var declaration = await store.RequireEditableAsync(request.DeclarationId, cancellationToken).ConfigureAwait(false);
        var line = await store.RequireLineAsync(declaration.Id, request.LineId, cancellationToken).ConfigureAwait(false);
        lines.Remove(line);
        IntrastatDeclarationStore.ReopenIfValidated(declaration);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}

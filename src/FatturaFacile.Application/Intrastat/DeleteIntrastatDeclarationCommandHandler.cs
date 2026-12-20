// <copyright file="DeleteIntrastatDeclarationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Intrastat;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Intrastat;

/// <summary>Handles <see cref="DeleteIntrastatDeclarationCommand"/>.</summary>
/// <param name="store">The declarations.</param>
/// <param name="declarations">The declarations, to remove one.</param>
/// <param name="lines">The lines, to remove them.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteIntrastatDeclarationCommandHandler(
    IntrastatDeclarationStore store,
    IRepository<IntrastatDeclaration> declarations,
    IRepository<IntrastatDeclarationLine> lines,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteIntrastatDeclarationCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteIntrastatDeclarationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteIntrastatDeclarationCommand request, CancellationToken cancellationToken)
    {
        var declaration = await store.RequireEditableAsync(request.Id, cancellationToken).ConfigureAwait(false);
        foreach (var row in await store.LinesOfAsync(declaration.Id, cancellationToken).ConfigureAwait(false))
        {
            var tracked = await lines.GetByIdAsync(row.Id, cancellationToken).ConfigureAwait(false);
            if (tracked is not null)
            {
                lines.Remove(tracked);
            }
        }

        declarations.Remove(declaration);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}

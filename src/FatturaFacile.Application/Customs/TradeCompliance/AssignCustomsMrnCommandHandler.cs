// <copyright file="AssignCustomsMrnCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Customs.TradeCompliance;

/// <summary>Handles <see cref="AssignCustomsMrnCommand"/>.</summary>
/// <param name="store">The declarations.</param>
/// <param name="declarations">The declarations, to check the number is free.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AssignCustomsMrnCommandHandler(CustomsDeclarationStore store, IRepository<CustomsDeclaration> declarations, IUnitOfWork unitOfWork)
    : IRequestHandler<AssignCustomsMrnCommand, CustomsDeclarationDto>
{
    /// <inheritdoc/>
    public Task<CustomsDeclarationDto> Handle(AssignCustomsMrnCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CustomsDeclarationDto> HandleCoreAsync(AssignCustomsMrnCommand request, CancellationToken cancellationToken)
    {
        var declaration = await store.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var number = Mrn.Normalize(request.Mrn.Value!);
        var id = declaration.Id;
        if (await declarations.AnyAsync(d => d.Id != id && d.Mrn == number, cancellationToken).ConfigureAwait(false))
        {
            throw RequestValidationException.ForField("mrn", "Another declaration already holds this MRN.");
        }

        declaration.Mrn = number;
        declaration.MrnVersion ??= 1;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return store.Present(declaration, lines: null);
    }
}

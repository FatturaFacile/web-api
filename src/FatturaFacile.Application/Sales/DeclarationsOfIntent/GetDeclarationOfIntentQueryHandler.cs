// <copyright file="GetDeclarationOfIntentQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.DeclarationsOfIntent;

/// <summary>
/// Handles <see cref="GetDeclarationOfIntentQuery"/>.
/// </summary>
/// <param name="declarations">The declaration repository.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetDeclarationOfIntentQueryHandler(IRepository<DeclarationOfIntent> declarations, IMapper mapper)
    : IRequestHandler<GetDeclarationOfIntentQuery, DeclarationOfIntentDto>
{
    /// <inheritdoc/>
    public Task<DeclarationOfIntentDto> Handle(GetDeclarationOfIntentQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<DeclarationOfIntentDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var declaration = await declarations.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(DeclarationOfIntent), id);
        return mapper.Map<DeclarationOfIntentDto>(declaration);
    }
}

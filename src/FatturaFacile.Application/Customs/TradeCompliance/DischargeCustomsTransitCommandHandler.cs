// <copyright file="DischargeCustomsTransitCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Customs.TradeCompliance;

/// <summary>Handles <see cref="DischargeCustomsTransitCommand"/>.</summary>
/// <param name="store">The declarations.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DischargeCustomsTransitCommandHandler(CustomsDeclarationStore store, IDateTimeProvider clock, IUnitOfWork unitOfWork)
    : IRequestHandler<DischargeCustomsTransitCommand, CustomsDeclarationDto>
{
    /// <inheritdoc/>
    public Task<CustomsDeclarationDto> Handle(DischargeCustomsTransitCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CustomsDeclarationDto> HandleCoreAsync(DischargeCustomsTransitCommand request, CancellationToken cancellationToken)
    {
        var declaration = await store.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (string.Equals(declaration.TransitDocumentType, CustomsTransitDocumentTypes.None, StringComparison.Ordinal))
        {
            throw CustomsErrors.NoTransitDocument();
        }

        declaration.TransitDischargedAt ??= clock.UtcNow;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return store.Present(declaration, lines: null);
    }
}

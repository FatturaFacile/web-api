// <copyright file="CreateRemittanceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.CollectionRemittances.Remittances;

/// <summary>Handles <see cref="CreateRemittanceCommand"/>.</summary>
/// <param name="creator">The creator.</param>
public sealed class CreateRemittanceCommandHandler(RemittanceCreator creator) : IRequestHandler<CreateRemittanceCommand, RemittanceBatchDto>
{
    /// <inheritdoc/>
    public Task<RemittanceBatchDto> Handle(CreateRemittanceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return creator.CreateAsync(request.Input, cancellationToken);
    }
}

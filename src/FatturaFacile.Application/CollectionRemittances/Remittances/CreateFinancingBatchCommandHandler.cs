// <copyright file="CreateFinancingBatchCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.CollectionRemittances.Remittances;

/// <summary>Handles <see cref="CreateFinancingBatchCommand"/>; a financing takes the accounting mode of its type.</summary>
/// <param name="creator">The creator.</param>
public sealed class CreateFinancingBatchCommandHandler(RemittanceCreator creator) : IRequestHandler<CreateFinancingBatchCommand, RemittanceBatchDto>
{
    /// <inheritdoc/>
    public Task<RemittanceBatchDto> Handle(CreateFinancingBatchCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return creator.CreateAsync(request.Input with { AccountingMode = null }, cancellationToken);
    }
}

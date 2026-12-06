// <copyright file="GetPrivacyBreachQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Privacy.Compliance.Breaches;

/// <summary>
/// Handles <see cref="GetPrivacyBreachQuery"/>.
/// </summary>
/// <param name="breaches">The breach repository.</param>
/// <param name="assembler">The DTO assembler.</param>
public sealed class GetPrivacyBreachQueryHandler(IRepository<PrivacyDataBreach> breaches, PrivacyBreachAssembler assembler)
    : IRequestHandler<GetPrivacyBreachQuery, PrivacyDataBreachDto>
{
    /// <inheritdoc/>
    public Task<PrivacyDataBreachDto> Handle(GetPrivacyBreachQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<PrivacyDataBreachDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var breach = await breaches.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(PrivacyDataBreach), id);
        return assembler.ToDto(breach);
    }
}

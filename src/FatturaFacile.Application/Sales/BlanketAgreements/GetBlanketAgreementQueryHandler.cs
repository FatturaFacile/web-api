// <copyright file="GetBlanketAgreementQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.BlanketAgreements;

/// <summary>
/// Handles <see cref="GetBlanketAgreementQuery"/>.
/// </summary>
/// <param name="agreements">The agreement repository.</param>
/// <param name="assembler">The DTO assembler.</param>
public sealed class GetBlanketAgreementQueryHandler(IRepository<BlanketAgreement> agreements, BlanketAgreementAssembler assembler)
    : IRequestHandler<GetBlanketAgreementQuery, BlanketAgreementDto>
{
    /// <inheritdoc/>
    public Task<BlanketAgreementDto> Handle(GetBlanketAgreementQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<BlanketAgreementDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var agreement = await agreements.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(BlanketAgreement), id);
        return await assembler.AssembleAsync(agreement, cancellationToken).ConfigureAwait(false);
    }
}

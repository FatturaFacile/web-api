// <copyright file="GetSwissVatReturnQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SwissVat.Setup;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SwissVat;
using MediatR;

namespace FatturaFacile.Application.SwissVat.Returns;

/// <summary>
/// Handles <see cref="GetSwissVatReturnQuery"/>.
/// </summary>
/// <param name="returns">The return repository.</param>
public sealed class GetSwissVatReturnQueryHandler(IRepository<SwissVatReturn> returns)
    : IRequestHandler<GetSwissVatReturnQuery, SwissVatDeclarationDto>
{
    /// <inheritdoc/>
    public Task<SwissVatDeclarationDto> Handle(GetSwissVatReturnQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SwissVatDeclarationDto> HandleCoreAsync(GetSwissVatReturnQuery query, CancellationToken cancellationToken)
    {
        var swissReturn = await returns.GetByIdAsync(query.Id, cancellationToken).ConfigureAwait(false) ?? throw SwissVatRefusals.ReturnMissing();
        return SwissVatDeclarationDto.From(swissReturn);
    }
}

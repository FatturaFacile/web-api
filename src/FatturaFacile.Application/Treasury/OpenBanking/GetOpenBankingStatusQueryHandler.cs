// <copyright file="GetOpenBankingStatusQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Treasury.OpenBanking;

/// <summary>Handles <see cref="GetOpenBankingStatusQuery"/>.</summary>
/// <param name="gateway">The provider.</param>
public sealed class GetOpenBankingStatusQueryHandler(IOpenBankingGateway gateway) : IRequestHandler<GetOpenBankingStatusQuery, OpenBankingStatusDto>
{
    /// <inheritdoc/>
    public Task<OpenBankingStatusDto> Handle(GetOpenBankingStatusQuery request, CancellationToken cancellationToken) =>
        Task.FromResult(new OpenBankingStatusDto(gateway.Name, gateway.IsAvailable));
}

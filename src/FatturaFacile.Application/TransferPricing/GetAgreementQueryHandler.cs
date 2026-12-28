// <copyright file="GetAgreementQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Handles <see cref="GetAgreementQuery"/>.</summary>
/// <param name="views">The agreement views.</param>
public sealed class GetAgreementQueryHandler(AgreementViews views) : IRequestHandler<GetAgreementQuery, AgreementDto>
{
    /// <inheritdoc/>
    public Task<AgreementDto> Handle(GetAgreementQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AgreementDto> HandleCoreAsync(GetAgreementQuery request, CancellationToken cancellationToken)
    {
        var agreement = await views.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await views.ViewAsync(agreement, cancellationToken).ConfigureAwait(false);
    }
}

// <copyright file="GetRebateAgreementQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Rebates.Common;
using FatturaFacile.Domain.Rebates;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Rebates.Agreements;

/// <summary>
/// Handles <see cref="GetRebateAgreementQuery"/>.
/// </summary>
/// <param name="agreements">The agreements.</param>
/// <param name="reader">The agreement presenter.</param>
public sealed class GetRebateAgreementQueryHandler(IRepository<RebateAgreement> agreements, RebateAgreementReader reader)
    : IRequestHandler<GetRebateAgreementQuery, RebateAgreementDto>
{
    /// <inheritdoc/>
    public Task<RebateAgreementDto> Handle(GetRebateAgreementQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RebateAgreementDto> HandleCoreAsync(GetRebateAgreementQuery request, CancellationToken cancellationToken)
    {
        var agreement = await agreements.GetByIdAsync(request.AgreementId, cancellationToken).ConfigureAwait(false)
            ?? throw RebateErrors.AgreementNotFound();
        return (await reader.PresentAsync([agreement], withContributions: true, cancellationToken).ConfigureAwait(false))[0];
    }
}

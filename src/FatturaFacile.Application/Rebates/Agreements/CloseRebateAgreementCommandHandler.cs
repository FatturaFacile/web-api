// <copyright file="CloseRebateAgreementCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Rebates.Common;
using FatturaFacile.Domain.Rebates;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Rebates.Agreements;

/// <summary>
/// Handles <see cref="CloseRebateAgreementCommand"/> (Laravel "RebateAgreementService::close").
/// </summary>
/// <param name="agreements">The agreements.</param>
/// <param name="reader">The agreement presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CloseRebateAgreementCommandHandler(IRepository<RebateAgreement> agreements, RebateAgreementReader reader, IUnitOfWork unitOfWork)
    : IRequestHandler<CloseRebateAgreementCommand, RebateAgreementDto>
{
    /// <inheritdoc/>
    public Task<RebateAgreementDto> Handle(CloseRebateAgreementCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RebateAgreementDto> HandleCoreAsync(CloseRebateAgreementCommand command, CancellationToken cancellationToken)
    {
        var agreement = await agreements.GetByIdAsync(command.AgreementId, cancellationToken).ConfigureAwait(false)
            ?? throw RebateErrors.AgreementNotFound();
        if (!string.Equals(agreement.Status, RebateAgreementStatuses.Active, StringComparison.Ordinal))
        {
            throw RebateErrors.AgreementNotActive();
        }

        agreement.Close();
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await reader.PresentAsync([agreement], withContributions: false, cancellationToken).ConfigureAwait(false))[0];
    }
}

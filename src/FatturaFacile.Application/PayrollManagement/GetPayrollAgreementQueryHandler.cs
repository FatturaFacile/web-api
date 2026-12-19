// <copyright file="GetPayrollAgreementQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="GetPayrollAgreementQuery"/>.</summary>
/// <param name="finder">The agreement finder.</param>
public sealed class GetPayrollAgreementQueryHandler(PayrollAgreements finder) : IRequestHandler<GetPayrollAgreementQuery, PayrollCollectiveAgreementDto>
{
    /// <inheritdoc/>
    public Task<PayrollCollectiveAgreementDto> Handle(GetPayrollAgreementQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PayrollCollectiveAgreementDto> HandleCoreAsync(GetPayrollAgreementQuery request, CancellationToken cancellationToken)
    {
        var agreement = await finder.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await finder.WithLevelsAsync(agreement, cancellationToken).ConfigureAwait(false);
    }
}

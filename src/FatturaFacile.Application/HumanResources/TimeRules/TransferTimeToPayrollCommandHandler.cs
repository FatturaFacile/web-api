// <copyright file="TransferTimeToPayrollCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.TimeRules;

/// <summary>Handles <see cref="TransferTimeToPayrollCommand"/>.</summary>
/// <param name="transfer">The transfer.</param>
public sealed class TransferTimeToPayrollCommandHandler(PayrollTimeTransfer transfer) : IRequestHandler<TransferTimeToPayrollCommand, PayrollTransferDto>
{
    /// <inheritdoc/>
    public Task<PayrollTransferDto> Handle(TransferTimeToPayrollCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return transfer.TransferAsync(request.Year, request.Month, cancellationToken);
    }
}

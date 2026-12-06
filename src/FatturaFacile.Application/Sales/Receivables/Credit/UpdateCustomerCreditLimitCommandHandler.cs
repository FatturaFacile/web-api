// <copyright file="UpdateCustomerCreditLimitCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using MediatR;

namespace FatturaFacile.Application.Sales.Receivables.Credit;

/// <summary>
/// Handles <see cref="UpdateCustomerCreditLimitCommand"/> (Laravel "CustomerCreditService::updateCreditLimit"); only a credit
/// manager can change a limit.
/// </summary>
/// <param name="guard">The credit manager guard.</param>
/// <param name="evaluator">The customer credit evaluator.</param>
/// <param name="currentUser">The authenticated user.</param>
public sealed class UpdateCustomerCreditLimitCommandHandler(CreditManagerGuard guard, CustomerCreditEvaluator evaluator, ICurrentUserService currentUser)
    : IRequestHandler<UpdateCustomerCreditLimitCommand, CustomerCreditProfileDto>
{
    /// <inheritdoc/>
    public Task<CustomerCreditProfileDto> Handle(UpdateCustomerCreditLimitCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CustomerCreditProfileDto> HandleCoreAsync(UpdateCustomerCreditLimitCommand command, CancellationToken cancellationToken)
    {
        await guard.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var profile = await evaluator.UpdateCreditLimitAsync(command.CustomerId.Value!.Value, command.CreditLimit.Value!.Value, currentUser.UserId, cancellationToken).ConfigureAwait(false);
        return ReceivableProjection.ToDto(profile);
    }
}

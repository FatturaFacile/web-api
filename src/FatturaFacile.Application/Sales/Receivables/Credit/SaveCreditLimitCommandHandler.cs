// <copyright file="SaveCreditLimitCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Receivables.Credit;

/// <summary>
/// Handles <see cref="SaveCreditLimitCommand"/> (Laravel "CreditLimitService::create" and "update"); only a credit manager can
/// save a limit.
/// </summary>
/// <param name="guard">The credit manager guard.</param>
/// <param name="service">The credit limit service.</param>
/// <param name="currentUser">The authenticated user.</param>
public sealed class SaveCreditLimitCommandHandler(CreditManagerGuard guard, CreditLimitService service, ICurrentUserService currentUser)
    : IRequestHandler<SaveCreditLimitCommand, CreditLimitDto>
{
    /// <inheritdoc/>
    public Task<CreditLimitDto> Handle(SaveCreditLimitCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static CreditLimitTerms Apply(CreditLimitTerms current, SaveCreditLimitCommand command) => current with
    {
        Currency = command.Currency.Value ?? current.Currency,
        GrantedLimit = command.GrantedLimit.Value ?? current.GrantedLimit,
        InsuredLimit = command.InsuredLimit.Value ?? current.InsuredLimit,
        InsurerName = command.InsurerName.Or(current.InsurerName),
        PolicyNumber = command.PolicyNumber.Or(current.PolicyNumber),
        CoveragePercentage = command.CoveragePercentage.Value ?? current.CoveragePercentage,
        MaxOverdueDays = command.MaxOverdueDays.Or(current.MaxOverdueDays),
        OverdueToleranceAmount = command.OverdueToleranceAmount.Value ?? current.OverdueToleranceAmount,
        ReactionPolicy = command.ReactionPolicy.Value is { } policy ? ReceivablesWire.ParsePolicy(policy) : current.ReactionPolicy,
        ValidFrom = command.ValidFrom.Value ?? current.ValidFrom,
        ValidTo = command.ValidTo.Or(current.ValidTo),
        IsActive = command.IsActive.Value ?? current.IsActive,
        Notes = command.Notes.Or(current.Notes),
    };

    private async Task<CreditLimitDto> HandleCoreAsync(SaveCreditLimitCommand command, CancellationToken cancellationToken)
    {
        await guard.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        CreditLimit limit;
        if (command.Id is { } id)
        {
            limit = await service.UpdateAsync(id, current => Apply(current, command), currentUser.UserId, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            var blank = new CreditLimitTerms(
                "EUR",
                GrantedLimit: 0m,
                InsuredLimit: 0m,
                InsurerName: null,
                PolicyNumber: null,
                CoveragePercentage: 0m,
                MaxOverdueDays: null,
                OverdueToleranceAmount: 0m,
                CreditReactionPolicy.Warning,
                command.ValidFrom.Value!.Value,
                ValidTo: null,
                IsActive: true,
                Notes: null);
            limit = await service.CreateAsync(command.CustomerId.Value!.Value, Apply(blank, command), currentUser.UserId, cancellationToken).ConfigureAwait(false);
        }

        return ReceivableProjection.ToDto(limit);
    }
}

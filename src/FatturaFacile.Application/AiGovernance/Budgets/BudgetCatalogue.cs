// <copyright file="BudgetCatalogue.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.AiGovernance;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AiGovernance.Budgets;

/// <summary>
/// Reads the budgets of the company and checks the user a budget names.
/// </summary>
/// <param name="budgets">The budgets.</param>
/// <param name="memberships">The memberships.</param>
/// <param name="tenant">The current tenant.</param>
public sealed class BudgetCatalogue(IRepository<AiTokenBudget> budgets, IRepository<TenantMembership> memberships, ITenantProvider tenant)
{
    /// <summary>Gets a budget of the company.</summary>
    /// <param name="id">The budget.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The budget of the company.</returns>
    /// <exception cref="EntityNotFoundException">The budget does not exist in the company.</exception>
    public async Task<AiTokenBudget> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await budgets.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For("ai_token_budget", id);

    /// <summary>Gets the budgets of the company, the oldest first.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The budgets.</returns>
    public async Task<IReadOnlyList<AiTokenBudget>> AllAsync(CancellationToken cancellationToken) =>
        [.. (await budgets.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).OrderBy(b => b.CreatedAt).ThenBy(b => b.Id)];

    /// <summary>Requires the user of a budget to be a member of the company.</summary>
    /// <param name="userId">The user, when the budget names one.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the user is checked.</returns>
    /// <exception cref="RequestValidationException">The user is not a member of the company.</exception>
    public async Task RequireMemberAsync(Guid? userId, CancellationToken cancellationToken)
    {
        if (userId is not { } id)
        {
            return;
        }

        var companyId = tenant.TenantId;
        if (!await memberships.AnyAsync(m => m.UserId == id && m.TenantId == companyId, cancellationToken).ConfigureAwait(false))
        {
            throw RequestValidationException.ForField("user_id", "The selected user id is invalid.");
        }
    }
}

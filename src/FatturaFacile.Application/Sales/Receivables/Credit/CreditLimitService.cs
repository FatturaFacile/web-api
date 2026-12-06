// <copyright file="CreditLimitService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Receivables.Credit;

/// <summary>
/// Credit limits of the customers with their validity, and the audited overrides of a credit block (Laravel
/// "CreditLimitService"). Creating a limit closes the open-ended limit it replaces, and every change keeps the credit
/// profile (used by the order credit check) in line with the limit in force today.
/// </summary>
/// <param name="limits">The credit limit repository.</param>
/// <param name="overrides">The credit override repository.</param>
/// <param name="catalog">The limits and overrides catalog.</param>
/// <param name="evaluator">The customer credit evaluator, which owns the credit profile.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
public sealed class CreditLimitService(
    IRepository<CreditLimit> limits,
    IRepository<CustomerCreditOverride> overrides,
    CreditLimitCatalog catalog,
    CustomerCreditEvaluator evaluator,
    IUnitOfWork unitOfWork,
    IDateTimeProvider clock)
{
    /// <summary>
    /// The error key of an already revoked override.
    /// </summary>
    public const string OverrideField = "override";

    /// <summary>
    /// The error key of the expiry of an override.
    /// </summary>
    public const string ExpiresAtField = "expires_at";

    /// <summary>
    /// The error key of the end of the validity of a limit.
    /// </summary>
    public const string ValidToField = "valid_to";

    /// <summary>
    /// The error key of the insurance policy of a limit.
    /// </summary>
    public const string PolicyNumberField = "policy_number";

    /// <summary>
    /// Creates a limit; the open-ended limit it replaces stops the day before it starts.
    /// </summary>
    /// <param name="customerId">The customer.</param>
    /// <param name="terms">The terms of the limit.</param>
    /// <param name="userId">The authenticated user.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created limit.</returns>
    public Task<CreditLimit> CreateAsync(Guid customerId, CreditLimitTerms terms, Guid? userId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(terms);
        AssertConsistent(terms);
        return CreateCoreAsync(customerId, terms, userId, cancellationToken);
    }

    /// <summary>
    /// Updates a limit with the terms the amendment returns for its current ones.
    /// </summary>
    /// <param name="limitId">The limit.</param>
    /// <param name="amend">Builds the new terms from the stored ones.</param>
    /// <param name="userId">The authenticated user.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated limit.</returns>
    /// <exception cref="EntityNotFoundException">The limit does not exist.</exception>
    /// <exception cref="RequestValidationException">The new terms are inconsistent.</exception>
    public Task<CreditLimit> UpdateAsync(Guid limitId, Func<CreditLimitTerms, CreditLimitTerms> amend, Guid? userId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(amend);
        return UpdateCoreAsync(limitId, amend, userId, cancellationToken);
    }

    /// <summary>
    /// Deletes a limit.
    /// </summary>
    /// <param name="limitId">The limit.</param>
    /// <param name="userId">The authenticated user.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the limit is deleted and the profile is in line.</returns>
    /// <exception cref="EntityNotFoundException">The limit does not exist.</exception>
    public async Task DeleteAsync(Guid limitId, Guid? userId, CancellationToken cancellationToken)
    {
        var limit = await limits.GetByIdAsync(limitId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CreditLimit), limitId);
        limits.Remove(limit);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await SyncProfileAsync(limit.CustomerId, userId, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Allows what the credit block of the customer stops, for a scope and until a date, on the word of an authorised user.
    /// </summary>
    /// <param name="customerId">The customer.</param>
    /// <param name="scope">The wire scope.</param>
    /// <param name="reason">The reason.</param>
    /// <param name="expiresAt">The expiry, or <see langword="null"/> for none.</param>
    /// <param name="userId">The authorising user.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The granted override.</returns>
    /// <exception cref="RequestValidationException">The expiry is not in the future.</exception>
    public async Task<CustomerCreditOverride> GrantOverrideAsync(Guid customerId, string scope, string reason, DateTime? expiresAt, Guid userId, CancellationToken cancellationToken)
    {
        if (expiresAt is { } expiry && expiry <= clock.UtcNow)
        {
            throw RequestValidationException.ForField(ExpiresAtField, "The expires at field must be a date after now.");
        }

        var creditOverride = new CustomerCreditOverride(customerId, scope, reason, userId);
        creditOverride.ExpireAt(expiresAt);
        await overrides.AddAsync(creditOverride, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return creditOverride;
    }

    /// <summary>
    /// Revokes an override; one already revoked cannot be revoked again.
    /// </summary>
    /// <param name="overrideId">The override.</param>
    /// <param name="userId">The revoking user.</param>
    /// <param name="reason">The revoke reason.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The revoked override.</returns>
    /// <exception cref="EntityNotFoundException">The override does not exist.</exception>
    /// <exception cref="RequestValidationException">The override is already revoked.</exception>
    public async Task<CustomerCreditOverride> RevokeOverrideAsync(Guid overrideId, Guid userId, string? reason, CancellationToken cancellationToken)
    {
        var creditOverride = await overrides.GetByIdAsync(overrideId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CustomerCreditOverride), overrideId);
        if (creditOverride.RevokedAt is not null)
        {
            throw RequestValidationException.ForField(OverrideField, "The credit override is already revoked.");
        }

        creditOverride.Revoke(clock.UtcNow, userId, reason);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return creditOverride;
    }

    private static bool HasInsurance(CreditLimitTerms terms) =>
        !string.IsNullOrWhiteSpace(terms.PolicyNumber) || !string.IsNullOrWhiteSpace(terms.InsurerName);

    private static void AssertConsistent(CreditLimitTerms terms)
    {
        var errors = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal);
        if (terms.ValidTo is { } validTo && validTo < terms.ValidFrom)
        {
            errors[ValidToField] = ["The valid to field must be a date after or equal to valid from."];
        }

        if (terms.InsuredLimit > 0m && !HasInsurance(terms))
        {
            errors[PolicyNumberField] = ["The policy number or the insurer name is required when an insured limit is set."];
        }

        if (errors.Count > 0)
        {
            throw new RequestValidationException(errors);
        }
    }

    private async Task<CreditLimit> CreateCoreAsync(Guid customerId, CreditLimitTerms terms, Guid? userId, CancellationToken cancellationToken)
    {
        var from = terms.ValidFrom;
        var active = await limits.ListAsync(l => l.CustomerId == customerId && l.IsActive, cancellationToken).ConfigureAwait(false);
        foreach (var previous in active.Where(l => l.ValidFrom < from && (l.ValidTo is null || l.ValidTo >= from)))
        {
            var tracked = await limits.GetByIdAsync(previous.Id, cancellationToken).ConfigureAwait(false) ?? previous;
            tracked.CloseOn(from.AddDays(-1));
        }

        var limit = new CreditLimit(customerId, terms.Currency, terms.GrantedLimit, terms.ValidFrom);
        limit.Apply(terms);
        await limits.AddAsync(limit, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await SyncProfileAsync(customerId, userId, cancellationToken).ConfigureAwait(false);
        return limit;
    }

    private async Task<CreditLimit> UpdateCoreAsync(Guid limitId, Func<CreditLimitTerms, CreditLimitTerms> amend, Guid? userId, CancellationToken cancellationToken)
    {
        var limit = await limits.GetByIdAsync(limitId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CreditLimit), limitId);
        var terms = amend(limit.ToTerms());
        AssertConsistent(terms);
        limit.Apply(terms);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await SyncProfileAsync(limit.CustomerId, userId, cancellationToken).ConfigureAwait(false);
        return limit;
    }

    private async Task SyncProfileAsync(Guid customerId, Guid? userId, CancellationToken cancellationToken)
    {
        var current = await catalog.EffectiveAsync(customerId, date: null, cancellationToken).ConfigureAwait(false);
        _ = await evaluator.UpdateCreditLimitAsync(customerId, current?.GrantedLimit ?? 0m, userId, cancellationToken).ConfigureAwait(false);
    }
}

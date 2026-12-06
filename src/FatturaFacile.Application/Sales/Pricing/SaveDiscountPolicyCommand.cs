// <copyright file="SaveDiscountPolicyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Pricing;

/// <summary>
/// Creates a discount policy (no <see cref="Id"/>) or updates one ("POST" and "PUT"/"PATCH" on
/// "/api/v1/sales/discount-policies"); on an update the omitted fields keep their value and the supplied rules replace the
/// stored ones. Reserved to the sales managers.
/// </summary>
/// <param name="Id">The policy to update, or <see langword="null"/> to create one.</param>
public sealed record SaveDiscountPolicyCommand(Guid? Id = null) : ICommand<DiscountPolicyDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the code (required on creation, unique inside the tenant, at most 50 characters).
    /// </summary>
    public Optional<string?> Code { get; init; }

    /// <summary>
    /// Gets the name (required on creation, at most 255 characters).
    /// </summary>
    public Optional<string?> Name { get; init; }

    /// <summary>
    /// Gets the kind of the header discount (required on creation: "percentage" or "fixed_amount").
    /// </summary>
    public Optional<string?> DiscountType { get; init; }

    /// <summary>
    /// Gets the header discount (required on creation, 0 to 999999999, four decimals).
    /// </summary>
    public Optional<decimal?> Value { get; init; }

    /// <summary>
    /// Gets the minimum order amount (0 or more, two decimals).
    /// </summary>
    public Optional<decimal?> MinOrderAmount { get; init; }

    /// <summary>
    /// Gets the minimum line quantity (0 or more, four decimals).
    /// </summary>
    public Optional<decimal?> MinQuantity { get; init; }

    /// <summary>
    /// Gets the first day of validity.
    /// </summary>
    public Optional<DateOnly?> ValidFrom { get; init; }

    /// <summary>
    /// Gets the last day of validity (not before the first one).
    /// </summary>
    public Optional<DateOnly?> ValidTo { get; init; }

    /// <summary>
    /// Gets a value indicating whether the policy can apply (true on creation).
    /// </summary>
    public Optional<bool?> IsActive { get; init; }

    /// <summary>
    /// Gets the priority (0 to 100000, 100 on creation).
    /// </summary>
    public Optional<int?> Priority { get; init; }

    /// <summary>
    /// Gets a value indicating whether other policies can apply together with this one (true on creation).
    /// </summary>
    public Optional<bool?> IsStackable { get; init; }

    /// <summary>
    /// Gets a value indicating whether the policy applies by itself (false on creation).
    /// </summary>
    public Optional<bool?> AutoApply { get; init; }

    /// <summary>
    /// Gets the only customer the policy is open to (must exist).
    /// </summary>
    public Optional<Guid?> ContactId { get; init; }

    /// <summary>
    /// Gets the rules (at most 200); when supplied they replace the stored ones.
    /// </summary>
    public Optional<IReadOnlyList<DiscountPolicyRuleInput>?> Rules { get; init; }
}

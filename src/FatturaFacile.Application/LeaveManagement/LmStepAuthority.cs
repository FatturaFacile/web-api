// <copyright file="LmStepAuthority.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Whether a user may decide an approval step, and on whose behalf.</summary>
/// <param name="Allowed">Whether the user may decide the step.</param>
/// <param name="OnBehalfOfUserId">The delegator, when a substitute decides.</param>
public readonly record struct LmStepAuthority(bool Allowed, Guid? OnBehalfOfUserId)
{
    /// <summary>Gets the outcome of a user who may not decide the step.</summary>
    public static LmStepAuthority None { get; } = new(Allowed: false, OnBehalfOfUserId: null);

    /// <summary>Gets the outcome of the approver of the step.</summary>
    public static LmStepAuthority Direct { get; } = new(Allowed: true, OnBehalfOfUserId: null);

    /// <summary>Gets the outcome of a substitute.</summary>
    /// <param name="delegator">The delegator.</param>
    /// <returns>The outcome.</returns>
    public static LmStepAuthority OnBehalfOf(Guid delegator) => new(Allowed: true, OnBehalfOfUserId: delegator);
}

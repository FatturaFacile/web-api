// <copyright file="AgentCommissionsKit.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// Small helpers shared by the agent commission tests.
/// </summary>
public static class AgentCommissionsKit
{
    public static Task<string[]> FailuresAsync<T>(IValidator<T> validator, T command)
    {
        ArgumentNullException.ThrowIfNull(validator);
        return CollectAsync(validator, command);
    }

    private static async Task<string[]> CollectAsync<T>(IValidator<T> validator, T command)
    {
        var result = await validator.ValidateAsync(command);
        return [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];
    }
}

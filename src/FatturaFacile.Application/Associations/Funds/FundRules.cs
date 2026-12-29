// <copyright file="FundRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Associations.Funds;

/// <summary>The rules shared by opening and changing a fund.</summary>
public static class FundRules
{
    private const int CodeMaxLength = 40;
    private const int NameMaxLength = 255;
    private const int DescriptionMaxLength = 2000;

    /// <summary>The rules of a code.</summary>
    /// <typeparam name="T">The request type.</typeparam>
    /// <param name="rule">The rule builder.</param>
    /// <returns>The builder.</returns>
    public static IRuleBuilderOptions<T, string?> FundCode<T>(this IRuleBuilder<T, string?> rule) =>
        rule.NotEmpty()
            .MaximumLength(CodeMaxLength)
            .Must(v => v?.All(c => char.IsAsciiLetterOrDigit(c) || c is '_' or '.' or '-') != false)
            .WithMessage("Only letters, digits, underscore, dot and dash are allowed.");

    /// <summary>The rules of a name.</summary>
    /// <typeparam name="T">The request type.</typeparam>
    /// <param name="rule">The rule builder.</param>
    /// <returns>The builder.</returns>
    public static IRuleBuilderOptions<T, string?> FundName<T>(this IRuleBuilder<T, string?> rule) =>
        rule.NotEmpty().MaximumLength(NameMaxLength);

    /// <summary>The rules of a description.</summary>
    /// <typeparam name="T">The request type.</typeparam>
    /// <param name="rule">The rule builder.</param>
    /// <returns>The builder.</returns>
    public static IRuleBuilderOptions<T, string?> FundDescription<T>(this IRuleBuilder<T, string?> rule) =>
        rule.MaximumLength(DescriptionMaxLength);

    /// <summary>The rules of an amount: not negative, at most 12 digits and 2 decimals.</summary>
    /// <param name="amount">The amount.</param>
    /// <returns><see langword="true"/> when it can be stored.</returns>
    public static bool IsStorableAmount(decimal amount) =>
        amount is >= 0m and < 1_000_000_000_000m && decimal.Round(amount, 2, MidpointRounding.ToZero) == amount;

    /// <summary>Refuses a code another fund already uses, and a period that ends before it starts.</summary>
    /// <param name="funds">The funds.</param>
    /// <param name="fund">The fund as it would be saved.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="RequestValidationException">A rule is violated.</exception>
    public static Task EnsureConsistentAsync(IRepository<AssociationFundProject> funds, AssociationFundProject fund, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(funds);
        ArgumentNullException.ThrowIfNull(fund);
        return EnsureCoreAsync(funds, fund, cancellationToken);
    }

    private static async Task EnsureCoreAsync(IRepository<AssociationFundProject> funds, AssociationFundProject fund, CancellationToken cancellationToken)
    {
        if (fund.StartsOn is { } starts && fund.EndsOn is { } ends && ends < starts)
        {
            throw RequestValidationException.ForField("ends_on", "The end cannot be before the start.");
        }

        if (await funds.AnyAsync(f => f.Code == fund.Code && f.Id != fund.Id, cancellationToken).ConfigureAwait(false))
        {
            throw RequestValidationException.ForField("code", "The code has already been taken.");
        }
    }
}

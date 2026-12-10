// <copyright file="SyncEcommerceChannelCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.Ecommerce.Channels;

/// <summary>
/// Validates <see cref="SyncEcommerceChannelCommand"/>: at least one filter when sent, each of them known.
/// </summary>
public sealed class SyncEcommerceChannelCommandValidator : AbstractValidator<SyncEcommerceChannelCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SyncEcommerceChannelCommandValidator"/> class.
    /// </summary>
    public SyncEcommerceChannelCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (command.Filters.Value is not { } filters)
            {
                return;
            }

            if (filters.Count == 0)
            {
                context.AddFailure("filters", "The filters field must have at least 1 items.");
            }

            for (var index = 0; index < filters.Count; index++)
            {
                if (!SyncEcommerceChannelCommand.AllFilters.Contains(filters[index], StringComparer.Ordinal))
                {
                    context.AddFailure($"filters.{index.ToString(CultureInfo.InvariantCulture)}", $"The selected filters.{index.ToString(CultureInfo.InvariantCulture)} is invalid.");
                }
            }
        });
    }
}

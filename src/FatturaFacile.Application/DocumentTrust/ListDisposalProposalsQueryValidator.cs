// <copyright file="ListDisposalProposalsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentTrust;
using FluentValidation;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Validates <see cref="ListDisposalProposalsQuery"/>.</summary>
public sealed class ListDisposalProposalsQueryValidator : AbstractValidator<ListDisposalProposalsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListDisposalProposalsQueryValidator"/> class.</summary>
    public ListDisposalProposalsQueryValidator()
    {
        _ = RuleFor(q => q).Custom((query, context) =>
        {
            if (query.Status is { } status && !PreservationProposalStatuses.All.Contains(status, StringComparer.Ordinal))
            {
                context.AddFailure("status", "The selected status is invalid.");
            }
        });
    }
}

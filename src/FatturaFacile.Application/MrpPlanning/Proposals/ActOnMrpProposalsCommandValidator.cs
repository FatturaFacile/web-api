// <copyright file="ActOnMrpProposalsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Domain.MrpPlanning;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.MrpPlanning.Proposals;

/// <summary>Checks the action.</summary>
public sealed class ActOnMrpProposalsCommandValidator : AbstractValidator<ActOnMrpProposalsCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ActOnMrpProposalsCommandValidator"/> class.</summary>
    public ActOnMrpProposalsCommandValidator()
    {
        this.Check((request, failures) =>
        {
            if (request.ProposalIds is null or { Count: 0 or > 500 }
                || request.ProposalIds.Any(id => !Guid.TryParse(id, out _))
                || request.ProposalIds.Distinct(StringComparer.OrdinalIgnoreCase).Take(request.ProposalIds.Count).Count() != request.ProposalIds.Count)
            {
                failures.Add(new ValidationFailure("proposal_ids", "Give 1 to 500 distinct proposal identifiers."));
            }

            if (!MrpVocabulary.Actions.Contains(request.Action ?? string.Empty, StringComparer.Ordinal))
            {
                failures.Add(new ValidationFailure("action", "The selected action is invalid."));
            }
        });
    }
}

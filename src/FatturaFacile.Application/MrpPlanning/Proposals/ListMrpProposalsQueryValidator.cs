// <copyright file="ListMrpProposalsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Domain.MrpPlanning;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.MrpPlanning.Proposals;

/// <summary>Checks the proposal filters.</summary>
public sealed class ListMrpProposalsQueryValidator : AbstractValidator<ListMrpProposalsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListMrpProposalsQueryValidator"/> class.</summary>
    public ListMrpProposalsQueryValidator()
    {
        this.Check((request, failures) =>
        {
            if (request.ProposalType is not null && !MrpVocabulary.ProposalTypes.Contains(request.ProposalType, StringComparer.Ordinal))
            {
                failures.Add(new ValidationFailure("proposal_type", "The selected proposal type is invalid."));
            }

            if (request.Status is not null && !MrpVocabulary.ProposalStatuses.Contains(request.Status, StringComparer.Ordinal))
            {
                failures.Add(new ValidationFailure("status", "The selected status is invalid."));
            }

            if (request.ExceptionCode is not null && !MrpVocabulary.ExceptionCodes.Contains(request.ExceptionCode, StringComparer.Ordinal))
            {
                failures.Add(new ValidationFailure("exception_code", "The selected exception code is invalid."));
            }

            foreach (var (field, value) in new[] { ("run_id", request.RunId), ("item_id", request.ItemId), ("work_center_id", request.WorkCenterId) })
            {
                if (!string.IsNullOrEmpty(value) && !Guid.TryParse(value, out _))
                {
                    failures.Add(new ValidationFailure(field, "The " + field + " field must be a valid UUID."));
                }
            }

            foreach (var (field, value) in new[] { ("need_by_from", request.NeedByFrom), ("need_by_to", request.NeedByTo) })
            {
                if (!string.IsNullOrEmpty(value) && !DateOnly.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
                {
                    failures.Add(new ValidationFailure(field, "The " + field + " field must be a date."));
                }
            }
        });
    }
}

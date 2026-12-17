// <copyright file="ReorderWbsNodesCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.Wbs;

/// <summary>Validates <see cref="ReorderWbsNodesCommand"/>.</summary>
public sealed class ReorderWbsNodesCommandValidator : AbstractValidator<ReorderWbsNodesCommand>
{
    private const int MostMoves = 1000;

    /// <summary>Initializes a new instance of the <see cref="ReorderWbsNodesCommandValidator"/> class.</summary>
    public ReorderWbsNodesCommandValidator()
    {
        this.Check((command, failures) =>
        {
            if (command.Nodes.Count is 0 or > MostMoves)
            {
                ContractRules.Add(failures, "nodes", "The nodes field must have between 1 and 1000 items.");
                return;
            }

            var seen = new HashSet<Guid>();
            for (var index = 0; index < command.Nodes.Count; index++)
            {
                var move = command.Nodes[index];
                if (move.Id is not { } id || !seen.Add(id))
                {
                    ContractRules.Add(failures, string.Create(CultureInfo.InvariantCulture, $"nodes.{index}.id"), "The id field is required and must be distinct.");
                }

                if (move.SortOrder is < 1 or > 100_000)
                {
                    ContractRules.Add(failures, string.Create(CultureInfo.InvariantCulture, $"nodes.{index}.sort_order"), "The sort order field must be between 1 and 100000.");
                }
            }
        });
    }
}

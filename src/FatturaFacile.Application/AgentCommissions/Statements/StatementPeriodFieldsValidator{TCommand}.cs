// <copyright file="StatementPeriodFieldsValidator{TCommand}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm;
using FatturaFacile.Domain.AgentCommissions;
using FluentValidation;

namespace FatturaFacile.Application.AgentCommissions.Statements;

/// <summary>
/// The rules of the Laravel "GenerateStatementRequest": the agent and the two days are required, the end is not before the start
/// and the kind of period is one of the known ones. That the agent belongs to the company is checked when the request runs.
/// </summary>
/// <typeparam name="TCommand">The validated type.</typeparam>
public abstract class StatementPeriodFieldsValidator<TCommand> : OptionalFieldValidator<TCommand>
    where TCommand : StatementPeriodFields
{
    /// <summary>
    /// Initializes a new instance of the <see cref="StatementPeriodFieldsValidator{TCommand}"/> class.
    /// </summary>
    protected StatementPeriodFieldsValidator()
    {
        _ = RuleFor(c => c.AgentProfileId.Value)
            .NotNull()
            .WithMessage("The agent profile id field is required.")
            .OverridePropertyName("agent_profile_id");
        _ = RuleFor(c => c.PeriodStart.Value)
            .NotNull()
            .WithMessage("The period start field is required.")
            .OverridePropertyName("period_start");
        _ = RuleFor(c => c.PeriodEnd.Value)
            .NotNull()
            .WithMessage("The period end field is required.")
            .OverridePropertyName("period_end");
        _ = RuleFor(c => c.PeriodEnd.Value)
            .Must((command, end) => end is null || command.PeriodStart.Value is not { } start || end.Value >= start)
            .WithMessage("The period end field must be a date after or equal to period start.")
            .OverridePropertyName("period_end");
        Choice(c => c.PeriodType, "period_type", PeriodTypes.All);
    }
}

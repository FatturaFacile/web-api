// <copyright file="CreateAgentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.AgentCommissions.Agents;

/// <summary>
/// Validates a new agent profile.
/// </summary>
public sealed class CreateAgentCommandValidator : AgentFieldsValidator<CreateAgentCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateAgentCommandValidator"/> class.
    /// </summary>
    public CreateAgentCommandValidator()
        : base(isCreate: true)
    {
        _ = RuleFor(c => c.SalesRepresentativeId.Value)
            .NotNull()
            .WithMessage("The sales representative id field is required.")
            .OverridePropertyName("sales_representative_id");
    }
}

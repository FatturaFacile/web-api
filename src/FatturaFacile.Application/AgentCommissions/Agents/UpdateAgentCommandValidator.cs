// <copyright file="UpdateAgentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.AgentCommissions.Agents;

/// <summary>
/// Validates the change of an agent profile: the sales representative of a profile never changes.
/// </summary>
public sealed class UpdateAgentCommandValidator : AgentFieldsValidator<UpdateAgentCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateAgentCommandValidator"/> class.
    /// </summary>
    public UpdateAgentCommandValidator()
        : base(isCreate: false)
    {
        _ = RuleFor(c => c.SalesRepresentativeId.Value)
            .Must(value => value is null)
            .WithMessage("The sales representative id field is prohibited.")
            .OverridePropertyName("sales_representative_id");
    }
}

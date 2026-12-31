// <copyright file="GetRecipientF24FlowQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Validates <see cref="GetRecipientF24FlowQuery"/>.</summary>
public sealed class GetRecipientF24FlowQueryValidator : AbstractValidator<GetRecipientF24FlowQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetRecipientF24FlowQueryValidator"/> class.</summary>
    public GetRecipientF24FlowQueryValidator()
    {
        _ = RuleFor(q => q).Custom((query, context) => MonthFlowChecks.Check(context, query.Month));
    }
}

// <copyright file="ExportRecipientF24FlowQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Validates <see cref="ExportRecipientF24FlowQuery"/>.</summary>
public sealed class ExportRecipientF24FlowQueryValidator : AbstractValidator<ExportRecipientF24FlowQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ExportRecipientF24FlowQueryValidator"/> class.</summary>
    public ExportRecipientF24FlowQueryValidator()
    {
        _ = RuleFor(q => q).Custom((query, context) => MonthFlowChecks.Check(context, query.Month));
    }
}

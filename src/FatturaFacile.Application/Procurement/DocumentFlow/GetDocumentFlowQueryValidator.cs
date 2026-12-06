// <copyright file="GetDocumentFlowQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Procurement.DocumentFlow;

/// <summary>
/// Validates <see cref="GetDocumentFlowQuery"/>: the type must be one a flow can start from (Laravel answers 422 with the
/// "procurement" error key).
/// </summary>
public sealed class GetDocumentFlowQueryValidator : AbstractValidator<GetDocumentFlowQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetDocumentFlowQueryValidator"/> class.
    /// </summary>
    public GetDocumentFlowQueryValidator()
    {
        _ = RuleFor(q => q.Type)
            .Must(DocumentFlowTypes.IsEntry)
            .WithMessage("Unsupported document type for the document flow.")
            .OverridePropertyName("procurement");
    }
}

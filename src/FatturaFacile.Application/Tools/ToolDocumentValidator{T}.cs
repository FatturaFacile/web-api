// <copyright file="ToolDocumentValidator{T}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using System.Text.Json;
using FluentValidation;

namespace FatturaFacile.Application.Tools;

/// <summary>Validates the content of a draft, both when it is created and when it is updated.</summary>
/// <typeparam name="T">The command.</typeparam>
public abstract class ToolDocumentValidator<T> : AbstractValidator<T>
{
    /// <summary>Initializes a new instance of the <see cref="ToolDocumentValidator{T}"/> class.</summary>
    /// <param name="input">Gets the draft of a command.</param>
    protected ToolDocumentValidator(Func<T, ToolDocumentInput> input)
    {
        ArgumentNullException.ThrowIfNull(input);
        _ = RuleFor(c => input(c).Title).NotEmpty().MaximumLength(ToolDocumentLimits.TitleLength).OverridePropertyName("title");
        _ = RuleFor(c => input(c).SchemaVersion).NotNull().InclusiveBetween(1, ToolDocumentLimits.SchemaVersion).OverridePropertyName("schema_version");
        _ = RuleFor(c => input(c).Payload)
            .Cascade(CascadeMode.Stop)
            .Must(p => p is { ValueKind: JsonValueKind.Object }).WithMessage("The content must be a JSON object.")
            .Must(p => Encoding.UTF8.GetByteCount(p!.Value.GetRawText()) <= ToolDocumentLimits.PayloadBytes).WithMessage("The content is too large.")
            .OverridePropertyName("payload");
    }
}

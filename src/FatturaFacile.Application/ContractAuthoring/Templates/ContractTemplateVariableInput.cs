// <copyright file="ContractTemplateVariableInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ContractAuthoring.Templates;

/// <summary>
/// A variable of a contract template as the form sends it.
/// </summary>
/// <param name="Key">The name used in the "{{key}}" placeholder: letters, digits, underscore, dot and dash, up to 60 characters.</param>
/// <param name="Label">The label, up to 120 characters.</param>
/// <param name="Required">Whether the variable needs a value when the text is assembled.</param>
/// <param name="Default">The value used when none is given, up to 500 characters.</param>
public sealed record ContractTemplateVariableInput(string? Key, string? Label, bool? Required, string? Default);

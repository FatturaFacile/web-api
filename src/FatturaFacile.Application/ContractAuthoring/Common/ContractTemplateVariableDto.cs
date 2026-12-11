// <copyright file="ContractTemplateVariableDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ContractAuthoring.Common;

/// <summary>
/// A variable a contract template declares, replaced in the clause texts as "{{key}}".
/// </summary>
/// <param name="Key">The name used in the placeholder.</param>
/// <param name="Label">The label shown to the person who fills the variable.</param>
/// <param name="Required">Whether the variable needs a value when the text is assembled.</param>
/// <param name="Default">The value used when none is given.</param>
public sealed record ContractTemplateVariableDto(string Key, string? Label, bool Required, string? Default);

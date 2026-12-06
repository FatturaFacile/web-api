// <copyright file="SbcOptionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.BoundedContext.Overview;

/// <summary>
/// A selectable option of the sales bounded context configuration: a code and its localized label.
/// </summary>
/// <param name="Code">The code.</param>
/// <param name="Label">The label in the language of the caller, the code when it has no translation.</param>
public sealed record SbcOptionDto(string Code, string Label);

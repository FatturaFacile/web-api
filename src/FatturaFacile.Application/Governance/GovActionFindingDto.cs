// <copyright file="GovActionFindingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Governance;

/// <summary>The finding of an action in short.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Code">The code.</param>
/// <param name="Title">The title.</param>
/// <param name="Severity">The severity.</param>
public sealed record GovActionFindingDto(Guid Id, string Code, string Title, string Severity);

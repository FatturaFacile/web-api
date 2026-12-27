// <copyright file="GovSeedObligationTemplatesInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Governance;

/// <summary>The frameworks to seed the compliance calendar from.</summary>
/// <param name="Frameworks">The frameworks.</param>
/// <param name="FirstDueDate">The first due date, in 30 days when omitted.</param>
/// <param name="OwnerId">The owner of the created obligations.</param>
public sealed record GovSeedObligationTemplatesInput(IReadOnlyList<string>? Frameworks, DateOnly? FirstDueDate = null, Guid? OwnerId = null);

// <copyright file="CrmCapturedLeadDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Intake;

/// <summary>The part of a lead returned to a public address.</summary>
/// <param name="Id">The lead.</param>
/// <param name="Status">The state.</param>
/// <param name="Score">The score.</param>
/// <param name="Rating">The rating.</param>
public sealed record CrmCapturedLeadDto(Guid Id, string Status, int Score, string Rating);

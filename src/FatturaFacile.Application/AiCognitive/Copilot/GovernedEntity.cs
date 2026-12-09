// <copyright file="GovernedEntity.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiCognitive.Copilot;

/// <summary>
/// An entity of the closed registry the copilot may query: the model can only choose among these entities and their fields.
/// </summary>
/// <param name="Key">The key of the entity in a structured query.</param>
/// <param name="Description">What the entity holds.</param>
/// <param name="Fields">The fields the model may select, filter or aggregate, with their type.</param>
public sealed record GovernedEntity(string Key, string Description, IReadOnlyDictionary<string, string> Fields);

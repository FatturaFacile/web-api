// <copyright file="EntityLookupQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// Searches the records a message can be linked to.
/// </summary>
/// <param name="Type">The record type.</param>
/// <param name="Term">The text.</param>
public sealed record EntityLookupQuery(
    string? Type,
    string? Term) : IRequest<IReadOnlyList<EntityOptionDto>>;

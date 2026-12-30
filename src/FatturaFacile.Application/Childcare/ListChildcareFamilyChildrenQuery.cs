// <copyright file="ListChildcareFamilyChildrenQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Lists the children of a guardian.</summary>
/// <param name="Token">The personal token of the guardian.</param>
public sealed record ListChildcareFamilyChildrenQuery(string? Token) : IRequest<IReadOnlyList<ChildcareFamilyChildDto>>;

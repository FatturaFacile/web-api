// <copyright file="ListChildcareFamilyMessagesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Lists the messages about the children of the guardian and marks those of the kindergarten read.</summary>
/// <param name="Token">The personal token of the guardian.</param>
public sealed record ListChildcareFamilyMessagesQuery(string? Token) : IRequest<IReadOnlyList<ChildcareFamilyMessageDto>>;

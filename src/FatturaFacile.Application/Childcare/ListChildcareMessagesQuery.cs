// <copyright file="ListChildcareMessagesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Returns the conversation with the family of a child and marks its messages read.</summary>
/// <param name="ChildId">The child.</param>
public sealed record ListChildcareMessagesQuery(Guid ChildId) : IRequest<IReadOnlyList<ChildcareMessageDto>>;

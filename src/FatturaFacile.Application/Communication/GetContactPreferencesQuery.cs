// <copyright file="GetContactPreferencesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Shows the channel preferences of a contact.</summary>
/// <param name="ContactId">The contact.</param>
public sealed record GetContactPreferencesQuery(Guid ContactId) : IRequest<IReadOnlyList<ContactPreferenceDto>>;

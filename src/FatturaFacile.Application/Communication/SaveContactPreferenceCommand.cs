// <copyright file="SaveContactPreferenceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Communication;

/// <summary>Sets the opt-out of a contact on a channel.</summary>
/// <param name="ContactId">The contact.</param>
/// <param name="Input">The preference.</param>
public sealed record SaveContactPreferenceCommand(Guid ContactId, ContactPreferenceInput Input) : ICommand<IReadOnlyList<ContactPreferenceDto>>;

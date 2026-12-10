// <copyright file="TestEcommerceConnectionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ecommerce.Channels;

/// <summary>
/// Checks the stored credentials of a channel against the shop right now.
/// </summary>
/// <param name="Id">The channel.</param>
public sealed record TestEcommerceConnectionCommand(Guid Id) : ICommand<ConnectionTestDto>;

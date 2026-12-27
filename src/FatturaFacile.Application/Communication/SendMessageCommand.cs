// <copyright file="SendMessageCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Communication;

/// <summary>Sends a message built from a template.</summary>
/// <param name="Input">The message.</param>
public sealed record SendMessageCommand(SendMessageInput Input) : ICommand<DeliveryLogDto>;

// <copyright file="DeleteEcommerceChannelCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Ecommerce.Channels;

/// <summary>
/// Deletes a channel.
/// </summary>
/// <param name="Id">The channel.</param>
public sealed record DeleteEcommerceChannelCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;

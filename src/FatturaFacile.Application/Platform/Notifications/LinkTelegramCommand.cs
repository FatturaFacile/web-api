// <copyright file="LinkTelegramCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Starts linking the Telegram chat of the user.</summary>
public sealed record LinkTelegramCommand : IRequest<TelegramLinkDto>;

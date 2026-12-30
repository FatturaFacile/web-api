// <copyright file="UnlinkTelegramCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Disconnects the Telegram chat of the user.</summary>
public sealed record UnlinkTelegramCommand : IRequest<Unit>;

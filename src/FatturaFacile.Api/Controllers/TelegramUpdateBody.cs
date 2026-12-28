// <copyright file="TelegramUpdateBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.Controllers;

/// <summary>The part of a Telegram update that is read.</summary>
/// <param name="Message">The message.</param>
public sealed record TelegramUpdateBody(TelegramMessageBody? Message);

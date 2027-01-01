// <copyright file="CheckInKioskCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DockScheduling;

/// <summary>The request to check in kiosk.</summary>
/// <param name="Input">The input.</param>
/// <param name="Ip">The ip.</param>
public sealed record CheckInKioskCommand(KioskCheckInInput Input, string? Ip) : ICommand<DockKioskCheckInDto>, ITransactionalRequest;

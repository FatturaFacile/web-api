// <copyright file="KioskClockCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Attendance;

/// <summary>One swipe at a department kiosk: the badge, QR or NFC payload and, optionally, the punch the employee chose. The instant is the server time.</summary>
/// <param name="Token">The token of the kiosk, "&lt;site id&gt;.&lt;secret&gt;".</param>
/// <param name="Swipe">The swipe.</param>
public sealed record KioskClockCommand(string? Token, AttTerminalSwipe Swipe) : ICommand<AttTerminalResultDto>, ITransactionalRequest;

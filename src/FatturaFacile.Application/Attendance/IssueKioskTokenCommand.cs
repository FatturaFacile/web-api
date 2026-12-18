// <copyright file="IssueKioskTokenCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Attendance;

/// <summary>Issues the token of the kiosk and hardware terminals of a site; the previous token stops working.</summary>
/// <param name="Id">The site.</param>
public sealed record IssueKioskTokenCommand(Guid Id) : ICommand<AttKioskTokenDto>, ITransactionalRequest;

// <copyright file="RevokeKioskTokenCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Attendance;

/// <summary>Revokes the token of the kiosk and hardware terminals of a site.</summary>
/// <param name="Id">The site.</param>
public sealed record RevokeKioskTokenCommand(Guid Id) : ICommand<AttSiteDto>, ITransactionalRequest;

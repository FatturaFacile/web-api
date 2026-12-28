// <copyright file="RevokeSiemSessionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Siem;

/// <summary>Ends one session.</summary>
/// <param name="SessionId">The session.</param>
/// <param name="AsAdministrator">Whether sessions of other users may be ended.</param>
public sealed record RevokeSiemSessionCommand(Guid SessionId, bool AsAdministrator) : IRequest<SiemSessionDto>;

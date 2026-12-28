// <copyright file="RevokeAllSiemSessionsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Siem;

/// <summary>Ends several sessions.</summary>
/// <param name="MineOnly">Only the own sessions.</param>
/// <param name="UserId">The account, for administrators.</param>
/// <param name="ExceptCurrent">Whether the current session stays (default).</param>
public sealed record RevokeAllSiemSessionsCommand(bool MineOnly, Guid? UserId, bool? ExceptCurrent) : IRequest<int>;

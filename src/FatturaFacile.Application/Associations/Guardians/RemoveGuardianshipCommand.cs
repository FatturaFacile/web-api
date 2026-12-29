// <copyright file="RemoveGuardianshipCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Guardians;

/// <summary>Removes a guardian from a minor.</summary>
/// <param name="Id">The guardianship.</param>
public sealed record RemoveGuardianshipCommand(Guid Id) : IRequest;

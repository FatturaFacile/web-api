// <copyright file="RevokePoOverrideCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>Revokes an override.</summary>
/// <param name="Id">The override.</param>
public sealed record RevokePoOverrideCommand(Guid Id) : IRequest<PoOverrideDto>;

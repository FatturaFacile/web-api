// <copyright file="TestPecConnectionQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Sdi.Connection;

/// <summary>
/// Checks the certified mailbox of the current tenant. Owners and administrators only.
/// </summary>
public sealed record TestPecConnectionQuery : IRequest<PecConnectionDto>;

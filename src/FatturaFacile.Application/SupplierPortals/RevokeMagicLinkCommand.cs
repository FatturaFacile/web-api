// <copyright file="RevokeMagicLinkCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Revokes an access link.</summary>
/// <param name="Id">The identifier.</param>
public sealed record RevokeMagicLinkCommand(Guid Id) : IRequest<MagicLinkDto>;

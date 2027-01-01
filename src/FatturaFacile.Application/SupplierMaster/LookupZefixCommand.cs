// <copyright file="LookupZefixCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>Looks a company up in Zefix, and records the verification on a supplier.</summary>
/// <param name="Uid">The UID.</param>
/// <param name="Name">The name.</param>
/// <param name="SupplierId">The supplier.</param>
public sealed record LookupZefixCommand(string? Uid, string? Name, Guid? SupplierId) : IRequest<ZefixLookupResult>;

// <copyright file="GetAbcRunQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Abc;

/// <summary>
/// Gets a stored ABC run with its ranked items.
/// </summary>
/// <param name="Id">The run.</param>
public sealed record GetAbcRunQuery(Guid Id) : IQuery<AbcRunDto>;

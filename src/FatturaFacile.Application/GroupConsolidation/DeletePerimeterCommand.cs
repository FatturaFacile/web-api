// <copyright file="DeletePerimeterCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Deletes a perimeter with its entities and rates.</summary>
/// <param name="Id">The perimeter.</param>
public sealed record DeletePerimeterCommand(Guid Id)
    : ICommand<bool>, ITransactionalRequest;

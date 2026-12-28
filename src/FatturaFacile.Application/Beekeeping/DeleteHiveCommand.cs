// <copyright file="DeleteHiveCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Deletes a hive.
/// </summary>
/// <param name="Id">The hive.</param>
public sealed record DeleteHiveCommand(Guid Id) : ICommand<bool>;

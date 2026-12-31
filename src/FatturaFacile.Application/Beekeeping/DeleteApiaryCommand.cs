// <copyright file="DeleteApiaryCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Deletes an apiary without hives.
/// </summary>
/// <param name="Id">The apiary.</param>
public sealed record DeleteApiaryCommand(Guid Id) : ICommand<bool>;

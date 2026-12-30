// <copyright file="DeleteSequenceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Deletes a sequence that has issued no number.</summary>
/// <param name="Id">The sequence.</param>
public sealed record DeleteSequenceCommand(Guid Id) : ICommand<bool>;

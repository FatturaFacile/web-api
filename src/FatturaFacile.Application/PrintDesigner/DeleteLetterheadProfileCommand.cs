// <copyright file="DeleteLetterheadProfileCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Deletes a letterhead profile; its templates keep working without a brand.</summary>
/// <param name="Id">The profile.</param>
public sealed record DeleteLetterheadProfileCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;

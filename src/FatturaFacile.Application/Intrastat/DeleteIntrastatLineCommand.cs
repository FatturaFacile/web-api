// <copyright file="DeleteIntrastatLineCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Intrastat;

/// <summary>Deletes a line of a declaration that was not submitted.</summary>
/// <param name="DeclarationId">The declaration.</param>
/// <param name="LineId">The line.</param>
public sealed record DeleteIntrastatLineCommand(Guid DeclarationId, Guid LineId) : ICommand<Unit>, ITransactionalRequest;

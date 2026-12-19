// <copyright file="DeleteTagCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Deletes a tag and takes it off every document.</summary>
/// <param name="Id">The tag.</param>
public sealed record DeleteTagCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;

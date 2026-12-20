// <copyright file="DeleteIntrastatDeclarationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Intrastat;

/// <summary>Deletes a declaration that was not submitted, with its lines.</summary>
/// <param name="Id">The declaration.</param>
public sealed record DeleteIntrastatDeclarationCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;

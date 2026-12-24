// <copyright file="DeleteCustomsDeclarationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Customs;

/// <summary>Deletes a declaration never sent to customs.</summary>
/// <param name="Id">The declaration.</param>
public sealed record DeleteCustomsDeclarationCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;

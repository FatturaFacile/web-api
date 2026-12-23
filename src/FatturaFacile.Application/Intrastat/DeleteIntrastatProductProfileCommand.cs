// <copyright file="DeleteIntrastatProductProfileCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Intrastat;

/// <summary>Deletes the INTRASTAT profile of a product.</summary>
/// <param name="ProductId">The product.</param>
public sealed record DeleteIntrastatProductProfileCommand(Guid ProductId) : ICommand<Unit>, ITransactionalRequest;

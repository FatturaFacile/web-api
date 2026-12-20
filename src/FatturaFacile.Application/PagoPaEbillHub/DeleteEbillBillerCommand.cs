// <copyright file="DeleteEbillBillerCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.PagoPaEbillHub;

/// <summary>Deletes a biller profile together with the subscriptions of its customers.</summary>
/// <param name="Id">The biller profile.</param>
public sealed record DeleteEbillBillerCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;

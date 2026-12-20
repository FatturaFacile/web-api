// <copyright file="DeletePagoPaConfigCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.PagoPa;

/// <summary>Deletes a PagoPA configuration; its debt positions keep their history.</summary>
/// <param name="Id">The configuration.</param>
public sealed record DeletePagoPaConfigCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;

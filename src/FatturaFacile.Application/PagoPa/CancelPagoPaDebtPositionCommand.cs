// <copyright file="CancelPagoPaDebtPositionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PagoPa;

/// <summary>
/// Withdraws a debt position: GPD stops accepting payments of its notices and its installments are cancelled. A position that was
/// paid cannot be withdrawn, and a position that is already withdrawn is returned as it is.
/// </summary>
/// <param name="Id">The debt position.</param>
public sealed record CancelPagoPaDebtPositionCommand(Guid Id) : ICommand<PagoPaDebtPositionDto>, ITransactionalRequest;

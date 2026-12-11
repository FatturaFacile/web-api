// <copyright file="CloseRmaCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Returns.Rmas;

/// <summary>
/// Closes a resolved or rejected return; a closed return is final ("POST /api/v1/returns/rmas/{id}/close").
/// </summary>
/// <param name="Id">The return.</param>
public sealed record CloseRmaCommand(Guid Id) : ICommand<RmaDto>, ITransactionalRequest;

// <copyright file="DeleteReasonCodeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Returns.Settings;

/// <summary>
/// Removes a reason code, or deactivates it when a return uses it ("DELETE /api/v1/returns/reason-codes/{id}").
/// </summary>
/// <param name="Id">The reason code.</param>
public sealed record DeleteReasonCodeCommand(Guid Id) : ICommand<DeleteReasonCodeResult>, ITransactionalRequest;

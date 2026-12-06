// <copyright file="DeleteRequisitionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// Deletes a draft requisition and its lines ("DELETE .../requisitions/{id}").
/// </summary>
/// <param name="Id">The requisition.</param>
/// <param name="Legacy">Whether the legacy rules apply (a locked draft cannot be deleted).</param>
public sealed record DeleteRequisitionCommand(Guid Id, bool Legacy = false) : ICommand<bool>, ITransactionalRequest;

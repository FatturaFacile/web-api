// <copyright file="DetachClmLinkedRecordCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Clm.Links;

/// <summary>
/// Removes a linked record from a contract (a soft delete) and recalculates the consumed value.
/// </summary>
/// <param name="Id">The contract.</param>
/// <param name="LinkId">The link.</param>
public sealed record DetachClmLinkedRecordCommand(Guid Id, Guid LinkId) : ICommand<Unit>, ITransactionalRequest;

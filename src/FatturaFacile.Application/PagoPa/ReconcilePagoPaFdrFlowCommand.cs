// <copyright file="ReconcilePagoPaFdrFlowCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PagoPa;

/// <summary>Matches a flow of the settlement with a bank credit, given or found, and reconciles the payments it settles.</summary>
/// <param name="FlowId">The flow; <see langword="null"/> when the request names none.</param>
/// <param name="BankStatementLineId">The bank credit; chosen by the amount when <see langword="null"/>.</param>
/// <param name="NamedInBody">Whether the flow was named in the body of the request, so that a flow that does not exist is a field error and not a missing resource.</param>
public sealed record ReconcilePagoPaFdrFlowCommand(Guid? FlowId, Guid? BankStatementLineId, bool NamedInBody) : ICommand<PagoPaFdrFlowDto>, ITransactionalRequest;

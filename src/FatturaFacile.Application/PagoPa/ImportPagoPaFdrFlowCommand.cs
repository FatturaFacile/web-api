// <copyright file="ImportPagoPaFdrFlowCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PagoPa;

/// <summary>Imports a flow of the settlement (FdR) of a configuration; a flow that was imported before is returned as it is.</summary>
/// <param name="ConfigId">The configuration of the creditor.</param>
/// <param name="Format">"xml" or "json"; guessed from the payload when not given.</param>
/// <param name="Payload">The flow.</param>
public sealed record ImportPagoPaFdrFlowCommand(Guid? ConfigId, string? Format, string? Payload) : ICommand<PagoPaFdrFlowDto>, ITransactionalRequest;

// <copyright file="CompleteGovObligationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Governance;

/// <summary>Records the fulfilment of an open obligation.</summary>
/// <param name="Id">The record.</param>
/// <param name="Input">The fulfilment.</param>
public sealed record CompleteGovObligationCommand(Guid Id, GovObligationCompleteInput Input) : ICommand<GovObligationDto>, ITransactionalRequest;

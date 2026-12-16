// <copyright file="ReviewDisputeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CreditManagement.Disputes;

/// <summary>Moves an open dispute to under review.</summary>
/// <param name="Id">The dispute.</param>
public sealed record ReviewDisputeCommand(Guid Id) : ICommand<DisputeDto>, ITransactionalRequest;

// <copyright file="VerifyQmcWorkOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.QualityMaintenance.WorkOrders;

/// <summary>Verifies a completed work order.</summary>
/// <param name="Id">The work order.</param>
public sealed record VerifyQmcWorkOrderCommand(Guid Id) : ICommand<QmcWorkOrderDto>, ITransactionalRequest;

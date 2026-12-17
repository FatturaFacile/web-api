// <copyright file="GenerateCmmsWorkOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Cmms.Plans;

/// <summary>Generates the work order of a plan now, due or not.</summary>
/// <param name="Id">The plan.</param>
public sealed record GenerateCmmsWorkOrderCommand(Guid Id) : ICommand<CmmsWorkOrderDto>, ITransactionalRequest;

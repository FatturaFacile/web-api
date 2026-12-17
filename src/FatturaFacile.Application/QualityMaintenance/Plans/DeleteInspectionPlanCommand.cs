// <copyright file="DeleteInspectionPlanCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.Plans;

/// <summary>Deletes a plan without inspections.</summary>
/// <param name="Id">The plan.</param>
public sealed record DeleteInspectionPlanCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;

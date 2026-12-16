// <copyright file="CreateWorkCenterCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionMasterData.WorkCenters;

/// <summary>Creates a work center.</summary>
public sealed record CreateWorkCenterCommand : WorkCenterFields, ICommand<WorkCenterDto>, ITransactionalRequest;

// <copyright file="CreatePositionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Organization;

/// <summary>Creates a position.</summary>
public sealed record CreatePositionCommand : PositionFields, ICommand<PositionDto>, ITransactionalRequest;

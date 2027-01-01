// <copyright file="SaveRtiContainerTypeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Creates or changes a container type.</summary>
public sealed record SaveRtiContainerTypeCommand(Guid? Id, RtiContainerTypeInput Input) : ICommand<RtiContainerTypeDto>, ITransactionalRequest;

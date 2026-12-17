// <copyright file="CreateSpcCharacteristicCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.Spc;

/// <summary>Defines an SPC characteristic.</summary>
public sealed record CreateSpcCharacteristicCommand : SpcCharacteristicFields, ICommand<SpcCharacteristicDto>, ITransactionalRequest;

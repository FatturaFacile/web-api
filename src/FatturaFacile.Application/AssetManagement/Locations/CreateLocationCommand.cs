// <copyright file="CreateLocationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AssetManagement.Locations;

/// <summary>Creates an asset location.</summary>
public sealed record CreateLocationCommand : LocationFields, ICommand<AssetLocationDto>, ITransactionalRequest;

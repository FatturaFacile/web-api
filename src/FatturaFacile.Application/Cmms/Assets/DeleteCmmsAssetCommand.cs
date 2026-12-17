// <copyright file="DeleteCmmsAssetCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Cmms.Assets;

/// <summary>Deletes an asset that has no components, no maintenance history and no book value.</summary>
/// <param name="Id">The asset.</param>
public sealed record DeleteCmmsAssetCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;

// <copyright file="DeleteInternalTransferCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ResponsibilityCenters;

/// <summary>Deletes an internal transfer.</summary>
/// <param name="Id">The transfer.</param>
public sealed record DeleteInternalTransferCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;

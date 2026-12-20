// <copyright file="SyncArubaMulticedentiCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Reads the companies managed through the Aruba account (owners and administrators).</summary>
public sealed record SyncArubaMulticedentiCommand : ICommand<ArubaMulticedentiSyncDto>, ITransactionalRequest;

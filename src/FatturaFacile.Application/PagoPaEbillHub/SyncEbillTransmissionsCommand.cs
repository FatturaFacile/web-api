// <copyright file="SyncEbillTransmissionsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PagoPaEbillHub;

/// <summary>Reads the state of the open transmissions of the company from the networks.</summary>
public sealed record SyncEbillTransmissionsCommand : ICommand<EbillHubSyncDto>, ITransactionalRequest;

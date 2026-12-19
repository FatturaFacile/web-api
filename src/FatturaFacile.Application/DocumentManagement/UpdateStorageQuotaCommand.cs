// <copyright file="UpdateStorageQuotaCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Sets the storage quota of the company (owners and administrators).</summary>
/// <param name="QuotaBytes">The quota in bytes, which must be sent; null goes back to the default of the platform.</param>
public sealed record UpdateStorageQuotaCommand(Optional<decimal?> QuotaBytes) : ICommand<DmsStorageUsageDto>, ITransactionalRequest;

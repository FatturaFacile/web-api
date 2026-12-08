// <copyright file="SdiTransmissionStores.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sdi;

namespace FatturaFacile.Application.Sdi.Documents;

/// <summary>
/// The records a transmission writes.
/// </summary>
/// <param name="Metadata">The SDI state of the invoices.</param>
/// <param name="Logs">The exchanges with the channel.</param>
public sealed record SdiTransmissionStores(IRepository<SdiInvoiceMetadata> Metadata, IRepository<SdiOutboundLog> Logs);

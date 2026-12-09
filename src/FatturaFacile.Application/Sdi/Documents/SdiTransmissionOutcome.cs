// <copyright file="SdiTransmissionOutcome.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sdi;

namespace FatturaFacile.Application.Sdi.Documents;

/// <summary>
/// What a transmission the channel accepted leaves behind.
/// </summary>
/// <param name="Metadata">The SDI state of the invoice.</param>
/// <param name="Envelope">The envelope of the file.</param>
public sealed record SdiTransmissionOutcome(SdiInvoiceMetadata Metadata, FpaDocument Envelope);

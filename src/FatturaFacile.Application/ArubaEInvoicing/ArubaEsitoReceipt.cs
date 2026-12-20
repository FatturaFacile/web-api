// <copyright file="ArubaEsitoReceipt.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>The message Aruba created for an answer of the buyer.</summary>
/// <param name="MessageId">The identifier of the message.</param>
/// <param name="EsitoFilename">The name of the file of the answer.</param>
public sealed record ArubaEsitoReceipt(string MessageId, string EsitoFilename);

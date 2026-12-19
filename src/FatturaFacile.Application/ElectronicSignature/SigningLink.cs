// <copyright file="SigningLink.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ElectronicSignature;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>What an open signing link leads to.</summary>
/// <param name="Envelope">The envelope.</param>
/// <param name="Recipient">The recipient who holds the link.</param>
public sealed record SigningLink(SignatureEnvelope Envelope, SignatureRecipient Recipient);

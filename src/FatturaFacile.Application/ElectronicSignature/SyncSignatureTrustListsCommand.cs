// <copyright file="SyncSignatureTrustListsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Downloads the trusted lists again and replaces the trust anchors with what they hold.</summary>
/// <param name="Source">The only list to read (eu or ch); <see langword="null"/> reads them all.</param>
public sealed record SyncSignatureTrustListsCommand(string? Source) : ICommand<SignatureTrustListsDto>;

// <copyright file="GetDocumentSigningSettingsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Reads how the company signs documents.</summary>
public sealed record GetDocumentSigningSettingsQuery : IQuery<DocumentSigningSettingsDto>;

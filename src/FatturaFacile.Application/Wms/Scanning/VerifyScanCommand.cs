// <copyright file="VerifyScanCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Wms.Scanning.Workflows;

namespace FatturaFacile.Application.Wms.Scanning;

/// <summary>
/// Checks one scan of a guided flow without posting anything, and logs it.
/// </summary>
/// <param name="Workflow">The flow.</param>
/// <param name="Data">The scan and its context.</param>
public sealed record VerifyScanCommand(string Workflow, ScanFlowData Data) : ICommand<VerifiedScanDto>;

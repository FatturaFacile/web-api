// <copyright file="GetOcrConfigurationQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>Reads the extraction settings of the company; the first read creates them with their inbound address.</summary>
public sealed record GetOcrConfigurationQuery : IQuery<OcrConfigurationDto>;

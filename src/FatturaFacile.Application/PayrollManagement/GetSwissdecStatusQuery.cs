// <copyright file="GetSwissdecStatusQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Gets the Swissdec certification status of the payroll.</summary>
public sealed record GetSwissdecStatusQuery : IQuery<SwissdecStatusDto>;

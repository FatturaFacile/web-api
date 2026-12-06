// <copyright file="UpdateProcurementSettingsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Settings;

/// <summary>
/// Updates the procurement settings of the tenant ("PUT /procurement/settings").
/// </summary>
/// <param name="Input">The body of the request.</param>
public sealed record UpdateProcurementSettingsCommand(ProcurementSettingsInput Input) : ICommand<ProcurementSettingsDto>, ITransactionalRequest;

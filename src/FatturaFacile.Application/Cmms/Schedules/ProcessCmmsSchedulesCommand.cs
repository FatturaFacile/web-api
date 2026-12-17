// <copyright file="ProcessCmmsSchedulesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Cmms.Schedules;

/// <summary>The daily run of the current company: the due CMMS plans get their work order, the spare parts under threshold their reorder request.</summary>
public sealed record ProcessCmmsSchedulesCommand : ICommand<CmmsScheduleSummaryDto>;

// <copyright file="DismissCrmDuplicateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>Marks a candidate as not a duplicate.</summary>
/// <param name="Id">The candidate.</param>
public sealed record DismissCrmDuplicateCommand(Guid Id) : ICommand<CrmDuplicateCandidateDto>;

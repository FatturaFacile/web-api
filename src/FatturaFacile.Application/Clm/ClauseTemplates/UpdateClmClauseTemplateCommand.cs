// <copyright file="UpdateClmClauseTemplateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Clm.ClauseTemplates;

/// <summary>
/// Changes the sent fields of a clause template of the active company and raises its revision number.
/// </summary>
/// <param name="Id">The template.</param>
public sealed record UpdateClmClauseTemplateCommand(Guid Id) : ClmClauseTemplateFields, ICommand<ClmClauseTemplateDto>, ITransactionalRequest;

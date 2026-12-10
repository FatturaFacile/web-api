// <copyright file="CreateClmClauseTemplateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Clm.ClauseTemplates;

/// <summary>
/// Creates a clause template of the active company.
/// </summary>
public sealed record CreateClmClauseTemplateCommand : ClmClauseTemplateFields, ICommand<ClmClauseTemplateDto>, ITransactionalRequest;

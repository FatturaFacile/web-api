// <copyright file="ConfigureGovSodDocumentRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Governance;

/// <summary>Sets the segregation rule of one kind of document.</summary>
/// <param name="DocumentType">The kind of document.</param>
/// <param name="Input">The fields.</param>
public sealed record ConfigureGovSodDocumentRuleCommand(string DocumentType, GovSodDocumentRuleInput Input)
    : ICommand<GovSodDocumentRuleDto>, ITransactionalRequest;

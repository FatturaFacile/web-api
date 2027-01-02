// <copyright file="EvaluateCrmPartnerTiersCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Partners;

/// <summary>Recomputes the tier of every active partner.</summary>
public sealed record EvaluateCrmPartnerTiersCommand : ICommand<CrmTiersChangedDto>, ITransactionalRequest;

// <copyright file="DossierPartiesResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DebtCollection;

namespace FatturaFacile.Application.DebtCollection.Dossiers;

/// <summary>The creditor, the debtor and the competent office of an enforcement request.</summary>
/// <param name="Creditor">The company.</param>
/// <param name="Debtor">The customer.</param>
/// <param name="Office">The competent enforcement office, if one was found.</param>
public sealed record DossierPartiesResult(DossierParty Creditor, DossierParty Debtor, EnforcementOffice? Office);

// <copyright file="ImportCustomsDossierAssessmentsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Customs.Dossiers;

/// <summary>Brings the assessed duty and import VAT into a dossier as costs; running it twice changes nothing.</summary>
/// <param name="Id">The dossier.</param>
public sealed record ImportCustomsDossierAssessmentsCommand(Guid Id) : ICommand<IReadOnlyList<CustomsDossierChargeDto>>, ITransactionalRequest;

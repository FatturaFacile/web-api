// <copyright file="DeleteUsTaxExemptionCertificateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.UsTax;

/// <summary>
/// Deletes an exemption certificate (Laravel "UsTaxExemptionCertificateController@destroy").
/// </summary>
/// <param name="Id">The certificate identifier.</param>
public sealed record DeleteUsTaxExemptionCertificateCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;

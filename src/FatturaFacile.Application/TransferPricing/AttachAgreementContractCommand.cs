// <copyright file="AttachAgreementContractCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Attaches the signed contract to an agreement.</summary>
/// <param name="Id">The agreement.</param>
/// <param name="File">The uploaded file.</param>
public sealed record AttachAgreementContractCommand(Guid Id, AgreementContractFile? File) : ICommand<AgreementDto>, ITransactionalRequest;

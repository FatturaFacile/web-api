// <copyright file="UpdateRecurringContractCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Catalog.PriceLists;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.RecurringContracts;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.RecurringContracts.Contracts;

/// <summary>
/// Validates <see cref="UpdateRecurringContractCommand"/>.
/// </summary>
/// <param name="contacts">The contacts.</param>
/// <param name="terms">The payment terms.</param>
/// <param name="contracts">The contracts.</param>
/// <param name="products">The product lookup.</param>
public sealed class UpdateRecurringContractCommandValidator(
    IRepository<Contact> contacts,
    IRepository<PaymentTerm> terms,
    IRepository<RecurringContract> contracts,
    IProductLookup products)
    : RecurringContractFieldsValidator<UpdateRecurringContractCommand>(isCreate: false, command => command.Id, contacts, terms, contracts, products);

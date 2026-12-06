// <copyright file="DeleteAccountingTemplateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.AccountingTemplates;

/// <summary>
/// Handles <see cref="DeleteAccountingTemplateCommand"/> (Laravel "AccountingTemplateController@destroy").
/// </summary>
/// <param name="templates">The template repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteAccountingTemplateCommandHandler(IRepository<AccountingTemplate> templates, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteAccountingTemplateCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteAccountingTemplateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteAccountingTemplateCommand request, CancellationToken cancellationToken)
    {
        var template = await templates.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw AccountingTemplateErrors.Missing();
        if (template.TenantId is null || template.IsSystem)
        {
            throw AccountingTemplateErrors.ReadOnly();
        }

        templates.Remove(template);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}

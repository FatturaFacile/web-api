// <copyright file="SaveSignatureTemplateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.ElectronicSignature;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Handles <see cref="SaveSignatureTemplateCommand"/>.</summary>
/// <param name="templates">The templates.</param>
/// <param name="configs">The provider configurations.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SaveSignatureTemplateCommandHandler(IRepository<SignatureTemplate> templates, IRepository<SignatureProviderConfig> configs, IMapper mapper)
    : IRequestHandler<SaveSignatureTemplateCommand, SignatureTemplateDto>
{
    /// <inheritdoc/>
    public Task<SignatureTemplateDto> Handle(SaveSignatureTemplateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SignatureTemplateDto> HandleCoreAsync(SaveSignatureTemplateCommand request, CancellationToken cancellationToken)
    {
        var isNew = request.Id is null;
        var template = isNew
            ? new SignatureTemplate()
            : await templates.GetByIdAsync(request.Id!.Value, cancellationToken).ConfigureAwait(false) ?? throw SignatureErrors.TemplateRecordNotFound();
        if (request.ProviderConfigId is { } configId && await configs.GetByIdAsync(configId, cancellationToken).ConfigureAwait(false) is null)
        {
            throw SignatureErrors.ProviderNotFound();
        }

        template.Name = request.Name!.Trim();
        template.DocumentType = request.DocumentType!;
        template.RequiredLevel = request.RequiredLevel!;
        template.Jurisdiction = request.Jurisdiction!;
        template.ProviderConfigId = request.ProviderConfigId;
        template.RoutingMode = request.RoutingMode!;
        template.ExpirationDays = request.ExpirationDays!.Value;
        IReadOnlyList<int> reminderDays = [.. (request.ReminderDays ?? []).Distinct().Order()];
        template.ReminderDaysJson = reminderDays.Count > 0 ? SignatureJson.Write(reminderDays) : null;
        template.MinAmount = request.MinAmount is { } amount ? Math.Round(amount, 2, MidpointRounding.AwayFromZero) : null;
        template.AmountCurrency = request.AmountCurrency;
        template.IsActive = request.IsActive!.Value;
        if (isNew)
        {
            await templates.AddAsync(template, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            templates.Update(template);
        }

        return mapper.Map<SignatureTemplateDto>(template);
    }
}

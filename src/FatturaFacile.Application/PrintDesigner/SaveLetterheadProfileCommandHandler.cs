// <copyright file="SaveLetterheadProfileCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Domain.PrintDesigner;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Handles <see cref="SaveLetterheadProfileCommand"/>.</summary>
/// <param name="profiles">The letterhead profiles.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SaveLetterheadProfileCommandHandler(IRepository<TenantLetterheadProfile> profiles, IMapper mapper)
    : IRequestHandler<SaveLetterheadProfileCommand, PrintLetterheadProfileDto>
{
    /// <inheritdoc/>
    public Task<PrintLetterheadProfileDto> Handle(SaveLetterheadProfileCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string? Json(JsonElement? value) => value is { ValueKind: JsonValueKind.Object or JsonValueKind.Array } element ? element.GetRawText() : null;

    private static void Apply(TenantLetterheadProfile profile, SaveLetterheadProfileCommand request)
    {
        profile.BrandName = request.BrandName!.Trim();
        profile.LogoAssetPath = request.LogoAssetPath.HasValue ? request.LogoAssetPath.Value : profile.LogoAssetPath;
        profile.SecondaryLogoPath = request.SecondaryLogoPath.HasValue ? request.SecondaryLogoPath.Value : profile.SecondaryLogoPath;
        profile.HeaderHtmlJson = request.HeaderHtml.HasValue ? Json(request.HeaderHtml.Value) : profile.HeaderHtmlJson;
        profile.FooterHtmlJson = request.FooterHtml.HasValue ? Json(request.FooterHtml.Value) : profile.FooterHtmlJson;
        profile.PrimaryColorHex = request.PrimaryColorHex.HasValue ? request.PrimaryColorHex.Value : profile.PrimaryColorHex;
        profile.AccentColorHex = request.AccentColorHex.HasValue ? request.AccentColorHex.Value : profile.AccentColorHex;
        profile.IbanChf = request.IbanChf.HasValue ? request.IbanChf.Value : profile.IbanChf;
        profile.IbanEur = request.IbanEur.HasValue ? request.IbanEur.Value : profile.IbanEur;
        profile.QrIban = request.QrIban.HasValue ? request.QrIban.Value : profile.QrIban;
    }

    private async Task<PrintLetterheadProfileDto> HandleCoreAsync(SaveLetterheadProfileCommand request, CancellationToken cancellationToken)
    {
        var isNew = request.Id is null;
        var profile = isNew
            ? new TenantLetterheadProfile()
            : await profiles.GetByIdAsync(request.Id!.Value, cancellationToken).ConfigureAwait(false) ?? throw PrintDesignerErrors.LetterheadNotFound();
        Apply(profile, request);
        var makeDefault = request.IsDefault.Value == true;
        if (isNew)
        {
            // The first profile of a company is its default.
            makeDefault |= await profiles.CountAsync(predicate: null, cancellationToken).ConfigureAwait(false) == 0;
            await profiles.AddAsync(profile, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            profiles.Update(profile);
        }

        if (makeDefault)
        {
            await MakeDefaultAsync(profile, cancellationToken).ConfigureAwait(false);
        }

        return mapper.Map<PrintLetterheadProfileDto>(profile);
    }

    private async Task MakeDefaultAsync(TenantLetterheadProfile profile, CancellationToken cancellationToken)
    {
        var id = profile.Id;
        var others = await profiles.ListAsync(p => p.Id != id && p.IsDefault, cancellationToken).ConfigureAwait(false);
        foreach (var other in others)
        {
            other.IsDefault = false;
            profiles.Update(other);
        }

        profile.IsDefault = true;
    }
}

// <copyright file="NotificationMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Realtime;
using FatturaFacile.Domain.Platform;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>The mapping of the inbox.</summary>
public sealed class NotificationMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="NotificationMappingProfile"/> class.</summary>
    public NotificationMappingProfile()
    {
        CreateMap<UserNotification, NotificationPayload>().ConvertUsing(source => Present(source));
    }

    private static NotificationPayload Present(UserNotification source) => new(
        source.Id.ToString(),
        source.Type,
        new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["category"] = source.Category,
            ["title"] = source.Title,
            ["body"] = source.Body,
            ["url"] = source.Url,
        },
        Utc(source.ReadAt),
        Utc(source.CreatedAt) ?? default);

    private static DateTimeOffset? Utc(DateTime? value) =>
        value is { } at ? new DateTimeOffset(DateTime.SpecifyKind(at, DateTimeKind.Utc)) : null;
}

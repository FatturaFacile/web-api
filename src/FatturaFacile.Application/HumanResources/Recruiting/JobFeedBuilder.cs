// <copyright file="JobFeedBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text;
using System.Xml.Linq;
using FatturaFacile.Application.Reports.Links;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Builds what the careers page shows of the published openings: the links, the public jobs and the JSON and RSS feeds.</summary>
/// <param name="openings">The job openings.</param>
/// <param name="departments">The departments.</param>
/// <param name="links">The address of the web application the links point to.</param>
/// <param name="clock">The clock.</param>
public sealed class JobFeedBuilder(IRepository<JobOpening> openings, IRepository<Department> departments, IOptions<ReportLinkOptions> links, TimeProvider clock)
{
    /// <summary>The XML namespace of the job elements of the RSS feed.</summary>
    public const string JobsNamespace = "urn:fatturafacile:jobs";

    /// <summary>Gets the published openings of the active company: never an internal opening, never one whose closing day has passed.</summary>
    /// <returns>The query.</returns>
    public IQueryable<JobOpening> PublicQuery() => PublicJobOpenings.Of(openings.Query(), Today());

    /// <summary>Lists the published openings of the active company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The openings.</returns>
    public Task<IReadOnlyList<JobOpening>> PublicListAsync(CancellationToken cancellationToken) =>
        openings.ListAsync(PublicJobOpenings.Predicate(Today()), cancellationToken);

    /// <summary>Finds a published opening of the active company.</summary>
    /// <param name="id">The opening.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The opening, or <see langword="null"/> when it is not published.</returns>
    public async Task<JobOpening?> PublicOneAsync(Guid id, CancellationToken cancellationToken) =>
        (await PublicListAsync(cancellationToken).ConfigureAwait(false)).FirstOrDefault(x => x.Id == id);

    /// <summary>Gets the link of an opening on the careers page.</summary>
    /// <param name="slug">The careers slug.</param>
    /// <param name="id">The opening.</param>
    /// <returns>The link.</returns>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "S3995:URI return values should not be strings", Justification = "The link is written into JSON and RSS texts.")]
    public string JobUrl(string slug, Guid id) => $"{CareersUrl(slug)}/jobs/{id}";

    /// <summary>Gets the link of the careers page.</summary>
    /// <param name="slug">The careers slug.</param>
    /// <returns>The link.</returns>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "S3995:URI return values should not be strings", Justification = "The link is written into JSON and RSS texts.")]
    public string CareersUrl(string slug) => $"{links.Value.FrontendUrl.TrimEnd('/')}/careers/{Uri.EscapeDataString(slug)}";

    /// <summary>Reads the names of the departments of openings.</summary>
    /// <param name="source">The openings.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The names by department.</returns>
    public Task<IReadOnlyDictionary<Guid, string>> DepartmentNamesAsync(IEnumerable<JobOpening> source, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(source);
        return NamesAsync([.. source], cancellationToken);
    }

    /// <summary>Builds the JSON feed.</summary>
    /// <param name="careers">The company.</param>
    /// <param name="company">The company name shown.</param>
    /// <param name="locale">The language asked for, or <see langword="null"/> for every published language.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The feed.</returns>
    public Task<JobFeedDto> JsonAsync(CareersTenant careers, string company, string? locale, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(careers);
        return JsonCoreAsync(careers, company, locale, cancellationToken);
    }

    /// <summary>Builds the RSS 2.0 feed.</summary>
    /// <param name="careers">The company.</param>
    /// <param name="company">The company name shown.</param>
    /// <param name="locale">The language asked for, or <see langword="null"/> for every published language.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The XML document.</returns>
    public Task<string> RssAsync(CareersTenant careers, string company, string? locale, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(careers);
        return RssCoreAsync(careers, company, locale, cancellationToken);
    }

    private static string Iso(DateTime value) => DateTime.SpecifyKind(value, DateTimeKind.Utc).ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture);

    private static string Rfc2822(DateTime value) => DateTime.SpecifyKind(value, DateTimeKind.Utc).ToString("ddd, dd MMM yyyy HH:mm:ss 'GMT'", CultureInfo.InvariantCulture);

    private static string Paragraphs(string text) => WebUtility.HtmlEncode(text).ReplaceLineEndings("<br>\n");

    private static string DescriptionHtml(JobOpeningTranslation texts, string locale)
    {
        var html = new StringBuilder("<p>").Append(Paragraphs(texts.Description ?? string.Empty)).Append("</p>");
        foreach (var (section, text) in new[] { ("requirements", texts.Requirements), ("benefits", texts.Benefits) })
        {
            if (!string.IsNullOrWhiteSpace(text))
            {
                _ = html.Append("<h3>").Append(WebUtility.HtmlEncode(RecruitingTexts.SectionLabel(section, locale))).Append("</h3><p>").Append(Paragraphs(text.Trim())).Append("</p>");
            }
        }

        return html.ToString();
    }

    private DateOnly Today() => DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);

    private async Task<IReadOnlyDictionary<Guid, string>> NamesAsync(List<JobOpening> source, CancellationToken cancellationToken)
    {
        var ids = source.Where(x => x.DepartmentId != null).Select(x => x.DepartmentId).Distinct().ToList();
        IReadOnlyList<Department> found = [];
        if (ids.Count > 0)
        {
            found = await departments.ListAsync(x => ids.Contains(x.Id), cancellationToken).ConfigureAwait(false);
        }

        return found.ToDictionary(x => x.Id, x => x.Name);
    }

    private async Task<JobFeedDto> JsonCoreAsync(CareersTenant careers, string company, string? locale, CancellationToken cancellationToken)
    {
        var slug = careers.Settings.CareersSlug!;
        var entries = await EntriesAsync(locale, cancellationToken).ConfigureAwait(false);
        var names = await DepartmentNamesAsync(entries.Select(x => x.Opening), cancellationToken).ConfigureAwait(false);
        return new JobFeedDto
        {
            Company = company,
            GeneratedAt = Iso(clock.GetUtcNow().UtcDateTime),
            Jobs =
            [
                .. entries.Select(entry =>
                {
                    var (chosen, texts) = JobOpeningTexts.Localized(entry.Opening, entry.Locale);
                    var url = JobUrl(slug, entry.Opening.Id);
                    return new JobFeedEntryDto
                    {
                        Id = entry.Opening.Id,
                        Url = url,
                        ApplyUrl = url,
                        Title = texts.Title ?? entry.Opening.Reference,
                        DescriptionHtml = DescriptionHtml(texts, chosen),
                        Locale = chosen,
                        Department = entry.Opening.DepartmentId is { } department ? names.GetValueOrDefault(department) : null,
                        Location = entry.Opening.LocationSite,
                        EmploymentType = entry.Opening.EmploymentType,
                        SalaryRangePublic = JobOpeningViews.SalaryOf(entry.Opening),
                        PublishedAt = entry.Opening.PublishedAt is { } published ? Iso(published) : null,
                        ValidThrough = entry.Opening.ClosesAt?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                    };
                }),
            ],
        };
    }

    private async Task<string> RssCoreAsync(CareersTenant careers, string company, string? locale, CancellationToken cancellationToken)
    {
        var slug = careers.Settings.CareersSlug!;
        var entries = await EntriesAsync(locale, cancellationToken).ConfigureAwait(false);
        var names = await DepartmentNamesAsync(entries.Select(x => x.Opening), cancellationToken).ConfigureAwait(false);
        XNamespace jobs = JobsNamespace;
        var lastBuild = entries.Select(x => x.Opening.UpdatedAt).FirstOrDefault(x => x != null) ?? clock.GetUtcNow().UtcDateTime;
        var intro = CareersTexts.Localized(careers.Settings.Intro, locale);
        var channel = new XElement(
            "channel",
            new XElement("title", company),
            new XElement("link", CareersUrl(slug)),
            new XElement("description", intro.Length > 0 ? intro : company),
            new XElement("language", locale ?? RecruitingLocales.English),
            new XElement("lastBuildDate", Rfc2822(lastBuild)));
        foreach (var entry in entries)
        {
            channel.Add(Item(entry, slug, names, jobs));
        }

        var root = new XElement("rss", new XAttribute("version", "2.0"), new XAttribute(XNamespace.Xmlns + "jobs", JobsNamespace), channel);
        return $"<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n{root}";
    }

    private XElement Item((JobOpening Opening, string? Locale) entry, string slug, IReadOnlyDictionary<Guid, string> names, XNamespace jobs)
    {
        var opening = entry.Opening;
        var (chosen, texts) = JobOpeningTexts.Localized(opening, entry.Locale);
        var item = new XElement(
            "item",
            new XElement("title", texts.Title ?? opening.Reference),
            new XElement("link", JobUrl(slug, opening.Id)),
            new XElement("guid", new XAttribute("isPermaLink", "false"), $"{opening.Id}-{chosen}"),
            new XElement("pubDate", Rfc2822(opening.PublishedAt ?? opening.CreatedAt ?? clock.GetUtcNow().UtcDateTime)),
            new XElement("description", new XCData(DescriptionHtml(texts, chosen).Replace("]]>", "]]&gt;", StringComparison.Ordinal))));
        if (opening.DepartmentId is { } department && names.TryGetValue(department, out var name))
        {
            item.Add(new XElement("category", name));
        }

        item.Add(new XElement(jobs + "location", opening.LocationSite), new XElement(jobs + "employmentType", opening.EmploymentType));
        if (JobOpeningViews.SalaryOf(opening) is { } salary)
        {
            var element = new XElement(jobs + "salary", new XAttribute("currency", salary.Currency), new XAttribute("period", salary.Period));
            if (salary.Min is { } min)
            {
                element.Add(new XAttribute("min", JobOpeningTexts.Money(min)));
            }

            if (salary.Max is { } max)
            {
                element.Add(new XAttribute("max", JobOpeningTexts.Money(max)));
            }

            item.Add(element);
        }

        return item;
    }

    private async Task<List<(JobOpening Opening, string? Locale)>> EntriesAsync(string? locale, CancellationToken cancellationToken)
    {
        var list = new List<(JobOpening, string?)>();
        foreach (var opening in (await PublicListAsync(cancellationToken).ConfigureAwait(false)).OrderByDescending(x => x.PublishedAt).ThenBy(x => x.Id))
        {
            if (!string.IsNullOrEmpty(locale))
            {
                list.Add((opening, locale));
                continue;
            }

            var languages = JobOpeningTexts.Languages(opening.PublishedLanguages);
            foreach (var language in languages.Count > 0 ? languages.Cast<string?>().ToList() : [null])
            {
                list.Add((opening, language));
            }
        }

        return list;
    }
}

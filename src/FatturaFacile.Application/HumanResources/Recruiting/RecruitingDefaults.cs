// <copyright file="RecruitingDefaults.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>The texts the recruiting e-mails are built from until a company writes its own.</summary>
public static class RecruitingDefaults
{
    private static readonly Dictionary<string, Dictionary<string, string>> StageMessages = new(StringComparer.Ordinal)
    {
        ["it"] = new(StringComparer.Ordinal)
        {
            [ApplicationStages.Applied] = "abbiamo ricevuto la tua candidatura per la posizione \"{{job_title}}\". Ti contatteremo non appena l'avremo valutata.",
            [ApplicationStages.HrScreening] = "la tua candidatura per \"{{job_title}}\" è passata alla fase di screening HR. Ti contatteremo a breve per un primo colloquio.",
            [ApplicationStages.TechnicalInterview] = "vorremmo invitarti a un colloquio tecnico per la posizione \"{{job_title}}\". Ti scriveremo per concordare data e ora.",
            [ApplicationStages.ManagerInterview] = "vorremmo invitarti a un colloquio con il responsabile per la posizione \"{{job_title}}\". Ti scriveremo per concordare data e ora.",
            [ApplicationStages.OfferExtended] = "siamo lieti di inviarti un'offerta per la posizione \"{{job_title}}\". Troverai i dettagli in una comunicazione separata.",
            [ApplicationStages.Hired] = "benvenuto/a in {{company_name}}! Siamo felici di averti con noi come \"{{job_title}}\".",
            [ApplicationStages.Rejected] = "ti ringraziamo per l'interesse per la posizione \"{{job_title}}\". Purtroppo abbiamo deciso di proseguire con altri candidati.",
        },
        ["de"] = new(StringComparer.Ordinal)
        {
            [ApplicationStages.Applied] = "wir haben Ihre Bewerbung für die Stelle \"{{job_title}}\" erhalten. Wir melden uns, sobald wir sie geprüft haben.",
            [ApplicationStages.HrScreening] = "Ihre Bewerbung für \"{{job_title}}\" befindet sich im HR-Screening. Wir melden uns in Kürze für ein erstes Gespräch.",
            [ApplicationStages.TechnicalInterview] = "wir möchten Sie zu einem Fachgespräch für die Stelle \"{{job_title}}\" einladen. Wir melden uns zur Terminvereinbarung.",
            [ApplicationStages.ManagerInterview] = "wir möchten Sie zu einem Gespräch mit der Führungskraft für die Stelle \"{{job_title}}\" einladen. Wir melden uns zur Terminvereinbarung.",
            [ApplicationStages.OfferExtended] = "wir freuen uns, Ihnen ein Angebot für die Stelle \"{{job_title}}\" zu unterbreiten. Die Details erhalten Sie separat.",
            [ApplicationStages.Hired] = "willkommen bei {{company_name}}! Wir freuen uns, Sie als \"{{job_title}}\" im Team zu haben.",
            [ApplicationStages.Rejected] = "vielen Dank für Ihr Interesse an der Stelle \"{{job_title}}\". Leider haben wir uns für andere Kandidierende entschieden.",
        },
        ["fr"] = new(StringComparer.Ordinal)
        {
            [ApplicationStages.Applied] = "nous avons bien reçu votre candidature pour le poste « {{job_title}} ». Nous vous contacterons dès que nous l'aurons examinée.",
            [ApplicationStages.HrScreening] = "votre candidature pour « {{job_title}} » est en cours de présélection RH. Nous vous contacterons prochainement pour un premier entretien.",
            [ApplicationStages.TechnicalInterview] = "nous souhaitons vous inviter à un entretien technique pour le poste « {{job_title}} ». Nous vous écrirons pour fixer un rendez-vous.",
            [ApplicationStages.ManagerInterview] = "nous souhaitons vous inviter à un entretien avec le responsable pour le poste « {{job_title}} ». Nous vous écrirons pour fixer un rendez-vous.",
            [ApplicationStages.OfferExtended] = "nous avons le plaisir de vous adresser une offre pour le poste « {{job_title}} ». Vous recevrez les détails séparément.",
            [ApplicationStages.Hired] = "bienvenue chez {{company_name}} ! Nous sommes ravis de vous accueillir en tant que « {{job_title}} ».",
            [ApplicationStages.Rejected] = "nous vous remercions de votre intérêt pour le poste « {{job_title}} ». Nous avons malheureusement décidé de poursuivre avec d'autres candidats.",
        },
        ["en"] = new(StringComparer.Ordinal)
        {
            [ApplicationStages.Applied] = "we have received your application for the position \"{{job_title}}\". We will get back to you as soon as we have reviewed it.",
            [ApplicationStages.HrScreening] = "your application for \"{{job_title}}\" has moved to HR screening. We will contact you shortly for a first conversation.",
            [ApplicationStages.TechnicalInterview] = "we would like to invite you to a technical interview for the position \"{{job_title}}\". We will write to you to agree on a date.",
            [ApplicationStages.ManagerInterview] = "we would like to invite you to an interview with the hiring manager for the position \"{{job_title}}\". We will write to you to agree on a date.",
            [ApplicationStages.OfferExtended] = "we are pleased to send you an offer for the position \"{{job_title}}\". You will receive the details separately.",
            [ApplicationStages.Hired] = "welcome to {{company_name}}! We are happy to have you on board as \"{{job_title}}\".",
            [ApplicationStages.Rejected] = "thank you for your interest in the position \"{{job_title}}\". Unfortunately we have decided to move forward with other candidates.",
        },
    };

    private static readonly Dictionary<string, (string Greeting, string Closing, string Subject)> Frames = new(StringComparer.Ordinal)
    {
        ["it"] = ("Gentile {{candidate_name}},", "Cordiali saluti,\n{{company_name}}", "{{company_name}} - {{job_title}}: {{stage_label}}"),
        ["de"] = ("Guten Tag {{candidate_name}},", "Freundliche Grüsse\n{{company_name}}", "{{company_name}} - {{job_title}}: {{stage_label}}"),
        ["fr"] = ("Bonjour {{candidate_name}},", "Meilleures salutations,\n{{company_name}}", "{{company_name}} - {{job_title}} : {{stage_label}}"),
        ["en"] = ("Dear {{candidate_name}},", "Kind regards,\n{{company_name}}", "{{company_name}} - {{job_title}}: {{stage_label}}"),
    };

    /// <summary>Builds the e-mail sent when an application reaches a stage, in one locale.</summary>
    /// <param name="stage">The stage (see <see cref="ApplicationStages"/>).</param>
    /// <param name="locale">The locale (see <see cref="RecruitingLocales"/>).</param>
    /// <returns>The subject and the body, with the placeholders still in them.</returns>
    public static (string Subject, string Body) EmailTemplate(string stage, string locale)
    {
        ArgumentNullException.ThrowIfNull(stage);
        ArgumentNullException.ThrowIfNull(locale);
        var language = RecruitingLocales.LanguageOf(locale);
        var (greeting, closing, subject) = Frames[language];
        var message = StageMessages[language][stage];
        var sentence = char.ToUpperInvariant(message[0]) + message[1..];
        return (subject, $"{greeting}\n\n{sentence}\n\n{closing}");
    }
}

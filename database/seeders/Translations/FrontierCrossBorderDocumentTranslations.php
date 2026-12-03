<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * Labels of the documents of the cross-border (IT-CH) frontier workers (issue #289): the Swiss salary certificate with the
 * annotations of box 15, the border return attestation, the Art. 165 TUIR statement and the cantonal compensation file.
 * Each entry is [it, en, de, fr]. Legal acronyms (AVS, IRPEF, TUIR, ISTAT, UID) stay untranslated. Placeholders are written {name}.
 */
final class FrontierCrossBorderDocumentTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return [
            'XBORDER_PDF.YES' => ['Sì', 'Yes', 'Ja', 'Oui'],
            'XBORDER_PDF.NO' => ['No', 'No', 'Nein', 'Non'],

            'XBORDER_PDF.CERT_TITLE' => ['Certificato di salario', 'Salary certificate', 'Lohnausweis', 'Certificat de salaire'],
            'XBORDER_PDF.CERT_EMPLOYER' => ['Datore di lavoro', 'Employer', 'Arbeitgeber', 'Employeur'],
            'XBORDER_PDF.CERT_EMPLOYEE' => ['Collaboratore', 'Employee', 'Arbeitnehmer', 'Collaborateur'],
            'XBORDER_PDF.CERT_BIRTH_DATE' => ['Data di nascita', 'Date of birth', 'Geburtsdatum', 'Date de naissance'],
            'XBORDER_PDF.CERT_PERMIT' => ['Permesso', 'Permit', 'Bewilligung', 'Permis'],
            'XBORDER_PDF.CERT_PERIOD' => ['Periodo', 'Period', 'Zeitraum', 'Période'],
            'XBORDER_PDF.CERT_GROSS' => ['Salario lordo', 'Gross salary', 'Bruttolohn', 'Salaire brut'],
            'XBORDER_PDF.CERT_SOCIAL' => ['Contributi AVS/AI/IPG, AD, AINF, LPP', 'AVS/AI/IPG, AD, AINF, LPP contributions', 'AHV/IV/EO-, ALV-, UVG-, BVG-Beiträge', 'Cotisations AVS/AI/APG, AC, LAA, LPP'],
            'XBORDER_PDF.CERT_TAX' => ['Imposta alla fonte', 'Withholding tax', 'Quellensteuer', 'Impôt à la source'],
            'XBORDER_PDF.CERT_NET' => ['Salario netto', 'Net salary', 'Nettolohn', 'Salaire net'],
            'XBORDER_PDF.CERT_BOX15' => ['Osservazioni (cifra 15)', 'Remarks (box 15)', 'Bemerkungen (Ziffer 15)', 'Observations (chiffre 15)'],
            'XBORDER_PDF.CERT_REMARK_OLD' => [
                'Lavoratore frontaliere: regime transitorio, imposizione esclusiva in Svizzera.',
                'Frontier worker: transitional regime, taxed exclusively in Switzerland.',
                'Grenzgänger: Übergangsregelung, ausschliessliche Besteuerung in der Schweiz.',
                'Frontalier : régime transitoire, imposition exclusive en Suisse.',
            ],
            'XBORDER_PDF.CERT_REMARK_NEW' => [
                'Lavoratore frontaliere: nuovo regime, imposta alla fonte svizzera all’80 % e tassazione concorrente in Italia.',
                'Frontier worker: new regime, Swiss withholding tax at 80 % and concurrent taxation in Italy.',
                'Grenzgänger: neue Regelung, Schweizer Quellensteuer zu 80 % und konkurrierende Besteuerung in Italien.',
                'Frontalier : nouveau régime, impôt à la source suisse à 80 % et imposition concurrente en Italie.',
            ],
            'XBORDER_PDF.CERT_REMARK_TELEWORK' => [
                'Telelavoro in Italia: {percent} % dei giorni lavorativi.',
                'Teleworking in Italy: {percent} % of the working days.',
                'Telearbeit in Italien: {percent} % der Arbeitstage.',
                'Télétravail en Italie : {percent} % des jours ouvrables.',
            ],
            'XBORDER_PDF.CERT_REMARK_MUNICIPALITY' => [
                'Comune di residenza: {name} (ISTAT {istat}).',
                'Municipality of residence: {name} (ISTAT {istat}).',
                'Wohngemeinde: {name} (ISTAT {istat}).',
                'Commune de résidence : {name} (ISTAT {istat}).',
            ],

            'XBORDER_PDF.ATT_TITLE' => ['Attestazione dei giorni di presenza e di rientro', 'Attendance and border return attestation', 'Bescheinigung der Anwesenheits- und Rückkehrtage', 'Attestation des jours de présence et de retour'],
            'XBORDER_PDF.ATT_DAYS_CH' => ['Giorni lavorati in Svizzera', 'Days worked in Switzerland', 'In der Schweiz gearbeitete Tage', 'Jours travaillés en Suisse'],
            'XBORDER_PDF.ATT_REMOTE' => ['Giorni di telelavoro in Italia', 'Teleworking days in Italy', 'Telearbeitstage in Italien', 'Jours de télétravail en Italie'],
            'XBORDER_PDF.ATT_TRAVEL' => ['Giorni di trasferta', 'Business travel days', 'Dienstreisetage', 'Jours de déplacement professionnel'],
            'XBORDER_PDF.ATT_LEAVE' => ['Giorni di assenza e ferie', 'Leave and holiday days', 'Abwesenheits- und Ferientage', 'Jours d’absence et de vacances'],
            'XBORDER_PDF.ATT_DAILY_RETURN' => ['Giorni con rientro giornaliero', 'Days with daily return', 'Tage mit täglicher Rückkehr', 'Jours avec retour quotidien'],
            'XBORDER_PDF.ATT_NIGHTS' => ['Notti fuori casa', 'Nights away from home', 'Auswärtige Übernachtungen', 'Nuits hors du domicile'],
            'XBORDER_PDF.ATT_COMPLIANT' => ['Requisito del rientro giornaliero rispettato', 'Daily return requirement met', 'Erfordernis der täglichen Rückkehr erfüllt', 'Exigence du retour quotidien respectée'],

            'XBORDER_PDF.STMT_TITLE' => ['Prospetto per la dichiarazione dei redditi IT (art. 165 TUIR)', 'Italian tax return statement (art. 165 TUIR)', 'Aufstellung für die italienische Steuererklärung (Art. 165 TUIR)', 'Relevé pour la déclaration fiscale italienne (art. 165 TUIR)'],
            'XBORDER_PDF.STMT_NOT_APPLICABLE' => [
                'Il regime del lavoratore non prevede la tassazione IRPEF: nessun credito d’imposta.',
                'The worker’s regime is not subject to IRPEF: no foreign tax credit.',
                'Die Regelung des Arbeitnehmers sieht keine IRPEF-Besteuerung vor: keine Steuergutschrift.',
                'Le régime du travailleur n’est pas soumis à l’IRPEF : aucun crédit d’impôt.',
            ],
            'XBORDER_PDF.STMT_RATE' => ['Cambio medio CHF/EUR', 'Average CHF/EUR rate', 'Durchschnittskurs CHF/EUR', 'Taux moyen CHF/EUR'],
            'XBORDER_PDF.STMT_GROSS_CHF' => ['Reddito lordo transfrontaliero (CHF)', 'Gross cross-border income (CHF)', 'Bruttoeinkommen grenzüberschreitend (CHF)', 'Revenu brut transfrontalier (CHF)'],
            'XBORDER_PDF.STMT_GROSS_EUR' => ['Reddito lordo transfrontaliero (EUR)', 'Gross cross-border income (EUR)', 'Bruttoeinkommen grenzüberschreitend (EUR)', 'Revenu brut transfrontalier (EUR)'],
            'XBORDER_PDF.STMT_SOCIAL' => ['Contributi sociali obbligatori svizzeri deducibili', 'Deductible Swiss mandatory social contributions', 'Abziehbare obligatorische Schweizer Sozialbeiträge', 'Cotisations sociales obligatoires suisses déductibles'],
            'XBORDER_PDF.STMT_FRANCHIGIA' => ['Franchigia', 'Tax-free allowance', 'Freibetrag', 'Franchise'],
            'XBORDER_PDF.STMT_BASE' => ['Base imponibile IRPEF', 'IRPEF taxable base', 'IRPEF-Bemessungsgrundlage', 'Base imposable IRPEF'],
            'XBORDER_PDF.STMT_BRACKETS' => ['Scaglioni IRPEF', 'IRPEF brackets', 'IRPEF-Stufen', 'Tranches IRPEF'],
            'XBORDER_PDF.STMT_IRPEF' => ['IRPEF dovuta', 'IRPEF due', 'Geschuldete IRPEF', 'IRPEF due'],
            'XBORDER_PDF.STMT_CREDIT_TITLE' => ['Credito per le imposte pagate all’estero', 'Foreign tax credit', 'Anrechnung ausländischer Steuern', 'Crédit pour impôts payés à l’étranger'],
            'XBORDER_PDF.STMT_SWISS_PAID' => ['Imposta alla fonte svizzera definitiva (quota 80 %)', 'Definitive Swiss withholding tax (80 % share)', 'Definitive Schweizer Quellensteuer (Anteil 80 %)', 'Impôt à la source suisse définitif (part de 80 %)'],
            'XBORDER_PDF.STMT_CREDIT' => ['Credito d’imposta art. 165 TUIR', 'Art. 165 TUIR tax credit', 'Steuergutschrift Art. 165 TUIR', 'Crédit d’impôt art. 165 TUIR'],
            'XBORDER_PDF.STMT_EXCESS' => ['Credito eccedente non utilizzabile', 'Unused excess credit', 'Nicht nutzbare Gutschrift', 'Crédit excédentaire inutilisable'],
            'XBORDER_PDF.STMT_RESIDUAL' => ['IRPEF residua da versare in Italia', 'Residual IRPEF due in Italy', 'Verbleibende IRPEF in Italien', 'IRPEF résiduelle due en Italie'],

            'XBORDER_PDF.COMP_ISTAT' => ['Codice ISTAT', 'ISTAT code', 'ISTAT-Code', 'Code ISTAT'],
            'XBORDER_PDF.COMP_NAME' => ['Comune', 'Municipality', 'Gemeinde', 'Commune'],
            'XBORDER_PDF.COMP_PROVINCE' => ['Provincia', 'Province', 'Provinz', 'Province'],
            'XBORDER_PDF.COMP_WORKERS' => ['Lavoratori', 'Workers', 'Arbeitnehmer', 'Travailleurs'],
            'XBORDER_PDF.COMP_DAYS' => ['Giorni lavorati in Svizzera', 'Days worked in Switzerland', 'In der Schweiz gearbeitete Tage', 'Jours travaillés en Suisse'],
            'XBORDER_PDF.COMP_GROSS' => ['Retribuzione lorda (CHF)', 'Gross remuneration (CHF)', 'Bruttovergütung (CHF)', 'Rémunération brute (CHF)'],
            'XBORDER_PDF.COMP_TAX' => ['Imposta alla fonte riscossa (CHF)', 'Withholding tax collected (CHF)', 'Erhobene Quellensteuer (CHF)', 'Impôt à la source perçu (CHF)'],
            'XBORDER_PDF.COMP_NOTE' => [
                'Dati per la compensazione finanziaria cantonale ai comuni di frontiera: il tracciato è di questa applicazione e non è un formato ufficiale.',
                'Data for the cantonal financial compensation to the border municipalities: the layout belongs to this application and is not an official format.',
                'Daten für den kantonalen Finanzausgleich an die Grenzgemeinden: das Layout stammt von dieser Anwendung und ist kein offizielles Format.',
                'Données pour la compensation financière cantonale aux communes frontalières : le format est celui de cette application et n’est pas officiel.',
            ],
        ];
    }

    /**
     * @return array<string, string>
     */
    public static function all(string $locale): array
    {
        $index = match ($locale) {
            'it' => 0,
            'en' => 1,
            'de' => 2,
            'fr' => 3,
            default => throw new InvalidArgumentException("Unsupported locale [{$locale}]."),
        };

        $resolved = [];

        foreach (self::definitions() as $key => $tuple) {
            $resolved[$key] = $tuple[$index];
        }

        return $resolved;
    }
}

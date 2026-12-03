<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

/**
 * Frontend & API localization strings for Mod 068 (Employee Master Data & Digital Dossier).
 * Supports it-CH, de-CH, fr-CH, en, it-IT.
 */
final class HcmDossierFrontendTranslations
{
    /**
     * @return array<string, string>
     */
    public static function all(string $locale): array
    {
        $index = match ($locale) {
            'it-CH', 'it' => 0,
            'de-CH', 'de' => 1,
            'fr-CH', 'fr' => 2,
            'en' => 3,
            'it-IT' => 4,
            default => 3,
        };

        $translations = [];
        foreach (self::entries() as $key => $tuple) {
            $translations[$key] = $tuple[$index];
        }

        return $translations;
    }

    /**
     * Order: [it-CH, de-CH, fr-CH, en, it-IT]
     *
     * @return array<string, list<string>>
     */
    private static function entries(): array
    {
        return [
            'HCM.DOSSIER.TITLE' => ['Dossier Dipendente 360°', 'Mitarbeiterdossier 360°', 'Dossier Employé 360°', 'Employee 360° Dossier', 'Dossier Dipendente 360°'],
            'HCM.DIRECTORY.TITLE' => ['Anagrafica Dipendenti', 'Mitarbeiterverzeichnis', 'Annuaire des Employés', 'Employee Directory', 'Anagrafica Dipendenti'],
            'HCM.SPLITTER.TITLE' => ['Suddivisione Cedolini PDF', 'Lohnabrechnung PDF-Splitter', 'Séparateur PDF Fiches de Paie', 'Bulk PDF Payslip Splitter', 'Suddivisione Cedolini PDF'],
            'HCM.ESS.TITLE' => ['Il Mio Dossier', 'Mein Dossier', 'Mon Dossier', 'My Digital Dossier', 'Il Mio Dossier'],
            'HCM.ALERTS.TITLE' => ['Avvisi di Conformità', 'Compliance-Warnungen', 'Alertes de Conformité', 'Compliance & Expiration Alerts', 'Avvisi di Conformità'],

            'HCM.TAB.IDENTITY' => ['Identità & Fiscale', 'Identität & Steuern', 'Identité & Fiscalité', 'Personal & Fiscal Identity', 'Identità & Fiscale'],
            'HCM.TAB.CONTRACT' => ['Contratto & Retribuzione', 'Vertrag & Vergütung', 'Contrat & Rémunération', 'Contract & Compensation', 'Contratto & Retribuzione'],
            'HCM.TAB.PERMITS' => ['Permessi CH & Frontalieri', 'CH-Bewilligungen & Grenzgänger', 'Permis CH & Frontaliers', 'CH Permits & Cross-Border', 'Permessi CH & Frontalieri'],
            'HCM.TAB.VAULT' => ['Cassaforte Documenti', 'Dokumententresor', 'Coffre-fort Documents', 'Digital Document Vault', 'Cassaforte Documenti'],

            'HCM.FIELD.EMPLOYEE_CODE' => ['Matricola', 'Personalnummer', 'Matricule', 'Employee Code', 'Matricola'],
            'HCM.FIELD.AHV' => ['Numero AVS (756)', 'AHV-Nummer (756)', 'Numéro AVS (756)', 'Swiss AHV/AVS Number', 'Numero AVS (756)'],
            'HCM.FIELD.CODICE_FISCALE' => ['Codice Fiscale', 'Steuernummer (IT)', 'Code Fiscal (IT)', 'Italian Codice Fiscale', 'Codice Fiscale'],
            'HCM.FIELD.IBAN' => ['IBAN', 'IBAN', 'IBAN', 'IBAN', 'IBAN'],
            'HCM.FIELD.BORDER_ZONE' => ['Fascia di Frontiera 20 km', '20-km-Grenzzone', 'Zone Frontalière 20 km', 'Within 20 km Border Zone', 'Fascia di Frontiera 20 km'],
            'HCM.FIELD.REGIME' => ['Regime Frontalieri', 'Grenzgänger-Regime', 'Régime Frontalier', 'Cross-Border Regime', 'Regime Frontalieri'],
            'HCM.FIELD.TELEWORK_YTD' => ['Telelavoro YTD', 'Telearbeit YTD', 'Télétravail YTD', 'Telework YTD', 'Telelavoro YTD'],
            'HCM.FIELD.MASKED' => ['Dato Riservato', 'Vertraulich', 'Donnée Masquée', 'Masked', 'Dato Riservato'],

            'HCM.PERMIT.CITIZEN_CH' => ['Cittadino CH', 'CH-Bürger', 'Citoyen CH', 'Swiss Citizen', 'Cittadino CH'],
            'HCM.PERMIT.PERMIT_C' => ['Permesso C (Domicilio)', 'Ausweis C (Niederlassung)', 'Permis C (Établissement)', 'Permit C (Settlement)', 'Permesso C (Domicilio)'],
            'HCM.PERMIT.PERMIT_B' => ['Permesso B (Dimora)', 'Ausweis B (Aufenthalt)', 'Permis B (Séjour)', 'Permit B (Residence)', 'Permesso B (Dimora)'],
            'HCM.PERMIT.PERMIT_G' => ['Permesso G (Frontaliere)', 'Ausweis G (Grenzgänger)', 'Permis G (Frontalier)', 'Permit G (Cross-Border)', 'Permesso G (Frontaliere)'],
            'HCM.PERMIT.PERMIT_L' => ['Permesso L (Breve)', 'Ausweis L (Kurzaufenthalt)', 'Permis L (Courte durée)', 'Permit L (Short-Term)', 'Permesso L (Breve)'],
            'HCM.PERMIT.MELDEVERFAHREN' => ['Notifica 90 Giorni', 'Meldeverfahren 90 Tage', 'Procédure d\'annonce 90j', '90-Day Meldeverfahren', 'Notifica 90 Giorni'],

            'HCM.REGIME.OLD' => ['Vecchio Frontaliere (ante 17.07.2023)', 'Alter Grenzgänger (vor 17.07.2023)', 'Ancien Frontalier (avant 17.07.2023)', 'Old Frontaliere (Pre-17 July 2023)', 'Vecchio Frontaliere (ante 17.07.2023)'],
            'HCM.REGIME.NEW' => ['Nuovo Frontaliere (post 17.07.2023)', 'Neuer Grenzgänger (nach 17.07.2023)', 'Nouveau Frontalier (après 17.07.2023)', 'New Frontaliere (Post-17 July 2023)', 'Nuovo Frontaliere (post 17.07.2023)'],
            'HCM.REGIME.NA' => ['Non Applicabile', 'Nicht anwendbar', 'Non Applicable', 'Not Applicable', 'Non Applicabile'],

            'HCM.DOC.PAYSLIP' => ['Cedolino Paga', 'Lohnabrechnung', 'Fiche de Paie', 'Payslip', 'Cedolino Paga'],
            'HCM.DOC.CU' => ['Certificazione Unica (CU)', 'Certificazione Unica (IT)', 'Certificazione Unica (IT)', 'Italian CU Certificate', 'Certificazione Unica (CU)'],
            'HCM.DOC.LOHNAUSWEIS' => ['Certificato di Salario (Lohnausweis)', 'Lohnausweis', 'Certificat de Salaire', 'Swiss Lohnausweis', 'Certificato di Salario'],

            'HCM.ALERT.TELEWORK_WARNING' => ['Telelavoro >= 20%: vicino alla soglia del 25%', 'Telearbeit >= 20%: nahe 25%-Grenze', 'Télétravail >= 20%: proche du seuil 25%', 'Telework >= 20%: approaching 25% cap', 'Telelavoro >= 20%: vicino alla soglia del 25%'],
            'HCM.ALERT.TELEWORK_CRITICAL' => ['Soglia telelavoro >= 25% superata!', 'Telearbeit-Grenze >= 25% überschritten!', 'Seuil télétravail >= 25% dépassé!', 'Telework >= 25% cap breached!', 'Soglia telelavoro >= 25% superata!'],
            'HCM.VALIDATION.INVALID_AHV' => ['Numero AVS non valido (EAN-13)', 'Ungültige AHV-Nummer (EAN-13)', 'Numéro AVS invalide (EAN-13)', 'Invalid Swiss AHV number (EAN-13)', 'Numero AVS non valido (EAN-13)'],
            'HCM.VALIDATION.INVALID_CF' => ['Codice Fiscale italiano non valido', 'Ungültige italienische Steuernummer', 'Code fiscal italien invalide', 'Invalid Italian Codice Fiscale', 'Codice Fiscale italiano non valido'],
            'HCM.VALIDATION.INVALID_IBAN' => ['IBAN non valido (Mod-97)', 'Ungültige IBAN (Mod-97)', 'IBAN invalide (Mod-97)', 'Invalid IBAN (Mod-97)', 'IBAN non valido (Mod-97)'],
        ];
    }
}

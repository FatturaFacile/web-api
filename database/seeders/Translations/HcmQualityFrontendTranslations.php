<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the HCM hub (features/hr) that were hardcoded in the template, across it, en, de, fr.
 */
final class HcmQualityFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return [
            'hcmQuality.hr.title' => ['Risorse Umane & Payroll', 'Human Resources & Payroll', 'Personal & Lohnbuchhaltung', 'Ressources humaines & Paie'],
            'hcmQuality.hr.subtitle' => [
                'Gestione anagrafiche dipendenti, contratti, ferie e permessi, presenze e retribuzioni (IT/CH)',
                'Employee records, contracts, leave and permits, attendance and payroll management (IT/CH)',
                'Verwaltung von Mitarbeiterstammdaten, Verträgen, Ferien und Bewilligungen, Anwesenheiten und Löhnen (IT/CH)',
                'Gestion des dossiers employés, contrats, congés et permis, présences et salaires (IT/CH)',
            ],
            'hcmQuality.hr.kpiTotalEmployees' => ['Totale Dipendenti', 'Total Employees', 'Mitarbeitende gesamt', 'Total des employés'],
            'hcmQuality.hr.kpiActiveEmployees' => ['Dipendenti Attivi', 'Active Employees', 'Aktive Mitarbeitende', 'Employés actifs'],
            'hcmQuality.hr.kpiProbationEmployees' => ['In Prova', 'On Probation', 'In Probezeit', 'En période d\'essai'],
            'hcmQuality.hr.kpiPendingLeaves' => ['Ferie da Approvare', 'Leave Pending Approval', 'Ferien zur Genehmigung', 'Congés à approuver'],
            'hcmQuality.hr.daysShort' => ['gg', 'd', 'T', 'j'],
            'hcmQuality.hr.positionFallback' => ['Generale', 'General', 'Allgemein', 'Général'],
            'hcmQuality.hr.frontierWorkers' => [
                'Lavoratori Frontalieri (Accordo Fiscale IT/CH)',
                'Cross-border Workers (IT/CH Tax Agreement)',
                'Grenzgänger (Steuerabkommen IT/CH)',
                'Travailleurs frontaliers (Accord fiscal IT/CH)',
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

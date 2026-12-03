<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * Texts of the Area 10 (quality and maintenance) dashboard of the Angular app: navigation, page title, indicators, alert lists
 * and quick actions. Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the
 * French text fr-CH. Acronyms (FPY, COPQ, MTTR, MTBF, NCR, 8D, CAPA) stay untranslated.
 */
final class Area10DashboardFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return [
            'NAV.QUALITY_AREA10' => ['Qualità e manutenzioni', 'Quality and maintenance', 'Qualität und Instandhaltung', 'Qualité et maintenance'],
            'PAGE_TITLE.QUALITY_AREA10' => ['Qualità e manutenzioni', 'Quality and maintenance', 'Qualität und Instandhaltung', 'Qualité et maintenance'],
            'AREA10.DASHBOARD_TITLE' => ['Qualità e manutenzioni', 'Quality and maintenance', 'Qualität und Instandhaltung', 'Qualité et maintenance'],
            'AREA10.DASHBOARD_SUBTITLE' => ['Indicatori di qualità, taratura e manutenzione degli impianti', 'Quality, calibration and plant maintenance indicators', 'Kennzahlen zu Qualität, Kalibrierung und Anlageninstandhaltung', 'Indicateurs de qualité, d’étalonnage et de maintenance des installations'],
            'AREA10.LOAD_ERROR' => ['Impossibile caricare gli indicatori', 'The indicators could not be loaded', 'Die Kennzahlen konnten nicht geladen werden', 'Impossible de charger les indicateurs'],
            'AREA10.SECTION_QMS' => ['Qualità', 'Quality', 'Qualität', 'Qualité'],
            'AREA10.SECTION_EAM' => ['Manutenzione', 'Maintenance', 'Instandhaltung', 'Maintenance'],
            'AREA10.KPI_FPY' => ['FPY (resa al primo passaggio)', 'FPY (first pass yield)', 'FPY (Erstausbeute)', 'FPY (rendement au premier passage)'],
            'AREA10.KPI_NCR_MINOR' => ['NCR aperte minori', 'Open minor NCRs', 'Offene geringfügige NCR', 'NCR mineures ouvertes'],
            'AREA10.KPI_NCR_MAJOR' => ['NCR aperte maggiori', 'Open major NCRs', 'Offene wesentliche NCR', 'NCR majeures ouvertes'],
            'AREA10.KPI_NCR_CRITICAL' => ['NCR aperte critiche', 'Open critical NCRs', 'Offene kritische NCR', 'NCR critiques ouvertes'],
            'AREA10.KPI_COPQ_CHF' => ['COPQ in CHF', 'COPQ in CHF', 'COPQ in CHF', 'COPQ en CHF'],
            'AREA10.KPI_COPQ_EUR' => ['COPQ in EUR', 'COPQ in EUR', 'COPQ in EUR', 'COPQ en EUR'],
            'AREA10.KPI_ON_TIME_CLOSURE' => ['Azioni CAPA chiuse nei termini', 'CAPA actions closed on time', 'CAPA-Massnahmen termingerecht abgeschlossen', 'Actions CAPA clôturées dans les délais'],
            'AREA10.KPI_OVERDUE_CALIBRATIONS' => ['Tarature scadute', 'Overdue calibrations', 'Überfällige Kalibrierungen', 'Étalonnages échus'],
            'AREA10.KPI_PM_COMPLIANCE' => ['Conformità manutenzione preventiva', 'Preventive maintenance compliance', 'Einhaltung der vorbeugenden Instandhaltung', 'Conformité de la maintenance préventive'],
            'AREA10.KPI_MTTR' => ['MTTR (tempo medio di riparazione)', 'MTTR (mean time to repair)', 'MTTR (mittlere Reparaturdauer)', 'MTTR (temps moyen de réparation)'],
            'AREA10.KPI_MTBF' => ['MTBF (tempo medio tra i guasti)', 'MTBF (mean time between failures)', 'MTBF (mittlere Zeit zwischen Ausfällen)', 'MTBF (temps moyen entre pannes)'],
            'AREA10.KPI_OPEN_BREAKDOWNS' => ['Ordini di guasto aperti', 'Open breakdown work orders', 'Offene Störungsaufträge', 'Ordres de panne ouverts'],
            'AREA10.KPI_MAINTENANCE_COST' => ['Costo totale manutenzioni', 'Total maintenance cost', 'Gesamte Instandhaltungskosten', 'Coût total de maintenance'],
            'AREA10.ALERT_OVERDUE_CAPA' => ['Azioni CAPA in ritardo', 'Overdue CAPA actions', 'Überfällige CAPA-Massnahmen', 'Actions CAPA en retard'],
            'AREA10.ALERT_OVERDUE_CALIBRATIONS' => ['Strumenti da tarare', 'Instruments to calibrate', 'Zu kalibrierende Messmittel', 'Instruments à étalonner'],
            'AREA10.ALERT_UPCOMING_PM' => ['Manutenzioni preventive in arrivo', 'Upcoming preventive maintenance', 'Anstehende vorbeugende Instandhaltung', 'Maintenance préventive à venir'],
            'AREA10.ACTION_INSPECTIONS' => ['Controlli qualità', 'Quality inspections', 'Qualitätsprüfungen', 'Contrôles qualité'],
            'AREA10.ACTION_EIGHT_D' => ['Rapporti 8D', '8D reports', '8D-Berichte', 'Rapports 8D'],
            'AREA10.ACTION_NONCONFORMITIES' => ['Non conformità', 'Non-conformities', 'Abweichungen', 'Non-conformités'],
            'AREA10.ACTION_INSTRUMENTS' => ['Strumenti di misura', 'Measuring instruments', 'Messmittel', 'Instruments de mesure'],
            'AREA10.ACTION_MAINTENANCE' => ['Ordini di manutenzione', 'Maintenance work orders', 'Instandhaltungsaufträge', 'Ordres de maintenance'],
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

        return array_map(static fn (array $tuple): string => $tuple[$index], self::definitions());
    }
}

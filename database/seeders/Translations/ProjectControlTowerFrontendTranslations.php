<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

final class ProjectControlTowerFrontendTranslations
{
    /**
     * @return array<string, string>
     */
    public static function all(string $locale): array
    {
        return self::getTranslations()[$locale] ?? self::getTranslations()['en'];
    }

    /**
     * @return array<string, array<string, string>>
     */
    public static function getTranslations(): array
    {
        return [
            'it' => [
                'PROJECTS.MOD187.CONTROL_TOWER_TITLE' => 'Control Tower Commessa',
                'PROJECTS.MOD187.CFO_RED_ALERT' => 'Allerta Rossa CFO: Commessa in perdita prevista (EAC > Ricavi Contrattuali). Accantonamento fondo rischi obbligatorio.',
                'PROJECTS.MOD187.KPI_CONTRACTED_REVENUE' => 'Ricavi Contrattuali',
                'PROJECTS.MOD187.KPI_REVISED_BUDGET' => 'Budget Rivisto',
                'PROJECTS.MOD187.KPI_COMMITTED' => 'Impegnato (OdA Aperti)',
                'PROJECTS.MOD187.KPI_ACCRUED' => 'Ricevuto / Ratei (DDT)',
                'PROJECTS.MOD187.KPI_ACTUAL' => 'Consuntivo (Fatture + Ore)',
                'PROJECTS.MOD187.KPI_EAC' => 'Stima a Finire (EAC)',
                'PROJECTS.MOD187.KPI_EXPECTED_MARGIN' => 'Margine Atteso',
                'PROJECTS.MOD187.WBS_BASELINE' => 'Baseline',
                'PROJECTS.MOD187.WBS_VARIATIONS' => 'Varianti Approvate',
                'PROJECTS.MOD187.WBS_REVISED' => 'Budget Rivisto',
                'PROJECTS.MOD187.WBS_EXPOSURE' => 'Esposizione Totale',
                'PROJECTS.MOD187.WBS_ETC' => 'ETC (Da Sostenere)',
                'PROJECTS.MOD187.WBS_EAC' => 'EAC',
                'PROJECTS.MOD187.PO_BLOCKED_OVERRUN' => 'Ordine Bloccato per Sforamento Budget',
                'PROJECTS.MOD187.APPROVE_DEROGATION' => 'Approva Deroga Extra-Budget',
                'PROJECTS.MOD187.CONVERT_CHANGE_ORDER' => 'Converti in Variante (Change Order)',
                'PROJECTS.MOD187.EVM_SCURVE_TITLE' => 'Curva a S Earned Value (PV / EV / AC / EAC)',
                'PROJECTS.MOD187.WIP_WIZARD_TITLE' => 'Valutazione Lavori in Corso (WIP) & Chiusura Periodo',
                'PROJECTS.MOD187.RUN_WIP_VALUATION' => 'Esegui Valutazione WIP',
            ],
            'en' => [
                'PROJECTS.MOD187.CONTROL_TOWER_TITLE' => 'Project Control Tower',
                'PROJECTS.MOD187.CFO_RED_ALERT' => 'CFO Red Alert: Onerous Contract Detected (EAC > Contracted Revenue). Loss provision required.',
                'PROJECTS.MOD187.KPI_CONTRACTED_REVENUE' => 'Contracted Revenue',
                'PROJECTS.MOD187.KPI_REVISED_BUDGET' => 'Revised Budget',
                'PROJECTS.MOD187.KPI_COMMITTED' => 'Committed (Open POs)',
                'PROJECTS.MOD187.KPI_ACCRUED' => 'Received / Accrued (DDT)',
                'PROJECTS.MOD187.KPI_ACTUAL' => 'Actual (Invoiced + Labor)',
                'PROJECTS.MOD187.KPI_EAC' => 'Estimate at Completion (EAC)',
                'PROJECTS.MOD187.KPI_EXPECTED_MARGIN' => 'Expected Margin',
                'PROJECTS.MOD187.WBS_BASELINE' => 'Baseline',
                'PROJECTS.MOD187.WBS_VARIATIONS' => 'Approved Variations',
                'PROJECTS.MOD187.WBS_REVISED' => 'Revised Budget',
                'PROJECTS.MOD187.WBS_EXPOSURE' => 'Total Exposure',
                'PROJECTS.MOD187.WBS_ETC' => 'ETC (Estimate to Complete)',
                'PROJECTS.MOD187.WBS_EAC' => 'EAC',
                'PROJECTS.MOD187.PO_BLOCKED_OVERRUN' => 'PO Blocked: Budget Overrun',
                'PROJECTS.MOD187.APPROVE_DEROGATION' => 'Approve Extra-Budget Derogation',
                'PROJECTS.MOD187.CONVERT_CHANGE_ORDER' => 'Convert to Change Order',
                'PROJECTS.MOD187.EVM_SCURVE_TITLE' => 'Earned Value S-Curve (PV / EV / AC / EAC)',
                'PROJECTS.MOD187.WIP_WIZARD_TITLE' => 'Period-End WIP Valuation Wizard',
                'PROJECTS.MOD187.RUN_WIP_VALUATION' => 'Run WIP Valuation',
            ],
            'de' => [
                'PROJECTS.MOD187.CONTROL_TOWER_TITLE' => 'Projekt-Control-Tower',
                'PROJECTS.MOD187.CFO_RED_ALERT' => 'CFO-Rot-Alarm: Drohender Verlust aus Auftrag (EAC > Vertragserlös). Rückstellung erforderlich.',
                'PROJECTS.MOD187.KPI_CONTRACTED_REVENUE' => 'Vertragserlös',
                'PROJECTS.MOD187.KPI_REVISED_BUDGET' => 'Revidiertes Budget',
                'PROJECTS.MOD187.KPI_COMMITTED' => 'Obligo (Offene Bestellungen)',
                'PROJECTS.MOD187.KPI_ACCRUED' => 'Wareneingang / Abgrenzung',
                'PROJECTS.MOD187.KPI_ACTUAL' => 'Ist-Kosten (Rechnungen + Arbeit)',
                'PROJECTS.MOD187.KPI_EAC' => 'Schätzung bei Fertigstellung (EAC)',
                'PROJECTS.MOD187.KPI_EXPECTED_MARGIN' => 'Erwartete Marge',
                'PROJECTS.MOD187.WBS_BASELINE' => 'Baseline',
                'PROJECTS.MOD187.WBS_VARIATIONS' => 'Genehmigte Nachträge',
                'PROJECTS.MOD187.WBS_REVISED' => 'Revidiertes Budget',
                'PROJECTS.MOD187.WBS_EXPOSURE' => 'Gesamtexponierung',
                'PROJECTS.MOD187.WBS_ETC' => 'ETC (Restkosten)',
                'PROJECTS.MOD187.WBS_EAC' => 'EAC',
                'PROJECTS.MOD187.PO_BLOCKED_OVERRUN' => 'Bestellung wegen Budgetüberschreitung gesperrt',
                'PROJECTS.MOD187.APPROVE_DEROGATION' => 'Ausnahmegenehmigung erteilen',
                'PROJECTS.MOD187.CONVERT_CHANGE_ORDER' => 'In Nachtrag (Change Order) umwandeln',
                'PROJECTS.MOD187.EVM_SCURVE_TITLE' => 'Earned-Value S-Kurve (PV / EV / AC / EAC)',
                'PROJECTS.MOD187.WIP_WIZARD_TITLE' => 'WIP-Bewertung & Periodenabschluss',
                'PROJECTS.MOD187.RUN_WIP_VALUATION' => 'WIP-Bewertung ausführen',
            ],
            'fr' => [
                'PROJECTS.MOD187.CONTROL_TOWER_TITLE' => 'Tour de Contrôle Projet',
                'PROJECTS.MOD187.CFO_RED_ALERT' => 'Alerte Rouge CFO : Contrat déficitaire détecté (EAC > Revenu Contractuel). Provision requise.',
                'PROJECTS.MOD187.KPI_CONTRACTED_REVENUE' => 'Revenu Contractuel',
                'PROJECTS.MOD187.KPI_REVISED_BUDGET' => 'Budget Révisé',
                'PROJECTS.MOD187.KPI_COMMITTED' => 'Engagé (Commandes Ouvertes)',
                'PROJECTS.MOD187.KPI_ACCRUED' => 'Reçu / À Recevoir (BL)',
                'PROJECTS.MOD187.KPI_ACTUAL' => 'Réel (Factures + Main-d\'œuvre)',
                'PROJECTS.MOD187.KPI_EAC' => 'Estimation à Achèvement (EAC)',
                'PROJECTS.MOD187.KPI_EXPECTED_MARGIN' => 'Marge Attendue',
                'PROJECTS.MOD187.WBS_BASELINE' => 'Baseline',
                'PROJECTS.MOD187.WBS_VARIATIONS' => 'Avenants Approuvés',
                'PROJECTS.MOD187.WBS_REVISED' => 'Budget Révisé',
                'PROJECTS.MOD187.WBS_EXPOSURE' => 'Exposition Totale',
                'PROJECTS.MOD187.WBS_ETC' => 'ETC (Reste à Faire)',
                'PROJECTS.MOD187.WBS_EAC' => 'EAC',
                'PROJECTS.MOD187.PO_BLOCKED_OVERRUN' => 'Commande bloquée : dépassement de budget',
                'PROJECTS.MOD187.APPROVE_DEROGATION' => 'Approuver la dérogation hors budget',
                'PROJECTS.MOD187.CONVERT_CHANGE_ORDER' => 'Convertir en avenant (Change Order)',
                'PROJECTS.MOD187.EVM_SCURVE_TITLE' => 'Courbe en S Earned Value (PV / EV / AC / EAC)',
                'PROJECTS.MOD187.WIP_WIZARD_TITLE' => 'Évaluation des En-cours (WIP) & Clôture',
                'PROJECTS.MOD187.RUN_WIP_VALUATION' => 'Lancer l\'évaluation WIP',
            ],
        ];
    }
}

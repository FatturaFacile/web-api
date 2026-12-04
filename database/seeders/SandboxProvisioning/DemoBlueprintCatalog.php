<?php

declare(strict_types=1);

namespace Database\Seeders\SandboxProvisioning;

use Modules\GeneralLedger\Services\ChartTemplates\ChartTemplateCatalog;
use Modules\SandboxProvisioning\Domain\Enums\DemoPersona;
use Modules\SandboxProvisioning\Domain\Enums\EnvironmentType;

/**
 * The deterministic demo blueprints (Mod 105 / Issue #351): Ticino Precision SA (CH), Meccanica Lombarda S.r.l. (IT) and the two-country holding made of both.
 * Titles, descriptions and persona labels are stored in four languages [it, en, de, fr]; the launcher and the persona switcher show them as the API serves them.
 */
final class DemoBlueprintCatalog
{
    public const string CODE_CH = 'ch-ticino-precision';

    public const string CODE_IT = 'it-meccanica-lombarda';

    public const string CODE_HOLDING = 'holding-ch-it';

    /**
     * @return list<array<string, mixed>>
     */
    public static function definitions(): array
    {
        return [
            [
                'code' => self::CODE_CH,
                'environment_type' => EnvironmentType::PublicEvaluatorDemoCh->value,
                'country_code' => 'CH',
                'default_locale' => 'it-CH',
                'chart_of_accounts_template' => ChartTemplateCatalog::SWISS_SME,
                'sample_catalog_count' => 40,
                'historical_months_to_generate' => 12,
                'sort_order' => 10,
                'localized_titles' => self::texts('Svizzera — Ticino Precision SA (CH)', 'Switzerland — Ticino Precision SA (CH)', 'Schweiz — Ticino Precision SA (CH)', 'Suisse — Ticino Precision SA (CH)'),
                'localized_descriptions' => self::texts(
                    'Meccanica di precisione a Lugano con filiale a Zurigo: piano dei conti KMU, MWST 8,1 %, QR-fatture, camt.053, 15 collaboratori con permessi B, C e G (frontalieri), buste paga Swissdec, produzione con MRP e progetti con ore.',
                    'Precision engineering in Lugano with a Zurich branch: KMU chart of accounts, 8.1 % MWST, QR-bills, camt.053, 15 employees with B, C and G (cross-border) permits, Swissdec payroll, manufacturing with MRP and timesheet projects.',
                    'Präzisionsmechanik in Lugano mit Filiale in Zürich: KMU-Kontenrahmen, MWST 8,1 %, QR-Rechnungen, camt.053, 15 Mitarbeitende mit Bewilligungen B, C und G (Grenzgänger), Swissdec-Lohn, Produktion mit MRP und Projekte mit Zeiterfassung.',
                    'Mécanique de précision à Lugano avec une succursale à Zurich : plan comptable PME, TVA 8,1 %, QR-factures, camt.053, 15 collaborateurs avec permis B, C et G (frontaliers), paie Swissdec, production avec MRP et projets avec feuilles de temps.',
                ),
                'persona_definitions' => self::personas(),
                'company_profile' => [
                    'name' => 'Ticino Precision SA',
                    'legal_name' => 'Ticino Precision SA',
                    'city' => 'Lugano',
                    'canton' => 'TI',
                    'branch' => ['name' => 'Ticino Precision SA — Filiale di Zurigo', 'city' => 'Zürich', 'canton' => 'ZH'],
                    'uid_number' => 'CHE-109.322.551',
                    'country' => 'CH',
                    'default_currency' => 'CHF',
                    'foreign_currency' => 'EUR',
                    'iban' => 'CH9300762011623852957',
                    'qr_iban' => 'CH4431999123000889012',
                    'vat_rates' => ['standard' => 8.1, 'reduced' => 2.6, 'accommodation' => 3.8],
                    'employee_count' => 15,
                    'work_permits' => ['B', 'C', 'G'],
                ],
                'holding_members' => null,
            ],
            [
                'code' => self::CODE_IT,
                'environment_type' => EnvironmentType::PublicEvaluatorDemoIt->value,
                'country_code' => 'IT',
                'default_locale' => 'it-IT',
                'chart_of_accounts_template' => ChartTemplateCatalog::ITALIAN_GENERAL,
                'sample_catalog_count' => 40,
                'historical_months_to_generate' => 12,
                'sort_order' => 20,
                'localized_titles' => self::texts('Italia — Meccanica Lombarda S.r.l. (IT)', 'Italy — Meccanica Lombarda S.r.l. (IT)', 'Italien — Meccanica Lombarda S.r.l. (IT)', 'Italie — Meccanica Lombarda S.r.l. (IT)'),
                'localized_descriptions' => self::texts(
                    'Officina meccanica a Milano: piano dei conti OIC, fatture e note di credito FatturaPA con stati SDI simulati, split payment e ritenuta d\'acconto, registri IVA e LIPE, commesse con CIG/CUP e SAL, buste paga e LUL.',
                    'Machine shop in Milan: OIC chart of accounts, FatturaPA invoices and credit notes with simulated SDI statuses, split payment and withholding tax, VAT registers and LIPE, contracts with CIG/CUP and SAL milestones, payroll and LUL.',
                    'Mechanische Werkstatt in Mailand: OIC-Kontenplan, FatturaPA-Rechnungen und Gutschriften mit simulierten SDI-Status, Split Payment und Quellensteuer, MwSt-Register und LIPE, Aufträge mit CIG/CUP und SAL, Lohnabrechnung und LUL.',
                    'Atelier mécanique à Milan : plan comptable OIC, factures et notes de crédit FatturaPA avec statuts SDI simulés, split payment et retenue à la source, registres TVA et LIPE, marchés avec CIG/CUP et SAL, paie et LUL.',
                ),
                'persona_definitions' => self::personas(),
                'company_profile' => [
                    'name' => 'Meccanica Lombarda S.r.l.',
                    'legal_name' => 'Meccanica Lombarda S.r.l.',
                    'city' => 'Milano',
                    'province' => 'MI',
                    'vat_number' => 'IT01234567897',
                    'fiscal_code' => '01234567897',
                    'sdi_code' => 'M5UXCR1',
                    'pec_email' => 'meccanica.lombarda@pec.sandbox.invalid',
                    'country' => 'IT',
                    'default_currency' => 'EUR',
                    'iban' => 'IT60X0542811101000000123456',
                    'vat_rates' => ['standard' => 22.0, 'reduced' => 10.0, 'super_reduced' => 4.0],
                ],
                'holding_members' => null,
            ],
            [
                'code' => self::CODE_HOLDING,
                'environment_type' => EnvironmentType::DualHoldingDemoChIt->value,
                'country_code' => 'CH_IT',
                'default_locale' => 'it-CH',
                'chart_of_accounts_template' => ChartTemplateCatalog::SWISS_SME,
                'sample_catalog_count' => 40,
                'historical_months_to_generate' => 12,
                'sort_order' => 30,
                'localized_titles' => self::texts('Gruppo Holding Bipaesano (CH + IT)', 'Two-Country Holding Group (CH + IT)', 'Zwei-Länder-Holding (CH + IT)', 'Groupe holding bipays (CH + IT)'),
                'localized_descriptions' => self::texts(
                    'Ticino Precision SA (Lugano) controlla Meccanica Lombarda S.r.l. (Milano): fatture intercompany, partecipazione, riconciliazione reciproca e dati di consolidamento CHF/EUR.',
                    'Ticino Precision SA (Lugano) controls Meccanica Lombarda S.r.l. (Milan): intercompany invoices, participation, reciprocal reconciliation and CHF/EUR consolidation data.',
                    'Ticino Precision SA (Lugano) kontrolliert Meccanica Lombarda S.r.l. (Mailand): Konzernrechnungen, Beteiligung, gegenseitige Abstimmung und CHF/EUR-Konsolidierungsdaten.',
                    'Ticino Precision SA (Lugano) contrôle Meccanica Lombarda S.r.l. (Milan) : factures intragroupe, participation, rapprochement réciproque et données de consolidation CHF/EUR.',
                ),
                'persona_definitions' => self::personas(),
                'company_profile' => [
                    'name' => 'Ticino Precision SA + Meccanica Lombarda S.r.l.',
                    'legal_name' => 'Ticino Precision SA',
                    'city' => 'Lugano',
                    'country' => 'CH',
                    'default_currency' => 'CHF',
                    'ownership_percent' => 100,
                    'consolidation_currency' => 'CHF',
                ],
                'holding_members' => ['parent' => self::CODE_CH, 'subsidiary' => self::CODE_IT],
            ],
        ];
    }

    /**
     * @return array<string, string>
     */
    private static function texts(string $it, string $en, string $de, string $fr): array
    {
        return ['it' => $it, 'en' => $en, 'de' => $de, 'fr' => $fr];
    }

    /**
     * @return list<array<string, mixed>>
     */
    private static function personas(): array
    {
        $labels = [
            DemoPersona::Ceo->value => [['CEO', 'CEO', 'CEO', 'CEO'], ['Direzione generale: vede tutto e decide su budget, approvazioni e impostazioni.', 'General management: sees everything and decides on budgets, approvals and settings.', 'Geschäftsleitung: sieht alles und entscheidet über Budgets, Freigaben und Einstellungen.', 'Direction générale : voit tout et décide des budgets, des validations et des paramètres.']],
            DemoPersona::Cfo->value => [['CFO', 'CFO', 'CFO', 'CFO'], ['Finanza e contabilità: bilancio, IVA/MWST, tesoreria, pagamenti e chiusure.', 'Finance and accounting: ledger, VAT, treasury, payments and closings.', 'Finanzen und Buchhaltung: Hauptbuch, MWST, Treasury, Zahlungen und Abschlüsse.', 'Finance et comptabilité : grand livre, TVA, trésorerie, paiements et clôtures.']],
            DemoPersona::SalesAgent->value => [['Agente Commerciale', 'Sales Agent', 'Vertriebsmitarbeiter', 'Agent commercial'], ['Vendite: clienti, offerte, ordini, fatture attive e provvigioni.', 'Sales: customers, quotes, orders, sales invoices and commissions.', 'Verkauf: Kunden, Offerten, Aufträge, Ausgangsrechnungen und Provisionen.', 'Ventes : clients, offres, commandes, factures de vente et commissions.']],
            DemoPersona::WarehouseManager->value => [['Magazziniere', 'Warehouse Manager', 'Lagerverantwortlicher', 'Responsable d\'entrepôt'], ['Magazzino: giacenze, movimenti, picking, spedizioni e inventari.', 'Warehouse: stock, movements, picking, shipments and stocktakes.', 'Lager: Bestände, Bewegungen, Kommissionierung, Versand und Inventuren.', 'Entrepôt : stocks, mouvements, picking, expéditions et inventaires.']],
            DemoPersona::HrManager->value => [['Responsabile HR', 'HR Manager', 'HR-Verantwortliche/r', 'Responsable RH'], ['Risorse umane: anagrafiche, permessi di lavoro, presenze, ferie e buste paga.', 'Human resources: employee records, work permits, attendance, leave and payroll.', 'Personal: Stammdaten, Arbeitsbewilligungen, Zeiterfassung, Ferien und Lohn.', 'Ressources humaines : dossiers, permis de travail, présences, congés et paie.']],
            DemoPersona::ExternalAccountant->value => [['Commercialista Esterno', 'External Accountant', 'Externe Treuhänder/in', 'Comptable externe'], ['Studio esterno: accesso in sola lettura a contabilità, IVA e documenti per le dichiarazioni.', 'External firm: read-only access to accounting, VAT and documents for the tax returns.', 'Externe Kanzlei: Lesezugriff auf Buchhaltung, MWST und Belege für die Steuererklärungen.', 'Cabinet externe : accès en lecture seule à la comptabilité, à la TVA et aux documents pour les déclarations.']],
            DemoPersona::Employee->value => [['Dipendente', 'Employee', 'Mitarbeiter/in', 'Employé(e)'], ['Self-service: le tue presenze, ferie, note spese e cedolini.', 'Self-service: your attendance, leave, expenses and payslips.', 'Self-Service: Ihre Zeiten, Ferien, Spesen und Lohnabrechnungen.', 'Libre-service : vos présences, congés, notes de frais et fiches de paie.']],
        ];

        $definitions = [];

        foreach (DemoPersona::cases() as $persona) {
            [$names, $descriptions] = $labels[$persona->value];
            $definitions[] = [
                'code' => $persona->value,
                'role' => $persona->role(),
                'icon' => $persona->icon(),
                'labels' => self::texts(...$names),
                'descriptions' => self::texts(...$descriptions),
            ];
        }

        return $definitions;
    }
}

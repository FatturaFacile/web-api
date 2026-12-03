<?php

declare(strict_types=1);

namespace Modules\Projects\Services\Wip;

use Modules\Projects\Contracts\IProjectWipAccountingStrategy;
use Modules\Projects\Enums\ProjectWipMethod;
use Modules\Projects\Enums\WipAccountingStandard;

/**
 * Italian OIC 23 & Art. 92 / 93 TUIR Lavori in Corso su Ordinazione strategy.
 * - Infra-annual (< 12 months): Art. 92 TUIR at cost (Rimanenze Lavori in Corso).
 * - Ultra-annual (>= 12 months): Art. 93 TUIR Cost-to-Cost POC (Fatture da emettere / Anticipi).
 * - Onerous contracts: Fondo Oneri per Perdite Prevedibili.
 * - Generates Prospetto Fiscale di Commessa for Modello Redditi.
 */
final class ItOic23LavoriInCorsoSuOrdinazioneArt92_93TuirStrategy implements IProjectWipAccountingStrategy
{
    public function supportsCountry(string $countryCode): bool
    {
        return strtoupper($countryCode) === 'IT';
    }

    public function calculate(array $input): array
    {
        $contractedRevenue = max(0.0, (float) $input['contracted_revenue']);
        $actualCost = max(0.0, (float) $input['actual_cost']);
        $eac = max(0.0, (float) $input['eac']);
        $billedToDate = max(0.0, (float) $input['billed_to_date']);
        $isUltraAnnual = (bool) $input['is_ultra_annual'];
        $method = $input['wip_method'];

        $pocPct = $eac > 0.0 ? min(100.0, round(($actualCost / $eac) * 100.0, 4)) : 0.0;

        $useCostToCost = $isUltraAnnual || $method === ProjectWipMethod::PocCostToCost;
        $standardApplied = $useCostToCost
            ? WipAccountingStandard::ItOic23Art93
            : WipAccountingStandard::ItOic23Art92;

        $recognizedRevenue = $useCostToCost
            ? round($contractedRevenue * ($pocPct / 100.0), 4)
            : $actualCost;

        $wipDelta = round($recognizedRevenue - $billedToDate, 4);
        $accruedWipAsset = $wipDelta > 0.0 ? $wipDelta : 0.0;
        $deferredRevenueLiability = $wipDelta < 0.0 ? abs($wipDelta) : 0.0;

        $onerousLossProvision = $eac > $contractedRevenue
            ? round($eac - $contractedRevenue, 4)
            : 0.0;

        $journalLines = [];
        if ($accruedWipAsset > 0.0) {
            $journalLines[] = [
                'account_code' => $useCostToCost ? '1310' : '1300',
                'account_name' => $useCostToCost
                    ? 'Lavori in corso su ordinazione / Fatture da emettere (OIC 23 Art. 93 TUIR)'
                    : 'Rimanenze Lavori in Corso su Ordinazione (OIC 23 Art. 92 TUIR)',
                'debit' => $accruedWipAsset,
                'credit' => 0.0,
                'description' => 'OIC 23 Rimanenze / WIP Asset',
            ];
            $journalLines[] = [
                'account_code' => '4110',
                'account_name' => 'Variazione lavori in corso su ordinazione (A3 CE)',
                'debit' => 0.0,
                'credit' => $accruedWipAsset,
                'description' => 'OIC 23 WIP Revenue Recognition',
            ];
        }

        if ($deferredRevenueLiability > 0.0) {
            $journalLines[] = [
                'account_code' => '4110',
                'account_name' => 'Rettifica ricavi / Anticipi da clienti',
                'debit' => $deferredRevenueLiability,
                'credit' => 0.0,
                'description' => 'OIC 23 Anticipi / Overbilling',
            ];
            $journalLines[] = [
                'account_code' => '2410',
                'account_name' => 'Acconti da clienti su lavori in corso (D6 SP)',
                'debit' => 0.0,
                'credit' => $deferredRevenueLiability,
                'description' => 'OIC 23 Client Advances Liability',
            ];
        }

        if ($onerousLossProvision > 0.0) {
            $journalLines[] = [
                'account_code' => '5810',
                'account_name' => 'Accantonamento per perdite prevedibili su commesse (B12 CE)',
                'debit' => $onerousLossProvision,
                'credit' => 0.0,
                'description' => 'OIC 23 Fondo Oneri per Perdite Prevedibili',
            ];
            $journalLines[] = [
                'account_code' => '2610',
                'account_name' => 'Fondo oneri per perdite prevedibili su commesse (B4 SP)',
                'debit' => 0.0,
                'credit' => $onerousLossProvision,
                'description' => 'OIC 23 Onerous Contract Loss Provision',
            ];
        }

        return [
            'standard_applied' => $standardApplied,
            'poc_pct' => $pocPct,
            'recognized_revenue' => $recognizedRevenue,
            'accrued_wip_asset_amount' => $accruedWipAsset,
            'deferred_revenue_liability_amount' => $deferredRevenueLiability,
            'onerous_contract_loss_provision_amount' => $onerousLossProvision,
            'journal_lines' => $journalLines,
            'tax_schedule_payload' => [
                'jurisdiction' => 'IT',
                'document_title' => 'Prospetto Fiscale di Commessa (Modello Redditi)',
                'standard' => $standardApplied->value,
                'tuir_article' => $useCostToCost ? 'Art. 93 TUIR (Ultra-annuale Cost-to-Cost)' : 'Art. 92 TUIR (Infra-annuale al costo)',
                'as_of_date' => $input['as_of_date'],
                'corrispettivi_pattuiti' => $contractedRevenue,
                'costi_sostenuti' => $actualCost,
                'costi_totali_stimati_eac' => $eac,
                'percentuale_avanzamento_poc' => $pocPct,
                'valore_rimanenze_oic23' => $accruedWipAsset,
                'anticipi_fatturati' => $deferredRevenueLiability,
                'fondo_perdite_prevedibili' => $onerousLossProvision,
            ],
        ];
    }
}

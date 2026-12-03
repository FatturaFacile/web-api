<?php

declare(strict_types=1);

namespace Modules\Projects\Services\Wip;

use Modules\Projects\Contracts\IProjectWipAccountingStrategy;
use Modules\Projects\Enums\ProjectWipMethod;
use Modules\Projects\Enums\WipAccountingStandard;

/**
 * Swiss GAAP FER 22 & Art. 959c / 960a CO long-term contracts WIP valuation strategy.
 * Supports POC (Percentage of Completion) and Completed Contract methods,
 * generating Nicht fakturierte Dienstleistungen / Angefangene Arbeiten & onerous loss provisions.
 */
final class ChSwissGaapFer22LongTermContractsStrategy implements IProjectWipAccountingStrategy
{
    public function supportsCountry(string $countryCode): bool
    {
        return strtoupper($countryCode) === 'CH';
    }

    public function calculate(array $input): array
    {
        $contractedRevenue = max(0.0, (float) $input['contracted_revenue']);
        $actualCost = max(0.0, (float) $input['actual_cost']);
        $eac = max(0.0, (float) $input['eac']);
        $billedToDate = max(0.0, (float) $input['billed_to_date']);
        $method = $input['wip_method'];

        $pocPct = $eac > 0.0 ? min(100.0, round(($actualCost / $eac) * 100.0, 4)) : 0.0;

        $recognizedRevenue = match ($method) {
            ProjectWipMethod::PocCostToCost => round($contractedRevenue * ($pocPct / 100.0), 4),
            ProjectWipMethod::CompletedContract, ProjectWipMethod::InfraAnnualCost => $pocPct >= 100.0
                ? $contractedRevenue
                : $actualCost,
        };

        $wipDelta = round($recognizedRevenue - $billedToDate, 4);
        $accruedWipAsset = $wipDelta > 0.0 ? $wipDelta : 0.0;
        $deferredRevenueLiability = $wipDelta < 0.0 ? abs($wipDelta) : 0.0;

        $onerousLossProvision = $eac > $contractedRevenue
            ? round($eac - $contractedRevenue, 4)
            : 0.0;

        $journalLines = [];
        if ($accruedWipAsset > 0.0) {
            $journalLines[] = [
                'account_code' => '1280',
                'account_name' => 'Nicht fakturierte Dienstleistungen / Angefangene Arbeiten (Art. 959c CO)',
                'debit' => $accruedWipAsset,
                'credit' => 0.0,
                'description' => 'Swiss GAAP FER 22 Accrued WIP Asset',
            ];
            $journalLines[] = [
                'account_code' => '3400',
                'account_name' => 'Bestandesänderungen angefangene Arbeiten',
                'debit' => 0.0,
                'credit' => $accruedWipAsset,
                'description' => 'Swiss GAAP FER 22 WIP Revenue Recognition',
            ];
        }

        if ($deferredRevenueLiability > 0.0) {
            $journalLines[] = [
                'account_code' => '3400',
                'account_name' => 'Erlösminderung / Abgrenzung Vorauszahlungen',
                'debit' => $deferredRevenueLiability,
                'credit' => 0.0,
                'description' => 'Swiss GAAP FER 22 Deferred Revenue Adjustment',
            ];
            $journalLines[] = [
                'account_code' => '2300',
                'account_name' => 'Passive Rechnungsabgrenzung / Anzahlungen Kunden',
                'debit' => 0.0,
                'credit' => $deferredRevenueLiability,
                'description' => 'Swiss GAAP FER 22 Overbilling Liability',
            ];
        }

        if ($onerousLossProvision > 0.0) {
            $journalLines[] = [
                'account_code' => '4900',
                'account_name' => 'Rückstellungen für drohende Verluste aus Aufträgen',
                'debit' => $onerousLossProvision,
                'credit' => 0.0,
                'description' => 'Swiss GAAP FER 22 / Art. 960a CO Onerous Contract Loss',
            ];
            $journalLines[] = [
                'account_code' => '2330',
                'account_name' => 'Rückstellungen für Verluste aus laufenden Aufträgen',
                'debit' => 0.0,
                'credit' => $onerousLossProvision,
                'description' => 'Onerous Contract Loss Provision',
            ];
        }

        return [
            'standard_applied' => WipAccountingStandard::ChFer22,
            'poc_pct' => $pocPct,
            'recognized_revenue' => $recognizedRevenue,
            'accrued_wip_asset_amount' => $accruedWipAsset,
            'deferred_revenue_liability_amount' => $deferredRevenueLiability,
            'onerous_contract_loss_provision_amount' => $onerousLossProvision,
            'journal_lines' => $journalLines,
            'tax_schedule_payload' => [
                'jurisdiction' => 'CH',
                'standard' => 'Swiss GAAP FER 22 / Art. 959c & 960a CO',
                'method' => $method->value,
                'as_of_date' => $input['as_of_date'],
                'contracted_revenue' => $contractedRevenue,
                'actual_cost' => $actualCost,
                'eac' => $eac,
                'poc_pct' => $pocPct,
                'recognized_revenue' => $recognizedRevenue,
                'billed_to_date' => $billedToDate,
                'accrued_wip_asset' => $accruedWipAsset,
                'deferred_revenue_liability' => $deferredRevenueLiability,
                'onerous_loss_provision' => $onerousLossProvision,
            ],
        ];
    }
}

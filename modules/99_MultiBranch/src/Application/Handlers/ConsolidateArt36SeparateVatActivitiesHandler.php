<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Application\Handlers;

use Carbon\CarbonImmutable;
use Modules\ItalianVat\Models\VatRegisterEntry;
use Modules\MultiBranch\Application\Commands\ConsolidateArt36SeparateVatActivitiesCommand;
use Modules\MultiBranch\Domain\Exceptions\MultiBranchRuleViolation;
use Modules\MultiBranch\Domain\Services\Art36SettlementCalculator;
use Modules\MultiBranch\Models\SeparateVatActivityArt36;

/**
 * Settles every active separate VAT activity on its own registers (VAT on sales due, VAT on purchases deducted at the pro-rata of the activity) and sums the
 * balances into the consolidated LIPE Quadro VP and the F24 payload. The credit of the previous periods and the debit below the minimum are carried at the level
 * of the company, because the payment of the period is one: the periods of the year before the requested one are replayed to know what is carried.
 */
final class ConsolidateArt36SeparateVatActivitiesHandler
{
    /**
     * @return array{year: int, period_type: string, period: int, period_from: string, period_to: string, activities: list<array<string, mixed>>, consolidated: array{vp: array<string, float>, f24: array<string, mixed>}}
     *
     * @throws MultiBranchRuleViolation
     */
    public function handle(ConsolidateArt36SeparateVatActivitiesCommand $command): array
    {
        $this->assertPeriod($command);

        $activities = SeparateVatActivityArt36::query()->where('is_active', true)->orderBy('activity_code')->get();

        if ($activities->isEmpty()) {
            throw MultiBranchRuleViolation::because('no_art36_activities', [], 422);
        }

        $step = $command->periodType === 'monthly' ? 1 : 3;
        [$from, $to] = $this->range($command->year, $command->period, $step);
        $entries = $this->entries($command->year, $to);
        $creditCarry = $command->openingCredit;
        $debitCarry = 0.0;
        $rows = [];
        $result = ['vp' => [], 'f24' => []];

        for ($period = 1; $period <= $command->period; $period++) {
            [$periodFrom, $periodTo] = $this->range($command->year, $period, $step);
            $rows = [];

            foreach ($activities as $activity) {
                $totals = $this->totals($entries, (string) $activity->id, $periodFrom, $periodTo);
                $rows[] = [
                    'activity_id' => (string) $activity->id,
                    'activity_code' => $activity->activity_code,
                    'ateco_code' => $activity->ateco_code,
                    'description' => $activity->description,
                    'regime_type' => $activity->regime_type->value,
                    'is_main_activity' => $activity->is_main_activity,
                    'settlement' => Art36SettlementCalculator::settleActivity($totals['sales_taxable'], $totals['purchases_taxable'], $totals['output_vat'], $totals['input_vat'], $activity->pro_rata_deduction_pct, 0.0, 0.0, $totals['input_vat_already_deducted']),
                ];
            }

            $result = Art36SettlementCalculator::consolidate(array_column($rows, 'settlement'), $command->periodType, $period, $debitCarry, $creditCarry);
            $creditCarry = (float) $result['f24']['amount_credit'];
            $debitCarry = (float) $result['f24']['carried_forward_debit'];
        }

        return [
            'year' => $command->year,
            'period_type' => $command->periodType,
            'period' => $command->period,
            'period_from' => $from->toDateString(),
            'period_to' => $to->toDateString(),
            'activities' => $rows,
            'consolidated' => $result,
        ];
    }

    private function assertPeriod(ConsolidateArt36SeparateVatActivitiesCommand $command): void
    {
        $max = $command->periodType === 'monthly' ? 12 : 4;

        if (! in_array($command->periodType, ['monthly', 'quarterly'], true) || $command->period < 1 || $command->period > $max) {
            throw MultiBranchRuleViolation::because('period_invalid', ['period' => $command->period, 'type' => $command->periodType], 422);
        }
    }

    /**
     * @return array{0: CarbonImmutable, 1: CarbonImmutable}
     */
    private function range(int $year, int $period, int $step): array
    {
        $from = CarbonImmutable::create($year, ($period - 1) * $step + 1, 1)->startOfDay();

        return [$from, $from->addMonths($step)->subDay()];
    }

    /**
     * The register lines of the activities from the start of the year to the end of the requested period.
     *
     * @return list<array{activity: string, type: string, date: string, taxable: float, vat: float, deductible: float, prorated: bool, internal: bool}>
     */
    private function entries(int $year, CarbonImmutable $to): array
    {
        return VatRegisterEntry::query()
            ->whereNotNull('separate_vat_activity_art36_id')
            ->whereIn('register_type', ['sales', 'purchases'])
            ->whereDate('entry_date', '>=', $year.'-01-01')
            ->whereDate('entry_date', '<=', $to->toDateString())
            ->get(['separate_vat_activity_art36_id', 'register_type', 'entry_date', 'taxable_amount', 'vat_amount', 'deductible_vat', 'non_deductible_reason', 'source_type'])
            ->map(static fn (VatRegisterEntry $entry): array => [
                'activity' => (string) $entry->separate_vat_activity_art36_id,
                'type' => (string) $entry->register_type,
                'date' => $entry->entry_date->toDateString(),
                'taxable' => (float) $entry->taxable_amount,
                'vat' => (float) $entry->vat_amount,
                'deductible' => (float) $entry->deductible_vat,
                'prorated' => $entry->non_deductible_reason === 'pro_rata',
                'internal' => $entry->source_type === 'art36_transfer',
            ])
            ->all();
    }

    /**
     * @param  list<array{activity: string, type: string, date: string, taxable: float, vat: float, deductible: float, prorated: bool, internal: bool}>  $entries
     * @return array{sales_taxable: float, purchases_taxable: float, output_vat: float, input_vat: float, input_vat_already_deducted: float}
     */
    private function totals(array $entries, string $activityId, CarbonImmutable $from, CarbonImmutable $to): array
    {
        $totals = ['sales_taxable' => 0.0, 'purchases_taxable' => 0.0, 'output_vat' => 0.0, 'input_vat' => 0.0, 'input_vat_already_deducted' => 0.0];

        foreach ($entries as $entry) {
            if ($entry['activity'] !== $activityId || $entry['date'] < $from->toDateString() || $entry['date'] > $to->toDateString()) {
                continue;
            }

            if ($entry['type'] === 'sales') {
                // An internal transfer between the activities is not an external operation: its VAT counts, its taxable amount does not (VP2 / VP3).
                $totals['sales_taxable'] += $entry['internal'] ? 0.0 : $entry['taxable'];
                $totals['output_vat'] += $entry['vat'];

                continue;
            }

            $totals['purchases_taxable'] += $entry['internal'] ? 0.0 : $entry['taxable'];
            $totals[$entry['prorated'] ? 'input_vat_already_deducted' : 'input_vat'] += $entry['deductible'];
        }

        return array_map(static fn (float $value): float => round($value, 2), $totals);
    }
}

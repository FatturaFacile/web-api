<?php

declare(strict_types=1);

namespace Modules\TransferPricing\Application\Services;

use Modules\TransferPricing\Domain\Enums\AllocationDriver;
use Modules\TransferPricing\Domain\Enums\CostClassification;
use Modules\TransferPricing\Domain\Exceptions\TransferPricingException;
use Modules\TransferPricing\Domain\Services\Cents;
use Modules\TransferPricing\Domain\Services\CostClassifier;
use Modules\TransferPricing\Domain\Services\LargestRemainder;
use Modules\TransferPricing\Models\IntercompanyAgreement;

/**
 * The cost plus allocation engine (OECD Guidelines chapter VII, intra-group services). For the costs of the provider's shared centers:
 *  1. classifies every cost: shareholder activity (excluded, 0% charged), pass-through (recharged at cost, 0% mark-up), eligible (direct / indirect);
 *  2. spreads it over the recipient agreements by the certified driver (IT users, headcount, revenue, logged hours or a custom key that adds up to 100%),
 *     with the penny reconciliation of LargestRemainder, so the parts add up to the cost to the cent;
 *  3. applies the contractual mark-up of each agreement to its share of the eligible base only.
 * Pure computation: no database access (the costs and agreements are given), so it is deterministic and unit-testable.
 */
final readonly class CostPlusAllocationEngine
{
    public function __construct(private CostClassifier $classifier) {}

    /**
     * @param  list<array{source_id: string, source_type: string, cost_center_id: string|null, account_code: string|null, nature_type: string, description: string|null, posting_date: string, amount: string}>  $costs
     * @param  list<IntercompanyAgreement>  $agreements
     * @param  array<string, array{classification: string, note: string}>  $overrides  manual reclassifications by source id
     * @return array{lines: list<array<string, mixed>>, totals: array<string, string>, by_agreement: array<string, array<string, string>>, drivers: array<string, float>}
     */
    public function allocate(array $costs, array $agreements, float $exchangeRate = 1.0, array $overrides = []): array
    {
        $drivers = $this->driverWeights($agreements);
        $byId = [];

        foreach ($agreements as $agreement) {
            $byId[(string) $agreement->getKey()] = $agreement;
        }

        $lines = [];
        $totals = ['raw' => 0, 'excluded' => 0, 'pass_through' => 0, 'eligible' => 0, 'markup' => 0];
        $perAgreement = [];

        foreach ($byId as $id => $agreement) {
            $perAgreement[$id] = ['eligible' => 0, 'pass_through' => 0, 'excluded' => 0, 'markup' => 0];
        }

        foreach ($costs as $cost) {
            $applicable = array_filter($byId, static fn (IntercompanyAgreement $agreement): bool => ($agreement->shared_cost_center_ids ?? []) === []
                || in_array((string) $cost['cost_center_id'], array_map('strval', $agreement->shared_cost_center_ids ?? []), true));

            if ($applicable === []) {
                continue;
            }

            $raw = (int) round(Cents::from($cost['amount']) * $exchangeRate);
            $override = $overrides[$cost['source_id']] ?? null;
            $original = $this->classifier->classify($cost, $this->rulesOf($applicable));
            $classification = $override !== null ? (CostClassification::tryFrom($override['classification']) ?? $original) : $original;

            $weights = array_map(static fn (string $id): float => $drivers[$id], array_keys($applicable));
            $weights = array_combine(array_keys($applicable), $weights);
            $weightSum = array_sum($weights);
            $split = LargestRemainder::split($raw, $weights);
            $totals['raw'] += $raw;

            foreach ($applicable as $id => $agreement) {
                $allocated = $split[$id];
                $charged = $classification !== CostClassification::SHAREHOLDER_COST_EXCLUDED;
                $markupPct = $classification === CostClassification::PASS_THROUGH_NO_MARKUP || ! $charged ? '0' : (string) $agreement->markup_percentage;
                $markup = Cents::percent($allocated, $markupPct);
                $share = $weightSum > 0 ? round($weights[$id] / $weightSum * 100, 6) : 0.0;

                $bucket = match ($classification) {
                    CostClassification::SHAREHOLDER_COST_EXCLUDED => 'excluded',
                    CostClassification::PASS_THROUGH_NO_MARKUP => 'pass_through',
                    default => 'eligible',
                };
                $totals[$bucket] += $allocated;
                $totals['markup'] += $markup;
                $perAgreement[$id][$bucket] += $allocated;
                $perAgreement[$id]['markup'] += $markup;

                $lines[] = [
                    'agreement_id' => $id,
                    'recipient_tenant_id' => (string) $agreement->recipient_tenant_id,
                    'recipient_company_id' => $agreement->recipient_company_id,
                    'cost_classification' => $classification->value,
                    'original_classification' => $override !== null ? $original->value : null,
                    'override_note' => $override['note'] ?? null,
                    'raw_amount' => Cents::format($raw),
                    'driver_share_pct' => number_format($share, 6, '.', ''),
                    'allocated_base_amount' => Cents::format($allocated),
                    'markup_pct' => number_format((float) $markupPct, 4, '.', ''),
                    'markup_amount' => Cents::format($markup),
                    'total_line_amount' => Cents::format($charged ? $allocated + $markup : 0),
                    'source_reference_type' => 'analytical_ledger_entry',
                    'source_reference_id' => $cost['source_id'],
                    'source_description' => $cost['description'],
                    'account_code' => $cost['account_code'],
                    'cost_center_id' => $cost['cost_center_id'],
                    'posting_date' => $cost['posting_date'],
                    'benefit_test_evidence' => [
                        'nature_type' => $cost['nature_type'],
                        'source_type' => $cost['source_type'],
                        'driver' => $agreement->allocation_driver->value,
                        'driver_value' => $agreement->driver_certified_values['value'] ?? null,
                        'driver_certified_by' => $agreement->driver_certified_values['certified_by'] ?? null,
                        'driver_certified_at' => $agreement->driver_certified_values['certified_at'] ?? null,
                    ],
                ];
            }
        }

        return [
            'lines' => $lines,
            'totals' => [
                'total_raw_costs' => Cents::format($totals['raw']),
                'excluded_shareholder_costs' => Cents::format($totals['excluded']),
                'passthrough_costs' => Cents::format($totals['pass_through']),
                'eligible_cost_base' => Cents::format($totals['eligible']),
                'applied_markup_amount' => Cents::format($totals['markup']),
                'total_recharge_amount' => Cents::format($totals['eligible'] + $totals['pass_through'] + $totals['markup']),
            ],
            'by_agreement' => array_map(static fn (array $figures): array => [
                'excluded' => Cents::format($figures['excluded']),
                'passthrough' => Cents::format($figures['pass_through']),
                'eligible' => Cents::format($figures['eligible']),
                'markup' => Cents::format($figures['markup']),
                'recharge' => Cents::format($figures['eligible'] + $figures['pass_through'] + $figures['markup']),
            ], $perAgreement),
            'drivers' => $drivers,
        ];
    }

    /**
     * Weight of every agreement under the certified driver. One driver for the whole run; the driver values must be certified; a custom key adds up to 100%.
     *
     * @param  list<IntercompanyAgreement>  $agreements
     * @return array<string, float> agreement id => weight
     *
     * @throws TransferPricingException
     */
    public function driverWeights(array $agreements): array
    {
        if ($agreements === []) {
            throw TransferPricingException::because('agreements_required');
        }

        $driver = $agreements[0]->allocation_driver;
        $weights = [];

        foreach ($agreements as $agreement) {
            if ($agreement->allocation_driver !== $driver) {
                throw TransferPricingException::because('mixed_drivers');
            }

            $values = $agreement->driver_certified_values ?? [];
            $value = $values['value'] ?? null;

            if (! is_numeric($value) || (float) $value <= 0) {
                throw TransferPricingException::because('driver_value_missing', ['contract' => $agreement->contract_code]);
            }

            if (empty($values['certified_at'])) {
                throw TransferPricingException::because('driver_not_certified', ['contract' => $agreement->contract_code]);
            }

            $weights[(string) $agreement->getKey()] = (float) $value;
        }

        if ($driver === AllocationDriver::CUSTOM_KEY && abs(array_sum($weights) - 100.0) > 0.005) {
            throw TransferPricingException::because('custom_key_not_100', ['sum' => number_format(array_sum($weights), 2, '.', '')]);
        }

        return $weights;
    }

    /**
     * @param  array<string, IntercompanyAgreement>  $agreements
     * @return list<array<string, mixed>>
     */
    private function rulesOf(array $agreements): array
    {
        $rules = [];

        foreach ($agreements as $agreement) {
            foreach ($agreement->classification_rules ?? [] as $rule) {
                $rules[] = $rule;
            }
        }

        return $rules;
    }
}

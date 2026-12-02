<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Application\Queries;

use Modules\CollectionRemittances\Domain\Enums\BatchStatus;
use Modules\CollectionRemittances\Domain\Enums\TrafficLight;
use Modules\CollectionRemittances\Domain\Services\AdvanceCalculator as Calc;
use Modules\CollectionRemittances\Models\BankCreditLine;
use Modules\CollectionRemittances\Models\CollectionRemittanceBatch;

/**
 * Castelletto dashboard: per bank the granted, utilised and available amounts of every facility, the utilisation percentage with its traffic light
 * (GREEN below 70, AMBER from 70, RED from 90) and the batches that still hold the line.
 */
final readonly class GetBankCreditLinesDashboardQuery
{
    private const array ACTIVE = [BatchStatus::VALIDATED, BatchStatus::FILE_GENERATED, BatchStatus::SUBMITTED_TO_BANK, BatchStatus::PARTIALLY_SETTLED];

    /**
     * @return list<array<string, mixed>>
     */
    public function __invoke(?string $bankAccountId = null): array
    {
        $lines = BankCreditLine::query()
            ->with('bankAccount')
            ->where('is_active', true)
            ->when($bankAccountId !== null, static fn ($query) => $query->where('company_bank_account_id', $bankAccountId))
            ->orderBy('company_bank_account_id')
            ->orderBy('facility_type')
            ->get();

        $active = CollectionRemittanceBatch::query()
            ->whereIn('status', array_map(static fn (BatchStatus $status): string => $status->value, self::ACTIVE))
            ->orderByDesc('batch_number')
            ->get(['id', 'batch_number', 'batch_type', 'accounting_mode', 'status', 'company_bank_account_id', 'bank_credit_line_id', 'total_amount', 'advance_amount', 'currency'])
            ->groupBy('company_bank_account_id');

        $banks = [];

        foreach ($lines->groupBy('company_bank_account_id') as $bankId => $bankLines) {
            $bank = $bankLines->first()->bankAccount;
            $entries = [];

            foreach ($bankLines as $line) {
                $percentage = Calc::utilizationPercentage((string) $line->utilized_amount, (string) $line->granted_limit_amount);
                $entries[] = [
                    'id' => $line->id,
                    'facility_type' => $line->facility_type->value,
                    'currency' => $line->currency,
                    'granted_limit_amount' => (string) $line->granted_limit_amount,
                    'utilized_amount' => (string) $line->utilized_amount,
                    'available_amount' => (string) $line->available_amount,
                    'utilization_percentage' => $percentage,
                    'traffic_light' => TrafficLight::forPercentage($percentage)->value,
                    'interest_rate_percentage' => (string) $line->interest_rate_percentage,
                    'advance_percentage' => (string) $line->advance_percentage,
                    'valid_to' => $line->valid_to?->toDateString(),
                ];
            }

            $banks[] = [
                'bank_account_id' => (string) $bankId,
                'bank_name' => $bank?->bank_name,
                'iban' => $bank?->iban,
                'currency' => $bank?->currency,
                'lines' => $entries,
                'worst_traffic_light' => $this->worst(array_column($entries, 'traffic_light')),
                'active_batches' => $active->get($bankId, collect())->map(static fn (CollectionRemittanceBatch $batch): array => [
                    'id' => $batch->id,
                    'batch_number' => $batch->batch_number,
                    'batch_type' => $batch->batch_type->value,
                    'accounting_mode' => $batch->accounting_mode->value,
                    'status' => $batch->status->value,
                    'total_amount' => (string) $batch->total_amount,
                    'advance_amount' => (string) $batch->advance_amount,
                ])->values()->all(),
            ];
        }

        return $banks;
    }

    /**
     * @param  list<string>  $lights
     */
    private function worst(array $lights): string
    {
        return match (true) {
            in_array(TrafficLight::RED->value, $lights, true) => TrafficLight::RED->value,
            in_array(TrafficLight::AMBER->value, $lights, true) => TrafficLight::AMBER->value,
            default => TrafficLight::GREEN->value,
        };
    }
}

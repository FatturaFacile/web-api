<?php

declare(strict_types=1);

namespace Modules\TransferPricing\Application\Services;

use Carbon\CarbonInterface;
use Modules\Controlling\Models\AnalyticalLedgerEntry;
use Modules\TransferPricing\Domain\Enums\RunStatus;
use Modules\TransferPricing\Domain\Enums\RunType;
use Modules\TransferPricing\Models\AllocationRun;
use Modules\TransferPricing\Models\AllocationRunLine;
use Modules\TransferPricing\Models\IntercompanyAgreement;

/**
 * Collects the costs the provider incurred in the shared service centers of the agreements for a period: the analytical ledger entries that are not
 * revenue (purchase invoices, timesheets, payroll, overhead...). A cost already charged by an approved or invoiced regular run of one of the agreements
 * is not collected again, so a cost is never recharged twice.
 */
final class CostCollector
{
    /**
     * @param  iterable<IntercompanyAgreement>  $agreements
     * @return list<array{source_id: string, source_type: string, cost_center_id: string|null, account_code: string|null, nature_type: string, description: string|null, posting_date: string, amount: string}>
     */
    public function collect(iterable $agreements, CarbonInterface $from, CarbonInterface $to, ?string $exceptRunId = null): array
    {
        $agreementIds = [];
        $centerIds = [];

        foreach ($agreements as $agreement) {
            $agreementIds[] = (string) $agreement->getKey();

            foreach ($agreement->shared_cost_center_ids ?? [] as $centerId) {
                $centerIds[(string) $centerId] = true;
            }
        }

        if ($centerIds === []) {
            return [];
        }

        $charged = $this->chargedSources($agreementIds, $exceptRunId);
        $rows = [];

        $entries = AnalyticalLedgerEntry::query()
            ->where('nature_type', '!=', 'revenue')
            ->whereIn('cost_center_id', array_keys($centerIds))
            ->whereDate('posting_date', '>=', $from->toDateString())
            ->whereDate('posting_date', '<=', $to->toDateString())
            ->orderBy('posting_date')
            ->orderBy('id')
            ->get();

        foreach ($entries as $entry) {
            if (isset($charged[(string) $entry->getKey()]) || (float) $entry->amount === 0.0) {
                continue;
            }

            $rows[] = [
                'source_id' => (string) $entry->getKey(),
                'source_type' => (string) $entry->source_type,
                'cost_center_id' => $entry->cost_center_id === null ? null : (string) $entry->cost_center_id,
                'account_code' => $entry->getAttribute('account_code') === null ? null : (string) $entry->getAttribute('account_code'),
                'nature_type' => (string) $entry->nature_type,
                'description' => $entry->description,
                'posting_date' => $entry->posting_date->toDateString(),
                'amount' => (string) $entry->amount,
            ];
        }

        return $rows;
    }

    /**
     * @param  list<string>  $agreementIds
     * @return array<string, true>
     */
    private function chargedSources(array $agreementIds, ?string $exceptRunId): array
    {
        $runIds = AllocationRun::query()
            ->where('run_type', RunType::REGULAR->value)
            ->whereIn('status', [RunStatus::APPROVED->value, RunStatus::INVOICED->value])
            ->when($exceptRunId !== null, fn ($query) => $query->whereKeyNot($exceptRunId))
            ->pluck('id');

        if ($runIds->isEmpty()) {
            return [];
        }

        $charged = [];

        AllocationRunLine::query()
            ->whereIn('run_id', $runIds)
            ->whereIn('agreement_id', $agreementIds)
            ->where('source_reference_type', 'analytical_ledger_entry')
            ->pluck('source_reference_id')
            ->each(static function (mixed $id) use (&$charged): void {
                $charged[(string) $id] = true;
            });

        return $charged;
    }
}

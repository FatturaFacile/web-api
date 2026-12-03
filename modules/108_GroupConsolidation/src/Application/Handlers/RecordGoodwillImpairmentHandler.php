<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Application\Handlers;

use Illuminate\Support\Facades\DB;
use Modules\GroupConsolidation\Application\Commands\RecordGoodwillImpairmentCommand;
use Modules\GroupConsolidation\Application\Services\PerimeterGuard;
use Modules\GroupConsolidation\Domain\Exceptions\GroupConsolidationException;
use Modules\GroupConsolidation\Domain\Support\Dec;
use Modules\GroupConsolidation\Models\ConsGoodwillSchedule;

/**
 * Records the write-down of the goodwill of an entity for a fiscal year. It is kept apart from the computed schedule, which is rebuilt by every run and
 * deducts the write-down from the net book value; the perimeter goes back to draft until the next run.
 */
final readonly class RecordGoodwillImpairmentHandler
{
    public function __construct(private PerimeterGuard $guard) {}

    public function handle(RecordGoodwillImpairmentCommand $command): ConsGoodwillSchedule
    {
        $perimeter = $this->guard->find($command->perimeterId);
        $this->guard->assertEditable($perimeter);
        $node = $this->guard->findNode($command->nodeId);

        if ((string) $node->perimeter_id !== (string) $perimeter->id || $node->parent_node_id === null) {
            throw GroupConsolidationException::unprocessable('node_not_found');
        }

        $year = $command->fiscalYear ?? (int) $perimeter->fiscal_year;
        $amount = Dec::norm($command->amount);

        if (! Dec::isPositive($amount)) {
            throw GroupConsolidationException::unprocessable('impairment_amount_invalid');
        }

        $acquisitionYear = $node->acquisition_date?->year;

        if ($year > (int) $perimeter->fiscal_year || ($acquisitionYear !== null && $year < $acquisitionYear)) {
            throw GroupConsolidationException::unprocessable('impairment_year_invalid');
        }

        return DB::transaction(function () use ($perimeter, $node, $year, $amount, $command): ConsGoodwillSchedule {
            $row = ConsGoodwillSchedule::query()->where('perimeter_id', $perimeter->id)->where('node_id', $node->id)->where('fiscal_year', $year)->first();

            if ($row === null) {
                $row = ConsGoodwillSchedule::query()->create([
                    'tenant_id' => $perimeter->tenant_id,
                    'perimeter_id' => $perimeter->id,
                    'node_id' => $node->id,
                    'fiscal_year' => $year,
                    'kind' => 'pending',
                ]);
            }

            $row->update(['impairment' => $amount, 'impairment_reason' => $command->reason]);
            $this->guard->markStale($perimeter);
            $this->guard->audit($perimeter, 'impairment_recorded', ['node_id' => $node->id, 'year' => $year, 'amount' => $amount], $command->userId);

            return $row->refresh();
        });
    }
}

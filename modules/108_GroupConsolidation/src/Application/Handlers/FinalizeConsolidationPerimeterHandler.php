<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Application\Handlers;

use Illuminate\Support\Facades\DB;
use Modules\GroupConsolidation\Application\Commands\FinalizeConsolidationPerimeterCommand;
use Modules\GroupConsolidation\Application\Commands\ReopenConsolidationPerimeterCommand;
use Modules\GroupConsolidation\Application\Services\PerimeterGuard;
use Modules\GroupConsolidation\Domain\Enums\PerimeterStatus;
use Modules\GroupConsolidation\Domain\Exceptions\GroupConsolidationException;
use Modules\GroupConsolidation\Models\ConsEliminationJournal;
use Modules\GroupConsolidation\Models\ConsEliminationJournalLine;
use Modules\GroupConsolidation\Models\ConsPerimeter;

/**
 * Finalizes an executed perimeter (refused while a reciprocal variance above the tolerance is unresolved, unless forced) and reopens a finalized one.
 */
final readonly class FinalizeConsolidationPerimeterHandler
{
    public function __construct(private PerimeterGuard $guard) {}

    public function finalize(FinalizeConsolidationPerimeterCommand $command): ConsPerimeter
    {
        return DB::transaction(function () use ($command): ConsPerimeter {
            $perimeter = ConsPerimeter::query()->whereKey($command->perimeterId)->lockForUpdate()->first();

            if ($perimeter === null) {
                throw GroupConsolidationException::notFound('perimeter_not_found');
            }

            if ($perimeter->status !== PerimeterStatus::Eliminated) {
                throw GroupConsolidationException::conflict('perimeter_not_executed');
            }

            $journalIds = ConsEliminationJournal::query()->where('perimeter_id', $perimeter->id)->pluck('id');
            $variances = ConsEliminationJournalLine::query()->whereIn('journal_id', $journalIds)->where('is_variance', true)->count();

            if ($variances > 0 && ! $command->force) {
                throw GroupConsolidationException::conflict('unresolved_variances', ['variances' => $variances]);
            }

            $perimeter->update(['status' => PerimeterStatus::Finalized, 'finalized_at' => now(), 'finalized_by' => $command->userId]);
            $this->guard->audit($perimeter, 'finalized', ['variances' => $variances, 'forced' => $command->force], $command->userId);

            return ConsPerimeter::query()->withCount('nodes')->whereKey($perimeter->id)->firstOrFail();
        });
    }

    public function reopen(ReopenConsolidationPerimeterCommand $command): ConsPerimeter
    {
        return DB::transaction(function () use ($command): ConsPerimeter {
            $perimeter = ConsPerimeter::query()->whereKey($command->perimeterId)->lockForUpdate()->first();

            if ($perimeter === null) {
                throw GroupConsolidationException::notFound('perimeter_not_found');
            }

            if ($perimeter->status !== PerimeterStatus::Finalized) {
                throw GroupConsolidationException::conflict('perimeter_not_finalized');
            }

            $perimeter->update(['status' => PerimeterStatus::Eliminated, 'finalized_at' => null, 'finalized_by' => null]);
            $this->guard->audit($perimeter, 'reopened', [], $command->userId);

            return ConsPerimeter::query()->withCount('nodes')->whereKey($perimeter->id)->firstOrFail();
        });
    }
}

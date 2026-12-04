<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Application\Commands;

use Illuminate\Support\Facades\DB;
use Modules\GrantsInnovation\Application\Services\DossierService;
use Modules\GrantsInnovation\Application\Services\GrantsLedgerPoster;
use Modules\GrantsInnovation\Domain\Enums\DossierStatus;
use Modules\GrantsInnovation\Domain\Exceptions\GrantsDomainException;
use Modules\GrantsInnovation\Models\DeferredIncomeSchedule;

/**
 * Posts to the general ledger the OIC 16 entries of a dossier: the recognition of the credit and the release of every deferred income year that has ended
 * (the current year is posted at its closing, a future one never). Rows already posted are skipped, so the command can run again at every year end.
 */
final class PostGrantAccountingCommand
{
    public function __construct(private readonly DossierService $dossiers, private readonly GrantsLedgerPoster $ledger) {}

    /**
     * @return array{recognition_entry_id: string|null, released_years: list<int>, skipped_years: list<int>}
     *
     * @throws GrantsDomainException dossier_closed, not_synchronised
     */
    public function handle(string $dossierId, ?string $actorId, ?int $upToYear = null): array
    {
        $dossier = $this->dossiers->find($dossierId);

        if ($dossier->status === DossierStatus::Closed) {
            throw GrantsDomainException::because('dossier_closed');
        }

        $schedules = DeferredIncomeSchedule::query()->where('dossier_id', $dossier->id)->orderBy('fiscal_year')->get();

        if ($schedules->isEmpty()) {
            throw GrantsDomainException::because('not_synchronised');
        }

        $limit = $upToYear ?? ((int) now()->year - 1);

        return DB::transaction(function () use ($dossier, $schedules, $actorId, $limit): array {
            $recognition = $this->ledger->postRecognition($dossier, $actorId);
            $released = [];
            $skipped = [];

            foreach ($schedules as $schedule) {
                if ($schedule->is_posted) {
                    continue;
                }

                if ((int) $schedule->fiscal_year > $limit) {
                    $skipped[] = (int) $schedule->fiscal_year;

                    continue;
                }

                $entry = $this->ledger->postDeferredRelease($schedule, $actorId);
                $schedule->forceFill(['is_posted' => true, 'journal_entry_id' => $entry?->id])->save();
                $released[] = (int) $schedule->fiscal_year;
            }

            return ['recognition_entry_id' => $recognition?->id === null ? null : (string) $recognition->id, 'released_years' => $released, 'skipped_years' => $skipped];
        });
    }
}

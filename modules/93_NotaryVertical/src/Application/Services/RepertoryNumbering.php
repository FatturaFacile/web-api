<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Application\Services;

use App\Services\Tenancy\TenantContext;
use Carbon\CarbonInterface;
use Illuminate\Database\UniqueConstraintViolationException;
use Illuminate\Support\Facades\DB;
use Modules\NotaryVertical\Domain\Exceptions\NotaryException;
use Modules\NotaryVertical\Models\DeedDossier;
use Modules\NotaryVertical\Models\RepertoryEntry;
use Modules\NotaryVertical\Models\RepertorySequence;

/**
 * Immutable, gap-free progressive numbering of the repertory: one sequence per tenant, notary, year and series (acts inter vivos, last wills, protests;
 * the collection number is a sequence of its own). The sequence row is locked (`lockForUpdate`) inside the same transaction that writes the entry, so a
 * failure rolls the number back with the entry: there are neither duplicates nor gaps.
 */
final class RepertoryNumbering
{
    public const string COLLECTION = 'collection';

    public function __construct(private readonly TenantContext $tenantContext) {}

    /**
     * Writes the repertory entry of a stipulated deed and consumes its number (and its collection number when the deed is collected).
     *
     * @param  array{fee_cents: int, archive_tax_cents: int, cassa_cents: int, cantonal_duties_cents: int}  $amounts
     *
     * @throws NotaryException repertory_already_issued
     */
    public function issue(DeedDossier $dossier, CarbonInterface $date, array $amounts, bool $collected, string $partiesSummary): RepertoryEntry
    {
        return DB::transaction(function () use ($dossier, $date, $amounts, $collected, $partiesSummary): RepertoryEntry {
            if (RepertoryEntry::query()->where('dossier_id', $dossier->id)->exists()) {
                throw NotaryException::because('repertory_already_issued');
            }

            $series = $dossier->category->series()->value;
            $year = (int) $date->format('Y');
            $number = $this->next((string) $dossier->notary_code, $year, $series);
            $collection = $collected ? $this->next((string) $dossier->notary_code, $year, self::COLLECTION) : null;

            return RepertoryEntry::query()->create([
                'tenant_id' => (string) $this->tenantContext->getTenantId(),
                'dossier_id' => (string) $dossier->id,
                'notary_code' => $dossier->notary_code,
                'series' => $series,
                'year' => $year,
                'repertory_number' => $number,
                'collection_number' => $collection,
                'entry_date' => $date->toDateString(),
                'jurisdiction' => $dossier->jurisdiction->value,
                'legal_nature' => $dossier->category->value,
                'parties_summary' => $partiesSummary,
                'declared_value' => $dossier->declared_value,
                'repertory_fee' => $this->decimal($amounts['fee_cents']),
                'archive_tax' => $this->decimal($amounts['archive_tax_cents']),
                'cassa_contribution' => $this->decimal($amounts['cassa_cents']),
                'cantonal_duties' => $this->decimal($amounts['cantonal_duties_cents']),
            ]);
        });
    }

    /**
     * Next number of a sequence; must run inside a transaction (the row lock lasts until it ends).
     */
    public function next(string $notaryCode, int $year, string $series): int
    {
        $sequence = $this->locked($notaryCode, $year, $series);
        $sequence->last_number++;
        $sequence->save();

        return $sequence->last_number;
    }

    private function locked(string $notaryCode, int $year, string $series): RepertorySequence
    {
        $find = fn (): ?RepertorySequence => RepertorySequence::query()
            ->where('notary_code', $notaryCode)->where('year', $year)->where('series', $series)->lockForUpdate()->first();

        $sequence = $find();

        if ($sequence !== null) {
            return $sequence;
        }

        try {
            DB::transaction(fn () => RepertorySequence::query()->create([
                'tenant_id' => (string) $this->tenantContext->getTenantId(), 'notary_code' => $notaryCode, 'year' => $year, 'series' => $series, 'last_number' => 0,
            ]));
        } catch (UniqueConstraintViolationException) {
            // A concurrent request created the row first: lock the one that exists.
        }

        return $find() ?? throw NotaryException::because('repertory_sequence_unavailable', [], 500);
    }

    private function decimal(int $cents): string
    {
        return intdiv($cents, 100).'.'.str_pad((string) ($cents % 100), 2, '0', STR_PAD_LEFT);
    }
}

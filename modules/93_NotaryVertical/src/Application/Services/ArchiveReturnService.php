<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Application\Services;

use App\Services\Tenancy\TenantContext;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Collection as EloquentCollection;
use Illuminate\Support\Collection;
use Illuminate\Support\Facades\DB;
use Modules\NotaryVertical\Domain\Exceptions\NotaryException;
use Modules\NotaryVertical\Models\ArchiveReturn;
use Modules\NotaryVertical\Models\RepertoryEntry;

/**
 * Monthly return to the district notarial archive (prospetto mensile): the repertory entries of the month with the total of the repertory fees, of the
 * 10 % Tassa di Archivio and of the Cassa contributions, per series. Regenerating a month replaces its totals; the CSV export lists the entries.
 */
final class ArchiveReturnService
{
    public function __construct(private readonly TenantContext $tenantContext) {}

    /**
     * @return LengthAwarePaginator<int, ArchiveReturn>
     */
    public function paginate(?int $year, int $perPage): LengthAwarePaginator
    {
        $query = ArchiveReturn::query()->orderByDesc('year')->orderByDesc('month');

        if ($year !== null) {
            $query->where('year', $year);
        }

        return $query->paginate($perPage);
    }

    /**
     * @throws NotaryException no_entries_in_month
     */
    public function generate(string $notaryCode, int $year, int $month, ?string $userId): ArchiveReturn
    {
        return DB::transaction(function () use ($notaryCode, $year, $month, $userId): ArchiveReturn {
            $entries = $this->entries($notaryCode, $year, $month);

            if ($entries->isEmpty()) {
                throw NotaryException::because('no_entries_in_month');
            }

            $summary = [];

            foreach ($entries->groupBy(static fn (RepertoryEntry $entry): string => $entry->series->value) as $series => $rows) {
                $summary[$series] = [
                    'count' => $rows->count(),
                    'first_number' => $rows->min('repertory_number'),
                    'last_number' => $rows->max('repertory_number'),
                    'declared_value' => $this->decimal($this->sum($rows, 'declared_value')),
                    'repertory_fees' => $this->decimal($this->sum($rows, 'repertory_fee')),
                    'archive_tax' => $this->decimal($this->sum($rows, 'archive_tax')),
                    'cassa' => $this->decimal($this->sum($rows, 'cassa_contribution')),
                ];
            }

            $values = [
                'entries_count' => $entries->count(),
                'total_declared_value' => $this->decimal($this->sum($entries, 'declared_value')),
                'total_repertory_fees' => $this->decimal($this->sum($entries, 'repertory_fee')),
                'total_archive_tax' => $this->decimal($this->sum($entries, 'archive_tax')),
                'total_cassa' => $this->decimal($this->sum($entries, 'cassa_contribution')),
                'series_summary' => $summary,
                'generated_at' => now(),
                'generated_by' => $userId,
            ];
            $existing = ArchiveReturn::query()->where('notary_code', $notaryCode)->where('year', $year)->where('month', $month)->first();

            if ($existing !== null) {
                $existing->update($values);

                return $existing->refresh();
            }

            return ArchiveReturn::query()->create($values + [
                'tenant_id' => (string) $this->tenantContext->getTenantId(), 'notary_code' => $notaryCode, 'year' => $year, 'month' => $month,
            ]);
        });
    }

    /**
     * @throws NotaryException archive_return_not_found
     */
    public function find(string $id): ArchiveReturn
    {
        return ArchiveReturn::query()->find($id) ?? throw NotaryException::because('archive_return_not_found', [], 404);
    }

    /**
     * CSV of the entries of the month (header row first).
     *
     * @throws NotaryException archive_return_not_found
     */
    public function export(string $id): string
    {
        $return = $this->find($id);
        $stream = fopen('php://temp', 'r+');

        if ($stream === false) {
            throw NotaryException::because('export_failed', [], 500);
        }

        fputcsv($stream, ['series', 'repertory_number', 'collection_number', 'date', 'legal_nature', 'parties', 'declared_value', 'repertory_fee', 'archive_tax', 'cassa'], ',', '"', '');

        foreach ($this->entries((string) $return->notary_code, $return->year, $return->month) as $entry) {
            fputcsv($stream, [
                $entry->series->value, $entry->repertory_number, $entry->collection_number ?? '', $entry->entry_date->toDateString(), $entry->legal_nature,
                $entry->parties_summary, $entry->declared_value, $entry->repertory_fee, $entry->archive_tax, $entry->cassa_contribution,
            ], ',', '"', '');
        }

        fputcsv($stream, ['TOTAL', '', '', '', '', '', $return->total_declared_value, $return->total_repertory_fees, $return->total_archive_tax, $return->total_cassa], ',', '"', '');
        rewind($stream);
        $csv = (string) stream_get_contents($stream);
        fclose($stream);

        return $csv;
    }

    /**
     * @return EloquentCollection<int, RepertoryEntry>
     */
    private function entries(string $notaryCode, int $year, int $month): EloquentCollection
    {
        $from = sprintf('%04d-%02d-01', $year, $month);
        $to = date('Y-m-t', (int) strtotime($from));

        return RepertoryEntry::query()
            ->where('notary_code', $notaryCode)
            ->whereBetween('entry_date', [$from, $to])
            ->orderBy('series')->orderBy('repertory_number')
            ->get();
    }

    /**
     * @param  Collection<int, RepertoryEntry>  $rows
     */
    private function sum(Collection $rows, string $field): int
    {
        return (int) $rows->sum(static fn (RepertoryEntry $entry): int => (int) round((float) $entry->{$field} * 100));
    }

    private function decimal(int $cents): string
    {
        return intdiv($cents, 100).'.'.str_pad((string) ($cents % 100), 2, '0', STR_PAD_LEFT);
    }
}

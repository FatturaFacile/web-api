<?php

declare(strict_types=1);

namespace Modules\BulkOperations\Services\Processing;

use Modules\BulkOperations\Domain\Registry\BulkEntityDefinition;

/**
 * Finds the existing records an import row duplicates, on an exact (single column) or composite key, case-insensitively and within the
 * tenant. Rows are matched a chunk at a time with `LOWER(column) IN (...)`, portable SQL for SQLite and PostgreSQL.
 */
final class DedupeMatcher
{
    private const int QueryChunk = 400;

    /**
     * @param  list<ProcessedRow>  $rows
     * @return array<int, string> row number => id of the matching record
     */
    public function match(BulkEntityDefinition $entity, string $dedupeKey, array $rows): array
    {
        $columns = $entity->dedupeColumns($dedupeKey);
        $signatures = [];

        foreach ($rows as $row) {
            $signature = $this->signature($columns, $this->effectiveValues($row));

            if ($signature !== null) {
                $signatures[$row->rowNumber] = $signature;
            }
        }

        if ($signatures === []) {
            return [];
        }

        $known = [];

        foreach (array_chunk(array_unique($signatures), self::QueryChunk) as $chunk) {
            $query = $entity->query()->select(array_merge(['id'], $columns));

            if (count($columns) === 1) {
                $values = array_map(static fn (string $signature): string => $signature, $chunk);
                $query->whereRaw('LOWER('.$columns[0].') IN ('.implode(',', array_fill(0, count($values), '?')).')', $values);
            } else {
                $query->where(function ($group) use ($chunk, $columns): void {
                    foreach ($chunk as $signature) {
                        $parts = explode("\x1F", $signature);
                        $group->orWhere(function ($inner) use ($columns, $parts): void {
                            foreach ($columns as $position => $column) {
                                $inner->whereRaw('LOWER('.$column.') = ?', [$parts[$position]]);
                            }
                        });
                    }
                });
            }

            foreach ($query->get() as $record) {
                $recordSignature = $this->signature($columns, $record->getAttributes());

                if ($recordSignature !== null) {
                    $known[$recordSignature] ??= (string) $record->getAttribute('id');
                }
            }
        }

        $matches = [];

        foreach ($signatures as $rowNumber => $signature) {
            if (isset($known[$signature])) {
                $matches[$rowNumber] = $known[$signature];
            }
        }

        return $matches;
    }

    /**
     * The values a new record of the row would hold: the file values, with the field defaults where the file is blank.
     *
     * @return array<string, mixed>
     */
    public function effectiveValues(ProcessedRow $row): array
    {
        $values = $row->attributes;

        foreach ($row->defaults as $column => $default) {
            if (($values[$column] ?? null) === null) {
                $values[$column] = $default;
            }
        }

        return $values;
    }

    /**
     * @param  list<string>  $columns
     * @param  array<string, mixed>  $values
     */
    public function signature(array $columns, array $values): ?string
    {
        $parts = [];

        foreach ($columns as $column) {
            $value = $values[$column] ?? null;

            if ($value === null || trim((string) $value) === '') {
                return null;
            }

            $parts[] = mb_strtolower(trim((string) $value));
        }

        return implode("\x1F", $parts);
    }
}

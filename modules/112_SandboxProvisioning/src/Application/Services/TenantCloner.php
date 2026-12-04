<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Application\Services;

use Illuminate\Support\Facades\DB;
use Ramsey\Uuid\Uuid;
use Throwable;

/**
 * Copies every tenant owned row of one tenant into another (a template into a demo, a production tenant into a staging sandbox), keeping the referential
 * integrity: each row id becomes the UUIDv5 of (target tenant, old id), every column that holds one of the copied ids (foreign keys, but also ids inside JSON
 * documents) is rewritten to the new id, and the amounts, dates and codes are copied untouched, so the financial totals of the copy equal the source.
 * The tables come in foreign key order; the columns that point forward (cycles, self references) are inserted empty and patched at the end.
 *
 * Each table is copied in its own savepoint: a table that cannot be copied (a unique constraint that is not tenant scoped, for example) is reported in
 * `failed` and does not stop the others. The ids of the copied rows are held in memory (36 bytes each), the rows are streamed and inserted in chunks.
 */
final class TenantCloner
{
    private const string UUID_PATTERN = '/[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}/i';

    /** @var array<string, string> ids of rows that are not copied (the persona users) mapped to the ids that replace them in the copy, lower case */
    private array $overrides = [];

    public function __construct(private readonly TenantTableCatalog $catalog) {}

    /**
     * @param  (callable(int, int, string): void)|null  $progress  receives (tables done, tables total, table name)
     * @param  array<string, string>  $overrides  old id => new id for references to rows that are not copied (the persona users of the template become the persona users of the sandbox)
     * @return array{tables: int, rows: int, failed: list<array{table: string, error: string}>}
     */
    public function clone(string $sourceTenantId, string $targetTenantId, ?callable $progress = null, array $overrides = []): array
    {
        $this->overrides = array_change_key_case($overrides, CASE_LOWER);
        $tables = $this->catalog->cloneable();
        $known = $this->collectIds($tables, $sourceTenantId);
        $report = ['tables' => 0, 'rows' => 0, 'failed' => []];
        $patches = [];
        $total = count($tables);

        foreach ($tables as $index => $table) {
            $name = (string) $table['name'];

            if ($progress !== null) {
                $progress($index, $total, $name);
            }

            if (! DB::table($name)->where('tenant_id', $sourceTenantId)->exists()) {
                continue;
            }

            try {
                $copied = DB::transaction(fn (): int => $this->copyTable($table, $sourceTenantId, $targetTenantId, $known));
                $report['tables']++;
                $report['rows'] += $copied;

                foreach ((array) $table['deferred'] as $column) {
                    $patches[] = [$name, (string) $column];
                }
            } catch (Throwable $exception) {
                $report['failed'][] = ['table' => $name, 'error' => mb_substr($exception->getMessage(), 0, 300)];
            }
        }

        $failedTables = array_column($report['failed'], 'table');

        foreach ($patches as [$name, $column]) {
            if (! in_array($name, $failedTables, true)) {
                $this->patchDeferred($name, $column, $sourceTenantId, $targetTenantId, $known);
            }
        }

        return $report;
    }

    /**
     * @param  list<array<string, mixed>>  $tables
     * @return array<string, true> every id of a copied row, lower case
     */
    private function collectIds(array $tables, string $sourceTenantId): array
    {
        $known = [];

        foreach ($tables as $table) {
            if (! $table['has_uuid_id']) {
                continue;
            }

            DB::table((string) $table['name'])->where('tenant_id', $sourceTenantId)->chunkById(2000, function ($rows) use (&$known): void {
                foreach ($rows as $row) {
                    $known[strtolower((string) $row->id)] = true;
                }
            }, 'id');
        }

        return $known;
    }

    /**
     * @param  array<string, mixed>  $table
     * @param  array<string, true>  $known
     */
    private function copyTable(array $table, string $sourceTenantId, string $targetTenantId, array $known): int
    {
        $name = (string) $table['name'];
        /** @var array<string, array{type: string, nullable: bool, auto_increment: bool}> $columns */
        $columns = $table['columns'];
        $skipped = $table['has_integer_id'] ? ['id'] : [];
        $names = array_values(array_diff(array_keys($columns), $skipped));
        $size = max(1, min((int) config('sandbox_demo.clone_chunk_size', 400), intdiv(30000, max(1, count($names)))));
        $deferred = array_flip((array) $table['deferred']);
        $nulled = array_flip((array) ($table['nulled'] ?? []));
        $buffer = [];
        $copied = 0;

        $rows = $table['has_uuid_id']
            ? DB::table($name)->where('tenant_id', $sourceTenantId)->lazyById($size, 'id')
            : DB::table($name)->where('tenant_id', $sourceTenantId)->cursor();

        foreach ($rows as $row) {
            $record = [];

            foreach ($names as $column) {
                $value = $row->{$column} ?? null;

                if ($column === 'tenant_id') {
                    $record[$column] = $targetTenantId;
                } elseif (isset($deferred[$column]) || isset($nulled[$column])) {
                    $record[$column] = null;
                } elseif ($column === 'id' && $table['has_uuid_id'] && is_string($value)) {
                    $record[$column] = $this->mapId($targetTenantId, $value);
                } else {
                    $record[$column] = $this->remap($value, $targetTenantId, $known);
                }
            }

            $buffer[] = $record;

            if (count($buffer) >= $size) {
                DB::table($name)->insert($buffer);
                $copied += count($buffer);
                $buffer = [];
            }
        }

        if ($buffer !== []) {
            DB::table($name)->insert($buffer);
            $copied += count($buffer);
        }

        return $copied;
    }

    /**
     * @param  array<string, true>  $known
     */
    private function patchDeferred(string $table, string $column, string $sourceTenantId, string $targetTenantId, array $known): void
    {
        DB::table($table)->where('tenant_id', $sourceTenantId)->whereNotNull($column)->chunkById(500, function ($rows) use ($table, $column, $targetTenantId, $known): void {
            foreach ($rows as $row) {
                $target = $this->remap($row->{$column}, $targetTenantId, $known);

                DB::table($table)->where('id', $this->mapId($targetTenantId, (string) $row->id))->update([$column => $target]);
            }
        }, 'id');
    }

    /**
     * @param  array<string, true>  $known
     */
    private function remap(mixed $value, string $targetTenantId, array $known): mixed
    {
        if (! is_string($value) || strlen($value) < 36) {
            return $value;
        }

        if (strlen($value) === 36) {
            return $this->overrides[strtolower($value)] ?? (isset($known[strtolower($value)]) ? $this->mapId($targetTenantId, $value) : $value);
        }

        if ($value[0] !== '{' && $value[0] !== '[') {
            return $value;
        }

        return preg_replace_callback(
            self::UUID_PATTERN,
            fn (array $match): string => $this->overrides[strtolower($match[0])] ?? (isset($known[strtolower($match[0])]) ? $this->mapId($targetTenantId, $match[0]) : $match[0]),
            $value,
        ) ?? $value;
    }

    /**
     * Deterministic id of a copied row: copying the same source twice into the same target gives the same ids, which keeps a reset stable.
     */
    public function mapId(string $targetTenantId, string $oldId): string
    {
        return Uuid::uuid5($targetTenantId, strtolower($oldId))->toString();
    }
}

<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Application\Services;

use App\Services\Tenancy\TenantSchemaPolicy;
use Illuminate\Support\Facades\Cache;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Schema;

/**
 * The tables that hold the data of one tenant (the ones with a tenant_id column), in foreign key dependency order: a table comes after the tables it
 * references. Read from the live schema, so a table added by a later module is cloned and purged without a change here. Cycles (and self references) are
 * resolved by marking the foreign key columns that point forward as `deferred`: the cloner inserts them empty and patches them once every table is in.
 */
final class TenantTableCatalog
{
    /** @var array<string, list<array<string, mixed>>> the catalog per schema version, kept for the life of the process (workers, test runs) */
    private static array $memo = [];

    /** @var list<array<string, mixed>>|null */
    private ?array $tables = null;

    /**
     * Every table with a tenant_id column, dependency ordered, with its columns and foreign keys.
     *
     * @return list<array{name: string, columns: array<string, array{type: string, nullable: bool, auto_increment: bool}>, has_uuid_id: bool, has_integer_id: bool, foreign_keys: list<array{columns: list<string>, table: string}>, deferred: list<string>}>
     */
    public function tables(): array
    {
        if ($this->tables !== null) {
            return $this->tables;
        }

        // Reading the columns and foreign keys of some seven hundred tables takes seconds: the result is kept per schema version, in the process and in the cache.
        $version = 'sandbox-tenant-tables:'.DB::table('migrations')->count().':'.(string) DB::table('migrations')->max('id');

        return $this->tables = self::$memo[$version] ??= Cache::remember($version, 86400, fn (): array => $this->read());
    }

    /**
     * @return list<array<string, mixed>>
     */
    private function read(): array
    {
        $byName = [];

        foreach (Schema::getTables() as $table) {
            $name = (string) $table['name'];

            if (TenantSchemaPolicy::isExcluded($name) || $name === 'tenants' || str_starts_with($name, 'sqlite_')) {
                continue;
            }

            $columns = [];

            foreach (Schema::getColumns($name) as $column) {
                $columns[(string) $column['name']] = [
                    'type' => strtolower((string) $column['type_name']),
                    'nullable' => (bool) $column['nullable'],
                    'auto_increment' => (bool) $column['auto_increment'],
                ];
            }

            if (! isset($columns['tenant_id'])) {
                continue;
            }

            $idType = $columns['id']['type'] ?? null;
            $integerId = $idType !== null && (bool) preg_match('/int|serial/', $idType);

            $foreignKeys = [];

            foreach (Schema::getForeignKeys($name) as $foreignKey) {
                $foreignKeys[] = ['columns' => $foreignKey['columns'], 'table' => (string) $foreignKey['foreign_table']];
            }

            $byName[$name] = [
                'name' => $name,
                'columns' => $columns,
                'has_uuid_id' => $idType !== null && ! $integerId,
                'has_integer_id' => $integerId,
                'foreign_keys' => $foreignKeys,
                'deferred' => [],
            ];
        }

        return $this->order($byName);
    }

    /**
     * @return array<string, array<string, mixed>> the tables by name
     */
    public function byName(): array
    {
        $byName = [];

        foreach ($this->tables() as $table) {
            $byName[$table['name']] = $table;
        }

        return $byName;
    }

    /**
     * Whether a table is left out of a clone (secrets, sessions, audit chains, the sandbox tables themselves).
     */
    public function isCloneExcluded(string $table): bool
    {
        foreach ((array) config('sandbox_demo.clone_excluded_table_patterns', []) as $pattern) {
            if (is_string($pattern) && preg_match($pattern, $table) === 1) {
                return true;
            }
        }

        return false;
    }

    /**
     * The tables a clone copies, dependency ordered. The foreign keys that point to a table outside the clone are listed as `nulled`, the ones that point
     * forward (cycles, self references) as `deferred`.
     *
     * @return list<array<string, mixed>>
     */
    public function cloneable(): array
    {
        $tables = array_values(array_filter($this->tables(), fn (array $table): bool => ! $this->isCloneExcluded($table['name'])));
        $included = array_flip(array_column($tables, 'name'));
        $all = $this->byName();
        $position = array_flip(array_column($tables, 'name'));

        foreach ($tables as $index => $table) {
            $deferred = [];
            $nulled = [];

            foreach ($table['foreign_keys'] as $foreignKey) {
                if (count($foreignKey['columns']) !== 1) {
                    continue;
                }

                $column = $foreignKey['columns'][0];
                $target = $foreignKey['table'];

                if (! isset($table['columns'][$column]) || $column === 'tenant_id') {
                    continue;
                }

                if (! isset($included[$target])) {
                    // A reference to a tenant table that is not cloned (a secret, a webhook): the copy keeps no link to it.
                    if (isset($all[$target]) && $table['columns'][$column]['nullable']) {
                        $nulled[] = $column;
                    }

                    continue;
                }

                $forward = $target === $table['name'] || $position[$target] > $index;

                if ($forward && $table['has_uuid_id'] && $table['columns'][$column]['nullable']) {
                    $deferred[] = $column;
                }
            }

            $tables[$index]['deferred'] = $deferred;
            $tables[$index]['nulled'] = $nulled;
        }

        return $tables;
    }

    /**
     * Topological order (Kahn); the tables left over by a cycle are appended in name order.
     *
     * @param  array<string, array<string, mixed>>  $byName
     * @return list<array<string, mixed>>
     */
    private function order(array $byName): array
    {
        $dependencies = [];
        $dependents = [];

        foreach ($byName as $name => $table) {
            $dependencies[$name] = [];

            foreach ($table['foreign_keys'] as $foreignKey) {
                if ($foreignKey['table'] !== $name && isset($byName[$foreignKey['table']])) {
                    $dependencies[$name][$foreignKey['table']] = true;
                    $dependents[$foreignKey['table']][$name] = true;
                }
            }
        }

        ksort($dependencies);
        $ready = array_keys(array_filter($dependencies, static fn (array $needs): bool => $needs === []));
        $ordered = [];

        while ($ready !== []) {
            $name = array_shift($ready);
            $ordered[] = $name;

            foreach (array_keys($dependents[$name] ?? []) as $dependent) {
                unset($dependencies[$dependent][$name]);

                if ($dependencies[$dependent] === [] && ! in_array($dependent, $ordered, true) && ! in_array($dependent, $ready, true)) {
                    $ready[] = $dependent;
                }
            }
        }

        $left = array_values(array_diff(array_keys($byName), $ordered));
        sort($left);

        return array_map(static fn (string $name): array => $byName[$name], [...$ordered, ...$left]);
    }
}

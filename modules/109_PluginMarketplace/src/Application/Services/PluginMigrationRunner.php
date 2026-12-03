<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Application\Services;

use Illuminate\Database\Schema\Blueprint;
use Illuminate\Database\Schema\ColumnDefinition;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Schema;
use Modules\PluginMarketplace\Domain\ValueObjects\SemVer;
use Modules\PluginMarketplace\Models\MarketplacePluginManifest;
use Modules\PluginMarketplace\Models\PluginAppliedMigration;

/**
 * Applies the declarative migrations of a plugin. A plugin never ships PHP migration code: it declares `create_table` and `add_column` operations (already
 * restricted by the manifest validator to the `plg_<hash>_*` tables, whitelisted column types, no drop) and this runner executes them with the schema
 * builder, so the SQL is the same on SQLite and PostgreSQL. The tables are shared by the companies and always carry a `tenant_id`; the ledger of applied
 * migrations is per company, and a migration already applied is never run twice (an upgrade runs only the newer ones).
 */
final class PluginMigrationRunner
{
    /**
     * @return list<string> the keys of the migrations applied now
     */
    public function apply(MarketplacePluginManifest $manifest, ?string $fromVersion = null): array
    {
        $applied = [];
        $migrations = $this->ordered((array) ($manifest->entry_points_json['migrations'] ?? []));

        foreach ($migrations as $migration) {
            $key = (string) $migration['key'];

            if ($fromVersion !== null && SemVer::parse((string) $migration['version'])->compare(SemVer::parse($fromVersion)) <= 0) {
                continue;
            }

            if (PluginAppliedMigration::query()->where('plugin_id', $manifest->plugin_id)->where('migration_key', $key)->exists()) {
                continue;
            }

            DB::transaction(function () use ($manifest, $migration, $key): void {
                foreach ((array) $migration['operations'] as $operation) {
                    $this->run((array) $operation);
                }

                PluginAppliedMigration::query()->create([
                    'plugin_id' => $manifest->plugin_id,
                    'migration_key' => $key,
                    'plugin_version' => (string) $migration['version'],
                    'applied_at' => now(),
                ]);
            });

            $applied[] = $key;
        }

        return $applied;
    }

    /**
     * @param  array<array-key, mixed>  $migrations
     * @return list<array<string, mixed>>
     */
    private function ordered(array $migrations): array
    {
        $valid = array_values(array_filter($migrations, static fn (mixed $m): bool => is_array($m) && isset($m['key'], $m['version'], $m['operations'])));
        usort($valid, static fn (array $a, array $b): int => SemVer::parse((string) $a['version'])->compare(SemVer::parse((string) $b['version'])));

        return $valid;
    }

    /**
     * @param  array<string, mixed>  $operation
     */
    private function run(array $operation): void
    {
        $table = (string) $operation['table'];

        if (($operation['op'] ?? null) === 'create_table') {
            if (Schema::hasTable($table)) {
                return;
            }

            Schema::create($table, function (Blueprint $blueprint) use ($operation): void {
                $blueprint->uuid('id')->primary();
                $blueprint->uuid('tenant_id')->nullable()->index();

                foreach ((array) $operation['columns'] as $column) {
                    $this->column($blueprint, (array) $column, false);
                }

                $blueprint->timestamps();
            });

            return;
        }

        $column = (array) $operation['column'];

        if (Schema::hasColumn($table, (string) $column['name'])) {
            return;
        }

        Schema::table($table, function (Blueprint $blueprint) use ($column): void {
            $this->column($blueprint, $column, true);
        });
    }

    /**
     * @param  array<string, mixed>  $column
     */
    private function column(Blueprint $blueprint, array $column, bool $forceNullable): void
    {
        $name = (string) $column['name'];

        /** @var ColumnDefinition $definition */
        $definition = match ((string) $column['type']) {
            'string' => $blueprint->string($name, max(1, min(255, (int) ($column['length'] ?? 255)))),
            'text' => $blueprint->text($name),
            'integer' => $blueprint->integer($name),
            'bigInteger' => $blueprint->bigInteger($name),
            'boolean' => $blueprint->boolean($name),
            'decimal' => $blueprint->decimal($name, max(1, min(18, (int) ($column['precision'] ?? 15))), max(0, min(8, (int) ($column['scale'] ?? 2)))),
            'date' => $blueprint->date($name),
            'dateTime' => $blueprint->dateTime($name),
            'json' => $blueprint->json($name),
            default => $blueprint->uuid($name),
        };

        if ($forceNullable || ($column['nullable'] ?? false) === true) {
            $definition->nullable();
        }

        if (($column['index'] ?? false) === true) {
            $definition->index();
        }
    }
}

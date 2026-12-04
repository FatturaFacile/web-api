<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Support\Facades\Schema;

/**
 * The portfolio tables were first created against `projects`, a table owned by the Projects module with a different
 * shape. The portfolio now keeps its own `portfolio_projects`; databases migrated before that change still hold the
 * dependent tables with foreign keys to `projects`, so those (empty, never usable) tables are rebuilt.
 */
return new class extends Migration
{
    private const DEPENDENT_TABLES = ['task_dependencies', 'wbs_nodes', 'project_baselines'];

    public function up(): void
    {
        if (! $this->pointsAtLegacyProjects()) {
            // Fresh installs already created everything against portfolio_projects.
            (require __DIR__.'/2026_12_01_100000_create_project_portfolio_tables.php')->createTables();

            return;
        }

        foreach (self::DEPENDENT_TABLES as $table) {
            Schema::dropIfExists($table);
        }

        (require __DIR__.'/2026_12_01_100000_create_project_portfolio_tables.php')->createTables();
    }

    public function down(): void
    {
        // The previous layout is not restored: it could not hold portfolio data.
    }

    private function pointsAtLegacyProjects(): bool
    {
        if (! Schema::hasTable('wbs_nodes')) {
            return false;
        }

        foreach (Schema::getForeignKeys('wbs_nodes') as $foreignKey) {
            if (($foreignKey['foreign_table'] ?? null) === 'projects') {
                return true;
            }
        }

        return false;
    }
};

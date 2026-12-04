<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Mod 078 gap-fill: project sector, working calendar and auto-schedule switch, plus assignee, cost center, deliverable
 * notes and billable-milestone data on WBS nodes.
 */
return new class extends Migration
{
    public function up(): void
    {
        Schema::table('projects', function (Blueprint $table): void {
            if (! Schema::hasColumn('projects', 'sector_type')) {
                $table->string('sector_type', 40)->default('general');
            }

            // Monday..Sunday flags, "1" working day; Monday to Friday by default.
            if (! Schema::hasColumn('projects', 'working_days_mask')) {
                $table->string('working_days_mask', 7)->default('1111100');
            }

            if (! Schema::hasColumn('projects', 'non_working_dates')) {
                $table->json('non_working_dates')->nullable();
            }

            if (! Schema::hasColumn('projects', 'auto_schedule')) {
                $table->boolean('auto_schedule')->default(true);
            }

            if (! Schema::hasColumn('projects', 'target_margin_percent')) {
                $table->decimal('target_margin_percent', 5, 2)->nullable();
            }
        });

        Schema::table('project_wbs_nodes', function (Blueprint $table): void {
            if (! Schema::hasColumn('project_wbs_nodes', 'assigned_user_id')) {
                $table->uuid('assigned_user_id')->nullable();
            }

            if (! Schema::hasColumn('project_wbs_nodes', 'cost_center_code')) {
                $table->string('cost_center_code', 50)->nullable();
            }

            if (! Schema::hasColumn('project_wbs_nodes', 'deliverable_notes')) {
                $table->text('deliverable_notes')->nullable();
            }

            if (! Schema::hasColumn('project_wbs_nodes', 'is_billable_milestone')) {
                $table->boolean('is_billable_milestone')->default(false);
            }

            if (! Schema::hasColumn('project_wbs_nodes', 'billing_amount')) {
                $table->decimal('billing_amount', 16, 2)->default(0);
            }

            if (! Schema::hasColumn('project_wbs_nodes', 'billing_percent')) {
                $table->decimal('billing_percent', 5, 2)->default(0);
            }
        });
    }

    public function down(): void
    {
        Schema::table('project_wbs_nodes', function (Blueprint $table): void {
            foreach (['billing_percent', 'billing_amount', 'is_billable_milestone', 'deliverable_notes', 'cost_center_code', 'assigned_user_id'] as $column) {
                if (Schema::hasColumn('project_wbs_nodes', $column)) {
                    $table->dropColumn($column);
                }
            }
        });

        Schema::table('projects', function (Blueprint $table): void {
            foreach (['target_margin_percent', 'auto_schedule', 'non_working_dates', 'working_days_mask', 'sector_type'] as $column) {
                if (Schema::hasColumn('projects', $column)) {
                    $table->dropColumn($column);
                }
            }
        });
    }
};

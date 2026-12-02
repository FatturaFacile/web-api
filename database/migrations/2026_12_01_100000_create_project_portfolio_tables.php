<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

return new class extends Migration
{
    public function up(): void
    {
        $this->createTables();
    }

    /**
     * Creates the portfolio tables (kept apart from `projects`, which belongs to the Projects module).
     */
    public function createTables(): void
    {
        if (! Schema::hasTable('portfolio_projects')) {
            Schema::create('portfolio_projects', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->uuid('tenant_id')->index();
                $table->uuid('legal_entity_id')->nullable()->index();
                $table->string('project_code', 50);
                $table->string('name', 255);
                $table->text('description')->nullable();
                $table->uuid('customer_id')->nullable()->index();
                $table->uuid('project_manager_id')->nullable()->index();
                $table->string('project_type', 40)->default('ClientBillable');
                $table->string('billing_model', 40)->default('TimeAndMaterials');
                $table->uuid('cost_center_id')->nullable()->index();
                $table->date('start_date')->nullable();
                $table->date('target_end_date')->nullable();
                $table->string('status', 40)->default('Planning');
                $table->string('cup_code', 30)->nullable();
                $table->string('cig_code', 30)->nullable();
                $table->string('contract_number', 64)->nullable();
                $table->string('convention_code', 64)->nullable();
                $table->string('pa_document_type', 40)->nullable();
                $table->boolean('is_template')->default(false);
                $table->string('template_name', 255)->nullable();
                $table->decimal('planned_hours', 12, 2)->default(0);
                $table->decimal('actual_hours', 12, 2)->default(0);
                $table->decimal('planned_cost', 14, 2)->default(0);
                $table->decimal('actual_cost', 14, 2)->default(0);
                $table->decimal('planned_revenue', 14, 2)->default(0);
                $table->decimal('percent_complete', 5, 2)->default(0);
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['tenant_id', 'project_code'], 'portfolio_projects_tenant_code_unique');
            });
        }

        if (! Schema::hasTable('wbs_nodes')) {
            Schema::create('wbs_nodes', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->uuid('tenant_id')->index();
                $table->uuid('project_id')->index();
                $table->uuid('parent_node_id')->nullable()->index();
                $table->string('wbs_code', 50);
                $table->integer('sort_order')->default(0);
                $table->string('title', 255);
                $table->text('description')->nullable();
                $table->string('assigned_role', 100)->nullable();
                $table->uuid('assignee_id')->nullable()->index();
                $table->string('node_type', 30)->default('WorkPackage');
                $table->integer('duration_days')->default(1);
                $table->decimal('planned_hours', 12, 2)->default(0);
                $table->decimal('actual_hours', 12, 2)->default(0);
                $table->decimal('planned_cost', 14, 2)->default(0);
                $table->decimal('actual_cost', 14, 2)->default(0);
                $table->decimal('planned_revenue', 14, 2)->default(0);
                $table->date('start_date')->nullable();
                $table->date('end_date')->nullable();
                $table->decimal('percent_complete', 5, 2)->default(0);
                $table->string('kanban_status', 30)->default('todo');
                $table->integer('early_start')->default(0);
                $table->integer('early_finish')->default(0);
                $table->integer('late_start')->default(0);
                $table->integer('late_finish')->default(0);
                $table->integer('total_float_days')->default(0);
                $table->integer('free_float_days')->default(0);
                $table->boolean('is_critical')->default(false);
                $table->timestamps();
                $table->softDeletes();

                $table->foreign('project_id')->references('id')->on('portfolio_projects')->cascadeOnDelete();
            });
        }

        if (! Schema::hasTable('task_dependencies')) {
            Schema::create('task_dependencies', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->uuid('tenant_id')->index();
                $table->uuid('project_id')->index();
                $table->uuid('predecessor_node_id')->index();
                $table->uuid('successor_node_id')->index();
                $table->string('dependency_type', 10)->default('FS');
                $table->integer('lag_days')->default(0);
                $table->timestamps();

                $table->foreign('project_id')->references('id')->on('portfolio_projects')->cascadeOnDelete();
                $table->foreign('predecessor_node_id')->references('id')->on('wbs_nodes')->cascadeOnDelete();
                $table->foreign('successor_node_id')->references('id')->on('wbs_nodes')->cascadeOnDelete();
                $table->unique(
                    ['tenant_id', 'project_id', 'predecessor_node_id', 'successor_node_id'],
                    'task_deps_unique_pair'
                );
            });
        }

        if (! Schema::hasTable('project_baselines')) {
            Schema::create('project_baselines', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->uuid('tenant_id')->index();
                $table->uuid('project_id')->index();
                $table->integer('baseline_number');
                $table->string('name', 255);
                $table->timestamp('captured_at');
                $table->uuid('captured_by')->nullable();
                $table->json('snapshot_json');
                $table->timestamps();

                $table->foreign('project_id')->references('id')->on('portfolio_projects')->cascadeOnDelete();
                $table->unique(['tenant_id', 'project_id', 'baseline_number'], 'project_baselines_unique_num');
            });
        }
    }

    public function down(): void
    {
        Schema::dropIfExists('project_baselines');
        Schema::dropIfExists('task_dependencies');
        Schema::dropIfExists('wbs_nodes');
        Schema::dropIfExists('portfolio_projects');
    }
};

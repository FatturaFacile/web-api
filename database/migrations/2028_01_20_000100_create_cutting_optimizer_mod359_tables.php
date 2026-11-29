<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Issue #605 (Mod 359) — 1D / 2D cutting stock and nesting optimizer: commercial stock profiles and sheets, optimization jobs with their
 * technological parameters and aggregate metrics, the demand items (pieces from production orders, quotes or manual entry), the WMS reusable
 * remnant lots (Reststücke) with defect zones and lineage, the generated cutting patterns and the exact placement of every piece.
 * Tenant isolation is the application level TenantScope (tenant_id on every row). Dialect-agnostic (SQLite and PostgreSQL): JSON is stored as
 * text json columns, no engine specific types.
 */
return new class extends Migration
{
    public function up(): void
    {
        if (! Schema::hasTable('mrp_cutting_stock_profiles')) {
            Schema::create('mrp_cutting_stock_profiles', function (Blueprint $table): void {
                $this->tenant($table);
                $table->string('code', 40);
                $table->string('name', 120);
                $table->string('kind', 10);
                $table->string('material', 60);
                $table->string('alloy', 60)->nullable();
                $table->decimal('thickness_mm', 10, 3)->default(0);
                $table->string('finish', 60)->nullable();
                $table->string('color', 60)->nullable();
                $table->decimal('length_mm', 12, 3);
                $table->decimal('width_mm', 12, 3)->default(0);
                $table->decimal('unit_cost', 14, 4)->default(0);
                $table->unsignedInteger('available_quantity')->nullable();
                $table->uuid('product_id')->nullable();
                $table->boolean('is_active')->default(true);
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['tenant_id', 'code'], 'cutprof_code_uq');
                $table->index(['tenant_id', 'material', 'thickness_mm'], 'cutprof_mat_idx');
            });
        }

        if (! Schema::hasTable('mrp_cutting_optimization_jobs')) {
            Schema::create('mrp_cutting_optimization_jobs', function (Blueprint $table): void {
                $this->tenant($table);
                $table->string('job_code', 40);
                $table->string('name', 160);
                $table->string('optimization_type', 20);
                $table->string('source_type', 20)->default('Standalone');
                $table->json('source_references')->nullable();
                $table->boolean('simulation')->default(false);
                $table->string('material', 60);
                $table->string('alloy', 60)->nullable();
                $table->decimal('thickness_mm', 10, 3)->default(0);
                $table->string('finish', 60)->nullable();
                $table->string('color', 60)->nullable();
                $table->decimal('blade_kerf_mm', 8, 3)->default(3);
                $table->decimal('head_trim_mm', 8, 3)->default(0);
                $table->decimal('tail_trim_mm', 8, 3)->default(0);
                $table->decimal('clamp_grip_mm', 8, 3)->default(0);
                $table->decimal('part_spacing_mm', 8, 3)->default(0);
                $table->decimal('min_reusable_remnant_length_mm', 10, 3)->default(800);
                $table->decimal('min_reusable_remnant_width_mm', 10, 3)->default(400);
                $table->decimal('min_reusable_remnant_height_mm', 10, 3)->default(0);
                $table->boolean('remnant_priority_enabled')->default(true);
                $table->boolean('allow_90_deg_rotation')->default(true);
                $table->boolean('enforce_grain_direction')->default(false);
                $table->string('status', 24)->default('Draft');
                $table->unsignedInteger('total_stock_used')->default(0);
                $table->unsignedInteger('existing_remnants_used')->default(0);
                $table->decimal('yield_percent', 7, 3)->default(0);
                $table->decimal('scrap_percent', 7, 3)->default(0);
                $table->decimal('reusable_remnant_percent', 7, 3)->default(0);
                $table->decimal('estimated_material_cost', 14, 4)->default(0);
                $table->decimal('baseline_material_cost', 14, 4)->default(0);
                $table->unsignedInteger('unplaced_pieces')->default(0);
                $table->timestamp('solved_at')->nullable();
                $table->timestamp('executed_at')->nullable();
                $table->uuid('created_by')->nullable();
                $table->text('notes')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['tenant_id', 'job_code'], 'cutjob_code_uq');
                $table->index(['tenant_id', 'status', 'optimization_type'], 'cutjob_status_idx');
            });
        }

        if (! Schema::hasTable('mrp_cutting_demand_items')) {
            Schema::create('mrp_cutting_demand_items', function (Blueprint $table): void {
                $this->tenant($table);
                $table->foreignUuid('job_id')->constrained('mrp_cutting_optimization_jobs')->cascadeOnDelete();
                $table->string('source_type', 20)->default('Standalone');
                $table->uuid('source_id')->nullable();
                $table->string('source_reference', 80)->nullable();
                $table->string('label', 120)->nullable();
                $table->unsignedInteger('quantity');
                $table->unsignedInteger('allocated_quantity')->default(0);
                $table->decimal('length_mm', 12, 3);
                $table->decimal('width_mm', 12, 3)->default(0);
                $table->decimal('thickness_mm', 10, 3)->default(0);
                $table->json('contour_json')->nullable();
                $table->decimal('left_angle_deg', 6, 2)->default(90);
                $table->decimal('right_angle_deg', 6, 2)->default(90);
                $table->string('grain_direction', 12)->default('None');
                $table->string('assembly_position', 80)->nullable();
                $table->string('customer_reference', 120)->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'job_id'], 'cutdem_job_idx');
            });
        }

        if (! Schema::hasTable('wms_reusable_remnant_lots')) {
            Schema::create('wms_reusable_remnant_lots', function (Blueprint $table): void {
                $this->tenant($table);
                $table->string('barcode', 60);
                $table->string('kind', 10);
                $table->uuid('stock_profile_id')->nullable();
                $table->string('sku', 60)->nullable();
                $table->string('material', 60);
                $table->string('alloy', 60)->nullable();
                $table->decimal('length_mm', 12, 3);
                $table->decimal('width_mm', 12, 3)->default(0);
                $table->decimal('thickness_mm', 10, 3)->default(0);
                $table->string('finish', 60)->nullable();
                $table->string('color', 60)->nullable();
                $table->json('defect_zones')->nullable();
                $table->string('location', 80)->nullable();
                $table->uuid('warehouse_id')->nullable();
                $table->decimal('unit_cost', 14, 4)->default(0);
                $table->string('status', 12)->default('Available');
                $table->uuid('parent_pattern_id')->nullable();
                $table->uuid('reserved_job_id')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['tenant_id', 'barcode'], 'wmsrem_barcode_uq');
                $table->index(['tenant_id', 'status', 'material', 'thickness_mm'], 'wmsrem_match_idx');
            });
        }

        if (! Schema::hasTable('mrp_cutting_patterns')) {
            Schema::create('mrp_cutting_patterns', function (Blueprint $table): void {
                $this->tenant($table);
                $table->foreignUuid('job_id')->constrained('mrp_cutting_optimization_jobs')->cascadeOnDelete();
                $table->unsignedInteger('sequence');
                $table->string('stock_source', 10);
                $table->uuid('stock_profile_id')->nullable();
                $table->uuid('remnant_lot_id')->nullable();
                $table->decimal('stock_length_mm', 12, 3);
                $table->decimal('stock_width_mm', 12, 3)->default(0);
                $table->decimal('stock_thickness_mm', 10, 3)->default(0);
                $table->decimal('stock_unit_cost', 14, 4)->default(0);
                $table->json('cut_sequence')->nullable();
                $table->json('leftover_zones')->nullable();
                $table->json('created_remnant_specs')->nullable();
                $table->json('defect_zones')->nullable();
                $table->decimal('yield_percent', 7, 3)->default(0);
                $table->decimal('scrap_percent', 7, 3)->default(0);
                $table->decimal('reusable_remnant_percent', 7, 3)->default(0);
                $table->string('execution_status', 12)->default('Pending');
                $table->timestamp('executed_at')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'job_id', 'sequence'], 'cutpat_job_idx');
            });
        }

        if (! Schema::hasTable('mrp_cutting_pattern_placements')) {
            Schema::create('mrp_cutting_pattern_placements', function (Blueprint $table): void {
                $this->tenant($table);
                $table->foreignUuid('pattern_id')->constrained('mrp_cutting_patterns')->cascadeOnDelete();
                $table->foreignUuid('demand_item_id')->constrained('mrp_cutting_demand_items')->cascadeOnDelete();
                $table->unsignedInteger('piece_index');
                $table->decimal('x_mm', 12, 3)->default(0);
                $table->decimal('y_mm', 12, 3)->default(0);
                $table->decimal('width_mm', 12, 3)->default(0);
                $table->decimal('height_mm', 12, 3)->default(0);
                $table->decimal('length_mm', 12, 3)->default(0);
                $table->decimal('rotation_deg', 6, 2)->default(0);
                $table->decimal('left_angle_deg', 6, 2)->default(90);
                $table->decimal('right_angle_deg', 6, 2)->default(90);
                $table->unsignedInteger('step_sequence')->default(1);
                $table->unsignedSmallInteger('guillotine_stage')->default(1);
                $table->json('outline_json')->nullable();
                $table->boolean('cut_confirmed')->default(false);
                $table->timestamp('cut_confirmed_at')->nullable();
                $table->timestamp('label_ready_at')->nullable();
                $table->timestamp('label_printed_at')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'pattern_id', 'step_sequence'], 'cutpl_step_idx');
            });
        }
    }

    public function down(): void
    {
        foreach ([
            'mrp_cutting_pattern_placements', 'mrp_cutting_patterns', 'wms_reusable_remnant_lots', 'mrp_cutting_demand_items',
            'mrp_cutting_optimization_jobs', 'mrp_cutting_stock_profiles',
        ] as $table) {
            Schema::dropIfExists($table);
        }
    }

    private function tenant(Blueprint $table): void
    {
        $table->uuid('id')->primary();
        $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
    }
};

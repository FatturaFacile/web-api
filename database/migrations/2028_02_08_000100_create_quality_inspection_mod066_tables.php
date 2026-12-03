<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Issue #200 (Mod 066) — quality control plans, inspection executions with measurements, non-conformance reports (NCR) with disposition and cost of poor
 * quality, 8D / CAPA investigations and certificates of analysis (EN 10204). Products, lots, locations, suppliers, customers and users are referenced by id
 * only (no cross-module foreign keys); tenant isolation is the application level TenantScope (nullable tenant_id on every row). JSON columns instead of
 * JSONB and no engine specific SQL (SQLite and PostgreSQL).
 */
return new class extends Migration
{
    public function up(): void
    {
        $this->controlPlans();
        $this->inspections();
        $this->ncrs();
        $this->eightD();
        $this->certificates();
    }

    public function down(): void
    {
        foreach ([
            'qi_certificates', 'qi_eight_d_actions', 'qi_eight_d_ncr', 'qi_eight_d_investigations', 'qi_ncrs', 'qi_inspection_measurements',
            'qi_inspections', 'qi_check_parameters', 'qi_control_plans',
        ] as $table) {
            Schema::dropIfExists($table);
        }
    }

    private function base(Blueprint $table): void
    {
        $table->uuid('id')->primary();
        $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
    }

    private function controlPlans(): void
    {
        if (! Schema::hasTable('qi_control_plans')) {
            Schema::create('qi_control_plans', function (Blueprint $table): void {
                $this->base($table);
                $table->string('code', 40);
                $table->string('name', 190);
                $table->unsignedInteger('version')->default(1);
                $table->uuid('product_id')->nullable();
                $table->uuid('product_category_id')->nullable();
                $table->string('trigger_stage', 40);
                $table->string('sampling_method', 30);
                $table->unsignedInteger('sampling_every_n')->nullable();
                $table->decimal('aql', 6, 3)->nullable();
                $table->string('inspection_level', 3)->default('II');
                $table->boolean('is_active')->default(true);
                $table->boolean('is_mandatory')->default(true);
                $table->text('instructions')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['tenant_id', 'code', 'version']);
                $table->index(['tenant_id', 'trigger_stage', 'is_active']);
                $table->index(['tenant_id', 'product_id']);
                $table->index(['tenant_id', 'product_category_id']);
            });
        }

        if (! Schema::hasTable('qi_check_parameters')) {
            Schema::create('qi_check_parameters', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('control_plan_id')->constrained('qi_control_plans')->cascadeOnDelete();
                $table->unsignedSmallInteger('sequence')->default(1);
                $table->string('name', 190);
                $table->string('check_type', 30);
                $table->decimal('nominal_value', 16, 5)->nullable();
                $table->decimal('lower_limit', 16, 5)->nullable();
                $table->decimal('upper_limit', 16, 5)->nullable();
                $table->string('unit', 20)->nullable();
                $table->boolean('is_critical')->default(false);
                $table->string('instrument_type', 80)->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'control_plan_id', 'sequence']);
            });
        }
    }

    private function inspections(): void
    {
        if (! Schema::hasTable('qi_inspections')) {
            Schema::create('qi_inspections', function (Blueprint $table): void {
                $this->base($table);
                $table->string('number', 30);
                $table->foreignUuid('control_plan_id')->constrained('qi_control_plans')->cascadeOnDelete();
                $table->unsignedInteger('plan_version');
                $table->string('trigger_stage', 40);
                $table->string('source_type', 60)->nullable();
                $table->uuid('source_id')->nullable();
                $table->string('source_reference', 120)->nullable();
                $table->uuid('product_id')->nullable();
                $table->uuid('lot_id')->nullable();
                $table->string('lot_code', 80)->nullable();
                $table->string('serial_number', 80)->nullable();
                $table->uuid('supplier_id')->nullable();
                $table->uuid('customer_id')->nullable();
                $table->uuid('inspector_id')->nullable();
                $table->decimal('lot_quantity', 16, 4)->default(0);
                $table->unsignedInteger('sample_size')->default(1);
                $table->unsignedInteger('accept_number')->nullable();
                $table->unsignedInteger('reject_number')->nullable();
                $table->timestamp('inspected_at')->nullable();
                $table->string('status', 20)->default('pending');
                $table->string('result', 30)->default('pending');
                $table->text('concession_notes')->nullable();
                $table->uuid('conceded_by')->nullable();
                $table->boolean('blocks_release')->default(true);
                $table->uuid('ncr_id')->nullable();
                $table->timestamp('completed_at')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['tenant_id', 'number']);
                $table->index(['tenant_id', 'status', 'trigger_stage']);
                $table->index(['tenant_id', 'source_type', 'source_id']);
                $table->index(['tenant_id', 'lot_id']);
                $table->index(['tenant_id', 'product_id', 'inspected_at']);
            });
        }

        if (! Schema::hasTable('qi_inspection_measurements')) {
            Schema::create('qi_inspection_measurements', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('inspection_id')->constrained('qi_inspections')->cascadeOnDelete();
                $table->foreignUuid('parameter_id')->constrained('qi_check_parameters')->cascadeOnDelete();
                $table->unsignedInteger('sample_index')->default(1);
                $table->decimal('measured_value', 16, 5)->nullable();
                $table->boolean('passed')->nullable();
                $table->string('note', 500)->nullable();
                $table->string('attachment_path', 500)->nullable();
                $table->string('attachment_name', 190)->nullable();
                $table->string('attachment_mime', 120)->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'inspection_id', 'parameter_id']);
                $table->index(['tenant_id', 'parameter_id', 'created_at']);
            });
        }
    }

    private function ncrs(): void
    {
        if (Schema::hasTable('qi_ncrs')) {
            return;
        }

        Schema::create('qi_ncrs', function (Blueprint $table): void {
            $this->base($table);
            $table->string('number', 30);
            $table->string('title', 190);
            $table->text('description')->nullable();
            $table->string('source_type', 30);
            $table->string('severity', 20);
            $table->string('status', 20)->default('open');
            $table->string('disposition', 30)->default('pending');
            $table->text('disposition_notes')->nullable();
            $table->timestamp('dispositioned_at')->nullable();
            $table->uuid('dispositioned_by')->nullable();
            $table->uuid('inspection_id')->nullable();
            $table->uuid('product_id')->nullable();
            $table->uuid('lot_id')->nullable();
            $table->string('lot_code', 80)->nullable();
            $table->string('serial_number', 80)->nullable();
            $table->uuid('supplier_id')->nullable();
            $table->uuid('customer_id')->nullable();
            $table->decimal('quantity', 16, 4)->default(0);
            $table->string('unit', 20)->nullable();
            $table->uuid('origin_location_id')->nullable();
            $table->uuid('quarantine_location_id')->nullable();
            $table->boolean('is_quarantined')->default(false);
            $table->boolean('concession_granted')->default(false);
            $table->string('currency', 3)->default('CHF');
            $table->decimal('unit_cost', 16, 4)->default(0);
            $table->decimal('scrap_cost', 16, 2)->default(0);
            $table->decimal('rework_labor_cost', 16, 2)->default(0);
            $table->decimal('rework_material_cost', 16, 2)->default(0);
            $table->decimal('admin_cost', 16, 2)->default(0);
            $table->decimal('return_cost', 16, 2)->default(0);
            $table->decimal('total_copq', 16, 2)->default(0);
            $table->uuid('rework_order_id')->nullable();
            $table->uuid('scrap_writeoff_id')->nullable();
            $table->uuid('supplier_return_id')->nullable();
            $table->json('linked_documents')->nullable();
            $table->uuid('opened_by')->nullable();
            $table->timestamp('opened_at')->nullable();
            $table->timestamp('closed_at')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'number']);
            $table->index(['tenant_id', 'status', 'severity']);
            $table->index(['tenant_id', 'source_type']);
            $table->index(['tenant_id', 'disposition']);
            $table->index(['tenant_id', 'product_id']);
            $table->index(['tenant_id', 'supplier_id']);
            $table->index(['tenant_id', 'lot_id']);
            $table->index(['tenant_id', 'opened_at']);
        });
    }

    private function eightD(): void
    {
        if (! Schema::hasTable('qi_eight_d_investigations')) {
            Schema::create('qi_eight_d_investigations', function (Blueprint $table): void {
                $this->base($table);
                $table->string('number', 30);
                $table->string('title', 190);
                $table->string('status', 20)->default('open');
                $table->string('current_discipline', 3)->default('d1');
                $table->uuid('lead_owner_id')->nullable();
                $table->json('team_member_ids')->nullable();
                $table->json('problem_description')->nullable();
                $table->json('five_whys')->nullable();
                $table->json('ishikawa')->nullable();
                $table->text('root_cause_summary')->nullable();
                $table->text('implementation_notes')->nullable();
                $table->text('validation_notes')->nullable();
                $table->text('systemic_notes')->nullable();
                $table->date('effectiveness_check_date')->nullable();
                $table->string('verification_outcome', 20)->default('pending');
                $table->text('verification_notes')->nullable();
                $table->uuid('signed_off_by')->nullable();
                $table->timestamp('signed_off_at')->nullable();
                $table->timestamp('closed_at')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['tenant_id', 'number']);
                $table->index(['tenant_id', 'status', 'current_discipline']);
                $table->index(['tenant_id', 'effectiveness_check_date']);
            });
        }

        if (! Schema::hasTable('qi_eight_d_ncr')) {
            Schema::create('qi_eight_d_ncr', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->foreignUuid('eight_d_id')->constrained('qi_eight_d_investigations')->cascadeOnDelete();
                $table->foreignUuid('ncr_id')->constrained('qi_ncrs')->cascadeOnDelete();
                $table->timestamps();

                $table->unique(['eight_d_id', 'ncr_id']);
                $table->index(['tenant_id', 'ncr_id']);
            });
        }

        if (! Schema::hasTable('qi_eight_d_actions')) {
            Schema::create('qi_eight_d_actions', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('eight_d_id')->constrained('qi_eight_d_investigations')->cascadeOnDelete();
                $table->string('kind', 20);
                $table->string('description', 1000);
                $table->uuid('assignee_id')->nullable();
                $table->date('due_date')->nullable();
                $table->string('status', 20)->default('open');
                $table->timestamp('completed_at')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'eight_d_id', 'kind']);
                $table->index(['tenant_id', 'status', 'due_date']);
            });
        }
    }

    private function certificates(): void
    {
        if (Schema::hasTable('qi_certificates')) {
            return;
        }

        Schema::create('qi_certificates', function (Blueprint $table): void {
            $this->base($table);
            $table->string('number', 30);
            $table->foreignUuid('inspection_id')->constrained('qi_inspections')->cascadeOnDelete();
            $table->string('certificate_type', 5)->default('3.1');
            $table->string('locale', 5);
            $table->string('file_path', 500);
            $table->unsignedBigInteger('file_size')->default(0);
            $table->uuid('delivery_note_id')->nullable();
            $table->uuid('generated_by')->nullable();
            $table->timestamp('generated_at')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'number']);
            $table->index(['tenant_id', 'inspection_id']);
            $table->index(['tenant_id', 'delivery_note_id']);
        });
    }
};

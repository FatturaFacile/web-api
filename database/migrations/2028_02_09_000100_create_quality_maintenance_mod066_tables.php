<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Integrated QMS + CMMS (Mod 066, issue #199): inspection plans and inspections, NCR details, 8D reports, plant asset profiles, maintenance plan
 * extensions, condition monitoring and maintenance work order details. Every table keeps a nullable tenant_id with a leading tenant index; measures use
 * decimal(18,6), costs decimal(14,2). JSON columns are plain JSON (portable between SQLite and PostgreSQL).
 */
return new class extends Migration
{
    public function up(): void
    {
        $this->inspectionTables();
        $this->nonconformityAndEightDTables();
        $this->plantTables();
        $this->conditionTables();
        $this->workOrderTables();
    }

    public function down(): void
    {
        foreach ([
            'qmc_work_order_technicians', 'qmc_work_order_tasks', 'qmc_work_order_details', 'qmc_condition_readings', 'qmc_condition_rules', 'qmc_plan_extensions',
            'qmc_plant_asset_profiles', 'qmc_eight_d_ncr', 'qmc_eight_d_actions', 'qmc_eight_d_reports', 'qmc_ncr_details', 'qmc_inspection_results', 'qmc_inspections',
            'qmc_inspection_plan_items', 'qmc_inspection_plans',
        ] as $table) {
            Schema::dropIfExists($table);
        }
    }

    private function inspectionTables(): void
    {
        if (! Schema::hasTable('qmc_inspection_plans')) {
            Schema::create('qmc_inspection_plans', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->string('code', 60);
                $table->string('name', 200);
                $table->unsignedInteger('revision')->default(1);
                $table->string('status', 20)->default('draft'); // draft, active, obsolete
                $table->string('scope', 20); // incoming, in_process, final, periodic
                $table->uuid('item_id')->nullable();
                $table->string('item_category', 120)->nullable();
                $table->uuid('production_order_id')->nullable();
                $table->string('production_order_reference', 80)->nullable();
                $table->json('standards')->nullable();
                $table->string('sampling_method', 10)->default('full'); // full, fixed, aql
                $table->string('aql_level', 20)->nullable();
                $table->unsignedInteger('sample_size')->nullable();
                $table->text('description')->nullable();
                $table->boolean('is_active')->default(true);
                $table->uuid('previous_revision_id')->nullable();
                $table->uuid('created_by')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['tenant_id', 'code', 'revision'], 'qmc_ip_code_rev_uq');
                $table->index(['tenant_id', 'status', 'scope'], 'qmc_ip_status_idx');
                $table->index(['tenant_id', 'item_id'], 'qmc_ip_item_idx');
            });
        }

        if (! Schema::hasTable('qmc_inspection_plan_items')) {
            Schema::create('qmc_inspection_plan_items', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->foreignUuid('plan_id')->constrained('qmc_inspection_plans')->cascadeOnDelete();
                $table->string('characteristic_code', 60);
                $table->string('name', 200);
                $table->string('inspection_type', 20); // quantitative, qualitative, attribute
                $table->string('unit', 20)->nullable();
                $table->decimal('nominal', 18, 6)->nullable();
                $table->decimal('lsl', 18, 6)->nullable();
                $table->decimal('usl', 18, 6)->nullable();
                $table->decimal('warning_margin_pct', 5, 2)->default(10);
                $table->string('severity', 10)->default('minor'); // minor, major, critical
                $table->string('instrument_type', 80)->nullable();
                $table->boolean('is_mandatory')->default(true);
                $table->unsignedInteger('sort_order')->default(0);
                $table->unsignedInteger('max_defects')->nullable();
                $table->text('notes')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['plan_id', 'characteristic_code'], 'qmc_ipi_plan_char_uq');
                $table->index(['tenant_id', 'plan_id'], 'qmc_ipi_plan_idx');
            });
        }

        if (! Schema::hasTable('qmc_inspections')) {
            Schema::create('qmc_inspections', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->string('number', 40);
                $table->foreignUuid('plan_id')->constrained('qmc_inspection_plans')->restrictOnDelete();
                $table->unsignedInteger('plan_revision')->default(1);
                $table->string('type', 20); // incoming, in_process, final, periodic
                $table->string('status', 30)->default('pending'); // pending, in_progress, passed, conditionally_approved, rejected
                $table->string('computed_status', 30)->nullable();
                $table->string('lot_number', 80)->nullable();
                $table->string('serial_number', 80)->nullable();
                $table->string('reference_type', 30)->nullable(); // supplier, customer, production_order, purchase_receipt, other
                $table->string('reference_id', 64)->nullable();
                $table->string('reference_label', 200)->nullable();
                $table->uuid('inspector_id')->nullable();
                $table->uuid('instrument_id')->nullable();
                $table->timestamp('inspected_at')->nullable();
                $table->decimal('quantity_inspected', 18, 6)->nullable();
                $table->decimal('quantity_rejected', 18, 6)->default(0);
                $table->text('disposition_notes')->nullable();
                $table->uuid('overridden_by')->nullable();
                $table->boolean('auto_ncr')->default(true);
                $table->uuid('ncr_id')->nullable();
                $table->timestamp('completed_at')->nullable();
                $table->uuid('completed_by')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['tenant_id', 'number'], 'qmc_insp_number_uq');
                $table->index(['tenant_id', 'status', 'type'], 'qmc_insp_status_idx');
                $table->index(['tenant_id', 'plan_id'], 'qmc_insp_plan_idx');
                $table->index(['tenant_id', 'lot_number'], 'qmc_insp_lot_idx');
            });
        }

        if (! Schema::hasTable('qmc_inspection_results')) {
            Schema::create('qmc_inspection_results', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->foreignUuid('inspection_id')->constrained('qmc_inspections')->cascadeOnDelete();
                $table->uuid('plan_item_id')->nullable();
                $table->string('characteristic_code', 60);
                $table->string('name', 200);
                $table->string('inspection_type', 20);
                $table->string('unit', 20)->nullable();
                $table->decimal('nominal', 18, 6)->nullable();
                $table->decimal('lsl', 18, 6)->nullable();
                $table->decimal('usl', 18, 6)->nullable();
                $table->decimal('warning_margin_pct', 5, 2)->default(10);
                $table->string('severity', 10)->default('minor');
                $table->boolean('is_mandatory')->default(true);
                $table->unsignedInteger('max_defects')->nullable();
                $table->unsignedInteger('sort_order')->default(0);
                $table->decimal('measured_value', 18, 6)->nullable();
                $table->unsignedInteger('defect_count')->nullable();
                $table->string('qualitative_result', 10)->nullable(); // pass, fail
                $table->string('outcome', 24)->nullable(); // pass, warning_near_limit, fail
                $table->uuid('instrument_id')->nullable();
                $table->timestamp('measured_at')->nullable();
                $table->text('notes')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['inspection_id', 'characteristic_code'], 'qmc_ir_insp_char_uq');
                $table->index(['tenant_id', 'inspection_id'], 'qmc_ir_insp_idx');
                $table->index(['tenant_id', 'outcome'], 'qmc_ir_outcome_idx');
            });
        }
    }

    private function nonconformityAndEightDTables(): void
    {
        if (! Schema::hasTable('qmc_ncr_details')) {
            Schema::create('qmc_ncr_details', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->foreignUuid('ncr_id')->constrained('qms_nonconformities')->cascadeOnDelete();
                $table->uuid('product_id')->nullable();
                $table->string('lot_number', 80)->nullable();
                $table->decimal('quantity_affected', 18, 6)->default(0);
                $table->decimal('quantity_defective', 18, 6)->default(0);
                $table->string('defect_code', 60)->nullable();
                $table->string('containment_disposition', 30)->nullable(); // quarantine, rework, scrap, use_as_is, return_to_supplier
                $table->timestamp('containment_applied_at')->nullable();
                $table->decimal('estimated_cost', 14, 2)->default(0);
                $table->decimal('actual_cost', 14, 2)->default(0);
                $table->date('due_date')->nullable();
                $table->string('extended_status', 24)->default('open'); // draft, open, under_investigation, containment_applied, capa_in_progress, verification, closed, cancelled
                $table->uuid('inspection_id')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->unique('ncr_id', 'qmc_ncrd_ncr_uq');
                $table->index(['tenant_id', 'extended_status'], 'qmc_ncrd_status_idx');
                $table->index(['tenant_id', 'product_id'], 'qmc_ncrd_product_idx');
                $table->index(['tenant_id', 'due_date'], 'qmc_ncrd_due_idx');
            });
        }

        if (! Schema::hasTable('qmc_eight_d_reports')) {
            Schema::create('qmc_eight_d_reports', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->string('number', 40);
                $table->string('title', 250);
                $table->string('origin', 20)->default('ncr'); // ncr, audit, compliance, other
                $table->string('kind', 20)->default('corrective'); // corrective, preventive, both
                $table->unsignedTinyInteger('current_discipline')->default(1);
                $table->string('status', 20)->default('open'); // open, in_progress, completed, verified, cancelled
                $table->uuid('leader_id')->nullable();
                $table->date('target_date')->nullable();
                $table->json('d1_team')->nullable();
                $table->json('d2_problem')->nullable();
                $table->json('d3_containment')->nullable();
                $table->json('d4_root_cause')->nullable();
                $table->text('d5_notes')->nullable();
                $table->text('d6_notes')->nullable();
                $table->json('d7_prevention')->nullable();
                $table->json('d8_closure')->nullable();
                $table->timestamp('effectiveness_verified_at')->nullable();
                $table->string('effectiveness_result', 20)->nullable(); // effective, not_effective
                $table->text('effectiveness_notes')->nullable();
                $table->uuid('opened_by')->nullable();
                $table->timestamp('closed_at')->nullable();
                $table->timestamp('cancelled_at')->nullable();
                $table->text('cancel_reason')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['tenant_id', 'number'], 'qmc_8d_number_uq');
                $table->index(['tenant_id', 'status'], 'qmc_8d_status_idx');
                $table->index(['tenant_id', 'target_date'], 'qmc_8d_target_idx');
                $table->index(['tenant_id', 'leader_id'], 'qmc_8d_leader_idx');
            });
        }

        if (! Schema::hasTable('qmc_eight_d_actions')) {
            Schema::create('qmc_eight_d_actions', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->foreignUuid('eight_d_id')->constrained('qmc_eight_d_reports')->cascadeOnDelete();
                $table->unsignedTinyInteger('discipline'); // 3, 5, 6, 7
                $table->string('type', 20); // corrective, preventive, containment
                $table->string('title', 250);
                $table->text('description')->nullable();
                $table->uuid('assignee_id')->nullable();
                $table->date('target_date')->nullable();
                $table->timestamp('completed_at')->nullable();
                $table->uuid('evidence_document_id')->nullable();
                $table->text('evidence_notes')->nullable();
                $table->string('status', 20)->default('open'); // open, in_progress, done, cancelled
                $table->uuid('capa_action_id')->nullable();
                $table->uuid('created_by')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'eight_d_id'], 'qmc_8da_report_idx');
                $table->index(['tenant_id', 'status', 'target_date'], 'qmc_8da_status_idx');
                $table->index(['tenant_id', 'capa_action_id'], 'qmc_8da_capa_idx');
            });
        }

        if (! Schema::hasTable('qmc_eight_d_ncr')) {
            Schema::create('qmc_eight_d_ncr', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->foreignUuid('eight_d_id')->constrained('qmc_eight_d_reports')->cascadeOnDelete();
                $table->foreignUuid('ncr_id')->constrained('qms_nonconformities')->cascadeOnDelete();
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['eight_d_id', 'ncr_id'], 'qmc_8dn_pair_uq');
                $table->index(['tenant_id', 'ncr_id'], 'qmc_8dn_ncr_idx');
            });
        }
    }

    private function plantTables(): void
    {
        if (! Schema::hasTable('qmc_plant_asset_profiles')) {
            Schema::create('qmc_plant_asset_profiles', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->foreignUuid('asset_id')->constrained('eam_fixed_assets')->cascadeOnDelete();
                $table->string('criticality', 10)->default('medium'); // low, medium, high, critical
                $table->string('operational_status', 20)->default('operational'); // operational, degraded, under_maintenance, breakdown, decommissioned
                $table->string('node_type', 20)->default('machine'); // site, line, machine, sub_assembly
                $table->string('manufacturer', 160)->nullable();
                $table->string('model', 160)->nullable();
                $table->decimal('operating_hours', 14, 2)->default(0);
                $table->unsignedBigInteger('cycle_count')->default(0);
                $table->string('hours_meter_code', 40)->default('hours');
                $table->json('spare_parts')->nullable();
                $table->json('technical_specs')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->unique('asset_id', 'qmc_pap_asset_uq');
                $table->index(['tenant_id', 'criticality'], 'qmc_pap_crit_idx');
                $table->index(['tenant_id', 'operational_status'], 'qmc_pap_status_idx');
            });
        }

        if (! Schema::hasTable('qmc_plan_extensions')) {
            Schema::create('qmc_plan_extensions', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->foreignUuid('plan_id')->constrained('eam_maintenance_plans')->cascadeOnDelete();
                $table->string('recurrence_unit', 12)->default('monthly'); // daily, weekly, monthly, quarterly, yearly, custom
                $table->unsignedInteger('recurrence_interval')->default(1);
                $table->text('safety_instructions')->nullable();
                $table->boolean('loto_required')->default(false);
                $table->json('required_skills')->nullable();
                $table->string('strategy', 12)->default('preventive'); // preventive, predictive
                $table->timestamps();
                $table->softDeletes();

                $table->unique('plan_id', 'qmc_pe_plan_uq');
                $table->index(['tenant_id', 'strategy'], 'qmc_pe_strategy_idx');
            });
        }
    }

    private function conditionTables(): void
    {
        if (! Schema::hasTable('qmc_condition_rules')) {
            Schema::create('qmc_condition_rules', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->foreignUuid('asset_id')->constrained('eam_fixed_assets')->cascadeOnDelete();
                $table->string('name', 200);
                $table->string('parameter_code', 60);
                $table->string('unit', 20)->nullable();
                $table->string('direction', 10); // above, below
                $table->decimal('warning_threshold', 18, 6);
                $table->decimal('critical_threshold', 18, 6);
                $table->uuid('plan_id')->nullable();
                $table->boolean('auto_work_order')->default(false);
                $table->unsignedInteger('cooldown_hours')->default(24);
                $table->boolean('is_active')->default(true);
                $table->timestamp('last_triggered_at')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'asset_id'], 'qmc_cr_asset_idx');
                $table->index(['tenant_id', 'is_active'], 'qmc_cr_active_idx');
            });
        }

        if (! Schema::hasTable('qmc_condition_readings')) {
            Schema::create('qmc_condition_readings', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->foreignUuid('asset_id')->constrained('eam_fixed_assets')->cascadeOnDelete();
                $table->foreignUuid('rule_id')->constrained('qmc_condition_rules')->cascadeOnDelete();
                $table->decimal('value', 18, 6);
                $table->timestamp('read_at');
                $table->string('status', 10)->default('normal'); // normal, warning, critical
                $table->uuid('work_order_id')->nullable();
                $table->string('source', 30)->default('manual');
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'asset_id', 'read_at'], 'qmc_crd_asset_idx');
                $table->index(['tenant_id', 'rule_id', 'read_at'], 'qmc_crd_rule_idx');
                $table->index(['tenant_id', 'status'], 'qmc_crd_status_idx');
            });
        }
    }

    private function workOrderTables(): void
    {
        if (! Schema::hasTable('qmc_work_order_details')) {
            Schema::create('qmc_work_order_details', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->foreignUuid('work_order_id')->constrained('eam_maintenance_work_orders')->cascadeOnDelete();
                $table->string('title', 200)->nullable();
                $table->string('kind', 20)->default('corrective'); // preventive, predictive, corrective, breakdown, calibration, safety_compliance
                $table->string('extended_status', 20)->default('scheduled'); // draft, scheduled, in_progress, waiting_parts, completed, verified, cancelled
                $table->string('failure_code', 60)->nullable();
                $table->text('symptom')->nullable();
                $table->text('cause')->nullable();
                $table->text('remedy')->nullable();
                $table->uuid('ncr_id')->nullable();
                $table->uuid('condition_rule_id')->nullable();
                $table->boolean('stops_asset')->default(false);
                $table->unsignedInteger('manual_downtime_minutes')->default(0);
                $table->timestamp('waiting_parts_since')->nullable();
                $table->uuid('verified_by')->nullable();
                $table->timestamp('verified_at')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->unique('work_order_id', 'qmc_wod_wo_uq');
                $table->index(['tenant_id', 'kind', 'extended_status'], 'qmc_wod_kind_idx');
                $table->index(['tenant_id', 'condition_rule_id'], 'qmc_wod_rule_idx');
                $table->index(['tenant_id', 'ncr_id'], 'qmc_wod_ncr_idx');
            });
        }

        if (! Schema::hasTable('qmc_work_order_tasks')) {
            Schema::create('qmc_work_order_tasks', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->foreignUuid('work_order_id')->constrained('eam_maintenance_work_orders')->cascadeOnDelete();
                $table->string('title', 250);
                $table->boolean('is_required')->default(true);
                $table->boolean('is_done')->default(false);
                $table->uuid('done_by')->nullable();
                $table->timestamp('done_at')->nullable();
                $table->text('notes')->nullable();
                $table->unsignedInteger('sort_order')->default(0);
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'work_order_id'], 'qmc_wot_wo_idx');
            });
        }

        if (! Schema::hasTable('qmc_work_order_technicians')) {
            Schema::create('qmc_work_order_technicians', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->foreignUuid('work_order_id')->constrained('eam_maintenance_work_orders')->cascadeOnDelete();
                $table->uuid('user_id');
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['work_order_id', 'user_id'], 'qmc_wotech_pair_uq');
                $table->index(['tenant_id', 'user_id'], 'qmc_wotech_user_idx');
            });
        }
    }
};

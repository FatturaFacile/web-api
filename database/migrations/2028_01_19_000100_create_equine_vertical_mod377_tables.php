<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Issue #623 (Mod 377) — equine veterinary clinics, riding schools and stables: the equine dossier (UELN, microchip, passport, DPA / NON-DPA,
 * FEI silhouette, compliance deadlines, feeding plan), the co-ownership syndicate shares, the clinical visits and the 5 stage pre-purchase
 * examination, the antidoping substance catalogue with the medication lots and administrations, the farrier log, the mare reproduction cycles with
 * follicular exams, the cryo tank straws and semen shipments, the stable boxes with their diary and the unbilled expenses billed pro rata to the
 * syndicate owners. Tenant isolation is the application level TenantScope (nullable tenant_id on every row; null rows are global read-only
 * reference data). Dialect-agnostic (SQLite and PostgreSQL): no engine specific column types, JSON is stored as text json columns.
 */
return new class extends Migration
{
    public function up(): void
    {
        $this->stable();
        $this->dossiers();
        $this->clinical();
        $this->medication();
        $this->farrier();
        $this->reproduction();
        $this->cryo();
        $this->billing();
    }

    public function down(): void
    {
        foreach ([
            'equine_syndicate_invoices', 'equine_billable_expenses', 'equine_syndicate_invoice_batches', 'equine_semen_shipments', 'equine_cryo_straws',
            'equine_follicular_exams', 'equine_mare_reproduction_cycles', 'equine_farrier_shoeing_logs', 'equine_medication_administrations',
            'equine_medication_lots', 'equine_substances', 'equine_ppe_exams', 'equine_clinical_visits', 'equine_coownership_shares',
            'equine_stable_diary_entries', 'equine_patient_dossiers', 'equine_stable_boxes',
        ] as $table) {
            Schema::dropIfExists($table);
        }
    }

    private function tenant(Blueprint $table): void
    {
        $table->uuid('id')->primary();
        $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
    }

    private function stable(): void
    {
        if (! Schema::hasTable('equine_stable_boxes')) {
            Schema::create('equine_stable_boxes', function (Blueprint $table): void {
                $this->tenant($table);
                $table->string('box_code', 40);
                $table->string('zone', 20);
                $table->string('status', 20)->default('AVAILABLE');
                $table->string('capacity_note', 160)->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['tenant_id', 'box_code'], 'eqbox_code_uq');
                $table->index(['tenant_id', 'zone', 'status'], 'eqbox_zone_idx');
            });
        }
    }

    private function dossiers(): void
    {
        if (! Schema::hasTable('equine_patient_dossiers')) {
            Schema::create('equine_patient_dossiers', function (Blueprint $table): void {
                $this->tenant($table);
                $table->foreignUuid('owner_customer_id')->nullable()->constrained('contacts')->nullOnDelete();
                $table->string('name', 120);
                $table->string('sex', 12)->default('GELDING');
                $table->date('birth_date')->nullable();
                $table->string('breed', 80)->nullable();
                $table->string('coat_color', 60)->nullable();
                $table->string('jurisdiction', 2)->default('IT');
                $table->string('ueln_code', 15)->nullable();
                $table->string('microchip_code', 15)->nullable();
                $table->string('passport_number', 40)->nullable();
                $table->string('passport_authority', 20)->nullable();
                $table->string('food_chain_status', 10)->default('DPA');
                $table->timestamp('food_chain_locked_at')->nullable();
                $table->json('fei_silhouette_markings')->nullable();
                $table->json('passport_endorsements')->nullable();
                $table->date('last_fei_flu_vaccination_date')->nullable();
                $table->date('next_fei_flu_due_date')->nullable();
                $table->date('last_ehv_vaccination_date')->nullable();
                $table->date('next_ehv_due_date')->nullable();
                $table->date('last_coggins_test_date')->nullable();
                $table->date('next_coggins_due_date')->nullable();
                $table->date('next_deworming_due_date')->nullable();
                $table->date('next_dentistry_due_date')->nullable();
                $table->date('next_farrier_due_date')->nullable();
                $table->foreignUuid('stall_box_id')->nullable()->constrained('equine_stable_boxes')->nullOnDelete();
                $table->foreignUuid('paddock_id')->nullable()->constrained('equine_stable_boxes')->nullOnDelete();
                $table->json('feeding_plan')->nullable();
                $table->timestamp('antidoping_clearance_at')->nullable();
                $table->text('notes')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['tenant_id', 'ueln_code'], 'eqdos_ueln_uq');
                $table->index(['tenant_id', 'microchip_code'], 'eqdos_chip_idx');
                $table->index(['tenant_id', 'name'], 'eqdos_name_idx');
                $table->index(['tenant_id', 'food_chain_status'], 'eqdos_dpa_idx');
            });
        }

        if (! Schema::hasTable('equine_coownership_shares')) {
            Schema::create('equine_coownership_shares', function (Blueprint $table): void {
                $this->tenant($table);
                $table->foreignUuid('equine_patient_dossier_id')->constrained('equine_patient_dossiers')->cascadeOnDelete();
                $table->foreignUuid('owner_customer_id')->constrained('contacts')->restrictOnDelete();
                $table->decimal('ownership_percentage', 7, 4);
                $table->boolean('is_syndicate_manager')->default(false);
                $table->date('valid_from');
                $table->date('valid_to')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'equine_patient_dossier_id', 'valid_to'], 'eqshr_dossier_idx');
            });
        }

        if (! Schema::hasTable('equine_stable_diary_entries')) {
            Schema::create('equine_stable_diary_entries', function (Blueprint $table): void {
                $this->tenant($table);
                $table->foreignUuid('box_id')->constrained('equine_stable_boxes')->cascadeOnDelete();
                $table->foreignUuid('dossier_id')->nullable()->constrained('equine_patient_dossiers')->nullOnDelete();
                $table->date('entry_date');
                $table->text('entry');
                $table->uuid('author_id')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'box_id', 'entry_date'], 'eqdia_box_idx');
            });
        }
    }

    private function clinical(): void
    {
        if (! Schema::hasTable('equine_clinical_visits')) {
            Schema::create('equine_clinical_visits', function (Blueprint $table): void {
                $this->tenant($table);
                $table->foreignUuid('dossier_id')->constrained('equine_patient_dossiers')->cascadeOnDelete();
                $table->string('visit_type', 40);
                $table->timestamp('visited_at');
                $table->string('veterinarian_name', 120)->nullable();
                $table->text('clinical_notes')->nullable();
                $table->json('lameness')->nullable();
                $table->string('hospitalization_status', 12)->default('NONE');
                $table->timestamp('admitted_at')->nullable();
                $table->timestamp('discharged_at')->nullable();
                $table->text('discharge_summary')->nullable();
                $table->decimal('fee_net', 12, 2)->default(0);
                $table->decimal('vat_rate', 5, 2)->default(0);
                $table->uuid('created_by')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'dossier_id', 'visited_at'], 'eqvis_dossier_idx');
                $table->index(['tenant_id', 'visit_type'], 'eqvis_type_idx');
            });
        }

        if (! Schema::hasTable('equine_ppe_exams')) {
            Schema::create('equine_ppe_exams', function (Blueprint $table): void {
                $this->tenant($table);
                $table->foreignUuid('visit_id')->constrained('equine_clinical_visits')->cascadeOnDelete();
                $table->foreignUuid('dossier_id')->constrained('equine_patient_dossiers')->cascadeOnDelete();
                $table->string('status', 12)->default('DRAFT');
                $table->string('buyer_name', 160)->nullable();
                $table->foreignUuid('buyer_contact_id')->nullable()->constrained('contacts')->nullOnDelete();
                $table->text('insurance_notes')->nullable();
                $table->json('stage_1_rest')->nullable();
                $table->json('stage_2_movement')->nullable();
                $table->json('stage_3_flexion')->nullable();
                $table->json('stage_4_exercise')->nullable();
                $table->json('stage_5_radiography')->nullable();
                $table->string('suitability', 30)->nullable();
                $table->text('final_assessment')->nullable();
                $table->string('signed_by', 120)->nullable();
                $table->timestamp('signed_at')->nullable();
                $table->string('report_hash', 64)->nullable();
                $table->json('report_payload')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['visit_id'], 'eqppe_visit_uq');
                $table->index(['tenant_id', 'dossier_id'], 'eqppe_dossier_idx');
            });
        }
    }

    private function medication(): void
    {
        if (! Schema::hasTable('equine_substances')) {
            Schema::create('equine_substances', function (Blueprint $table): void {
                $this->tenant($table);
                $table->string('code', 60);
                $table->string('category', 20);
                $table->unsignedInteger('detection_time_hours')->default(0);
                $table->unsignedInteger('ia_detection_time_hours')->nullable();
                $table->unsignedInteger('withdrawal_time_hours')->default(0);
                $table->unsignedInteger('meat_withdrawal_days')->default(0);
                $table->boolean('banned_for_dpa')->default(false);
                $table->boolean('essential_substance')->default(false);
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['tenant_id', 'code'], 'eqsub_code_uq');
            });
        }

        if (! Schema::hasTable('equine_medication_lots')) {
            Schema::create('equine_medication_lots', function (Blueprint $table): void {
                $this->tenant($table);
                $table->string('location_type', 10);
                $table->string('location_label', 120)->nullable();
                $table->string('product_name', 160);
                $table->string('substance_code', 60);
                $table->string('lot_code', 60);
                $table->date('expires_on')->nullable();
                $table->decimal('ml_total', 12, 3);
                $table->decimal('ml_remaining', 12, 3);
                $table->decimal('unit_cost_per_ml', 12, 4)->default(0);
                $table->uuid('stock_lot_id')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'location_type', 'substance_code'], 'eqlot_loc_idx');
            });
        }

        if (! Schema::hasTable('equine_medication_administrations')) {
            Schema::create('equine_medication_administrations', function (Blueprint $table): void {
                $this->tenant($table);
                $table->foreignUuid('dossier_id')->constrained('equine_patient_dossiers')->cascadeOnDelete();
                $table->foreignUuid('visit_id')->nullable()->constrained('equine_clinical_visits')->nullOnDelete();
                $table->foreignUuid('lot_id')->constrained('equine_medication_lots')->restrictOnDelete();
                $table->string('substance_code', 60);
                $table->string('route', 20);
                $table->decimal('dose_ml', 12, 3);
                $table->string('lot_code', 60);
                $table->timestamp('administered_at');
                $table->text('prescription_note')->nullable();
                $table->unsignedInteger('detection_time_hours')->default(0);
                $table->unsignedInteger('withdrawal_time_hours')->default(0);
                $table->timestamp('fei_antidoping_clearance_at')->nullable();
                $table->string('food_chain_status', 10);
                $table->date('meat_withdrawal_until')->nullable();
                $table->boolean('passport_endorsed')->default(false);
                $table->string('rev_channel', 10);
                $table->string('rev_status', 20)->default('PENDING');
                $table->string('rev_protocol_number', 60)->nullable();
                $table->json('rev_payload')->nullable();
                $table->uuid('administered_by')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'dossier_id', 'administered_at'], 'eqmed_dossier_idx');
                $table->index(['tenant_id', 'rev_status'], 'eqmed_rev_idx');
            });
        }
    }

    private function farrier(): void
    {
        if (! Schema::hasTable('equine_farrier_shoeing_logs')) {
            Schema::create('equine_farrier_shoeing_logs', function (Blueprint $table): void {
                $this->tenant($table);
                $table->foreignUuid('dossier_id')->constrained('equine_patient_dossiers')->cascadeOnDelete();
                $table->date('performed_on');
                $table->string('service_type', 30);
                $table->unsignedSmallInteger('interval_weeks')->default(5);
                $table->date('next_due_date');
                $table->string('farrier_name', 120)->nullable();
                $table->text('notes')->nullable();
                $table->decimal('fee_net', 12, 2)->default(0);
                $table->decimal('vat_rate', 5, 2)->default(0);
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'dossier_id', 'performed_on'], 'eqfar_dossier_idx');
            });
        }
    }

    private function cryo(): void
    {
        if (! Schema::hasTable('equine_cryo_straws')) {
            Schema::create('equine_cryo_straws', function (Blueprint $table): void {
                $this->tenant($table);
                $table->string('tank_code', 40);
                $table->string('canister_number', 20);
                $table->string('goblet_color_code', 20);
                $table->string('stallion_name', 120);
                $table->string('stallion_ueln', 15)->nullable();
                $table->string('batch_code', 60);
                $table->unsignedInteger('straws_available')->default(0);
                $table->unsignedInteger('straws_reserved')->default(0);
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'tank_code', 'canister_number'], 'eqstr_tank_idx');
                $table->index(['tenant_id', 'stallion_name'], 'eqstr_stallion_idx');
            });
        }

        if (! Schema::hasTable('equine_semen_shipments')) {
            Schema::create('equine_semen_shipments', function (Blueprint $table): void {
                $this->tenant($table);
                $table->foreignUuid('straw_id')->constrained('equine_cryo_straws')->restrictOnDelete();
                $table->unsignedInteger('quantity');
                $table->string('recipient_name', 160);
                $table->string('carrier', 80)->nullable();
                $table->string('tracking_code', 80)->nullable();
                $table->boolean('cooled')->default(false);
                $table->string('status', 12)->default('PREPARED');
                $table->timestamp('dispatched_at')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'status'], 'eqship_status_idx');
            });
        }
    }

    private function reproduction(): void
    {
        if (! Schema::hasTable('equine_mare_reproduction_cycles')) {
            Schema::create('equine_mare_reproduction_cycles', function (Blueprint $table): void {
                $this->tenant($table);
                $table->foreignUuid('mare_dossier_id')->constrained('equine_patient_dossiers')->cascadeOnDelete();
                $table->foreignUuid('stallion_dossier_id')->nullable()->constrained('equine_patient_dossiers')->nullOnDelete();
                $table->string('stallion_name', 120)->nullable();
                $table->string('stallion_ueln', 15)->nullable();
                $table->string('contract_type', 40);
                $table->unsignedSmallInteger('season_year');
                $table->decimal('contract_fee_net', 12, 2)->default(0);
                $table->decimal('vat_rate', 5, 2)->default(0);
                $table->string('lfg_status', 20)->default('NOT_APPLICABLE');
                $table->timestamp('lfg_deadline_at')->nullable();
                $table->timestamp('insemination_at')->nullable();
                $table->string('ai_type', 10)->nullable();
                $table->json('pregnancy_checks')->nullable();
                $table->timestamp('foaled_at')->nullable();
                $table->boolean('live_foal')->nullable();
                $table->boolean('alive_at_48h')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'mare_dossier_id', 'season_year'], 'eqcyc_mare_idx');
            });
        }

        if (! Schema::hasTable('equine_follicular_exams')) {
            Schema::create('equine_follicular_exams', function (Blueprint $table): void {
                $this->tenant($table);
                $table->foreignUuid('cycle_id')->constrained('equine_mare_reproduction_cycles')->cascadeOnDelete();
                $table->date('examined_on');
                $table->decimal('left_ovary_follicle_mm', 5, 1)->nullable();
                $table->decimal('right_ovary_follicle_mm', 5, 1)->nullable();
                $table->unsignedTinyInteger('uterine_edema_grade')->default(0);
                $table->string('ovulation_induction_drug', 80)->nullable();
                $table->timestamp('ovulation_induction_at')->nullable();
                $table->boolean('inseminated')->default(false);
                $table->string('ai_type', 10)->nullable();
                $table->uuid('straw_id')->nullable();
                $table->text('notes')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'cycle_id', 'examined_on'], 'eqfol_cycle_idx');
            });
        }
    }

    private function billing(): void
    {
        if (! Schema::hasTable('equine_syndicate_invoice_batches')) {
            Schema::create('equine_syndicate_invoice_batches', function (Blueprint $table): void {
                $this->tenant($table);
                $table->foreignUuid('dossier_id')->constrained('equine_patient_dossiers')->cascadeOnDelete();
                $table->date('period_from');
                $table->date('period_to');
                $table->string('jurisdiction', 2);
                $table->uuid('created_by')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'dossier_id'], 'eqbat_dossier_idx');
            });
        }

        if (! Schema::hasTable('equine_billable_expenses')) {
            Schema::create('equine_billable_expenses', function (Blueprint $table): void {
                $this->tenant($table);
                $table->foreignUuid('dossier_id')->constrained('equine_patient_dossiers')->cascadeOnDelete();
                $table->string('source', 20);
                $table->string('description', 255);
                $table->date('expense_date');
                $table->decimal('amount_net', 12, 2);
                $table->decimal('vat_rate', 5, 2)->default(0);
                $table->string('origin_type', 40)->nullable();
                $table->string('origin_id', 80)->nullable();
                $table->foreignUuid('batch_id')->nullable()->constrained('equine_syndicate_invoice_batches')->nullOnDelete();
                $table->timestamp('billed_at')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'dossier_id', 'billed_at', 'expense_date'], 'eqexp_unbilled_idx');
                $table->index(['origin_type', 'origin_id'], 'eqexp_origin_idx');
            });
        }

        if (! Schema::hasTable('equine_syndicate_invoices')) {
            Schema::create('equine_syndicate_invoices', function (Blueprint $table): void {
                $this->tenant($table);
                $table->foreignUuid('batch_id')->constrained('equine_syndicate_invoice_batches')->cascadeOnDelete();
                $table->foreignUuid('owner_customer_id')->constrained('contacts')->restrictOnDelete();
                $table->foreignUuid('invoice_id')->nullable()->constrained('invoices')->nullOnDelete();
                $table->string('channel', 12);
                $table->boolean('health_expense_flag')->default(false);
                $table->decimal('share_percentage', 7, 4);
                $table->decimal('net', 12, 2);
                $table->decimal('vat', 12, 2);
                $table->decimal('gross', 12, 2);
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'batch_id'], 'eqsinv_batch_idx');
            });
        }
    }
};

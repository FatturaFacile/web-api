<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Issue #555 (Mod 309) — outpatient surgery clinics, day-surgery centres and private clinics (CH and IT): operating rooms and recovery beds, the clinic staff,
 * sterile instrument kits with their sterilisation cycles, the surgical procedures (integrated booking, anaesthesia record, counts), the WHO Surgical Safety
 * Checklist (Sign-In, Time-Out, Sign-Out) with its templates, the implantable device log with the consignment stock lots (UDI), the drug administrations with
 * the narcotics register, the multi-payer insurance claims with the regulatory flows (MediData, Sistema TS, SDO/ASA), and the medical team fee splits with
 * their settlements. Tenant isolation is the application level TenantScope (nullable tenant_id on every row; null rows are global read-only reference data).
 * Sensitive clinical and patient fields are text columns that hold AES-256-GCM ciphertext. JSON columns instead of JSONB and no engine specific SQL.
 */
return new class extends Migration
{
    public function up(): void
    {
        $this->rooms();
        $this->staff();
        $this->kits();
        $this->procedures();
        $this->checklists();
        $this->implants();
        $this->drugs();
        $this->billing();
        $this->fees();
    }

    public function down(): void
    {
        foreach ([
            'doctor_fee_settlement_items', 'doctor_fee_settlements', 'doctor_fee_splits', 'fee_split_rules', 'clinic_insurance_claims', 'clinic_payer_conventions', 'clinic_billing_profiles',
            'clinic_tariff_codes', 'surgical_drug_administrations', 'implantable_prosthesis_logs', 'implant_stock_lots', 'who_safety_checklists',
            'who_checklist_template_items', 'surgical_procedures', 'kit_sterilization_cycles', 'sterile_instrument_kits', 'clinic_staff_members', 'operating_rooms',
        ] as $table) {
            Schema::dropIfExists($table);
        }
    }

    private function base(Blueprint $table): void
    {
        $table->uuid('id')->primary();
        $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
    }

    /**
     * The six audit columns: the timestamps, the soft delete and the user stamps filled by the model stamper.
     */
    private function stamps(Blueprint $table): void
    {
        $table->timestamps();
        $table->softDeletes();
        $table->uuid('created_by')->nullable();
        $table->uuid('updated_by')->nullable();
        $table->uuid('deleted_by')->nullable();
    }

    private function rooms(): void
    {
        if (Schema::hasTable('operating_rooms')) {
            return;
        }

        Schema::create('operating_rooms', function (Blueprint $table): void {
            $this->base($table);
            $table->string('code', 30);
            $table->string('name', 120);
            // operating_room | recovery_bed
            $table->string('room_type', 20)->default('operating_room');
            $table->json('capabilities')->nullable();
            $table->unsignedSmallInteger('turnover_minutes')->default(15);
            $table->unsignedSmallInteger('sanitization_minutes')->default(20);
            $table->boolean('is_active')->default(true);
            $this->stamps($table);

            $table->unique(['tenant_id', 'code'], 'oprm_code_uq');
            $table->index(['tenant_id', 'room_type', 'is_active'], 'oprm_type_idx');
        });
    }

    private function staff(): void
    {
        if (Schema::hasTable('clinic_staff_members')) {
            return;
        }

        Schema::create('clinic_staff_members', function (Blueprint $table): void {
            $this->base($table);
            // Portal account of the doctor (doctor portal): a doctor only reaches the own procedures and fees.
            $table->uuid('user_id')->nullable();
            $table->string('name', 160);
            // surgeon | assistant_surgeon | anesthesiologist | scrub_nurse | nurse
            $table->string('role', 30);
            $table->string('license_number', 60)->nullable();
            $table->string('email', 160)->nullable();
            $table->boolean('is_active')->default(true);
            $this->stamps($table);

            $table->index(['tenant_id', 'role', 'is_active'], 'clstf_role_idx');
            $table->index(['user_id'], 'clstf_user_idx');
        });
    }

    private function kits(): void
    {
        if (! Schema::hasTable('sterile_instrument_kits')) {
            Schema::create('sterile_instrument_kits', function (Blueprint $table): void {
                $this->base($table);
                $table->string('code', 40);
                $table->string('name', 160);
                $table->unsignedSmallInteger('instrument_count')->default(0);
                // sterile | reserved | in_use | contaminated | in_sterilization
                $table->string('status', 20)->default('contaminated');
                $table->dateTime('last_sterilized_at')->nullable();
                $table->dateTime('sterile_until')->nullable();
                $this->stamps($table);

                $table->unique(['tenant_id', 'code'], 'stkit_code_uq');
                $table->index(['tenant_id', 'status'], 'stkit_status_idx');
            });
        }

        if (! Schema::hasTable('kit_sterilization_cycles')) {
            Schema::create('kit_sterilization_cycles', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('sterile_instrument_kit_id')->constrained('sterile_instrument_kits')->cascadeOnDelete();
                $table->string('autoclave_ref', 60);
                $table->string('cycle_type', 30)->default('steam_134');
                $table->decimal('temperature_celsius', 5, 1)->nullable();
                $table->unsignedSmallInteger('duration_minutes')->nullable();
                $table->dateTime('started_at');
                $table->dateTime('completed_at')->nullable();
                $table->boolean('passed')->nullable();
                $table->string('biological_indicator_lot', 60)->nullable();
                $table->uuid('operator_user_id')->nullable();
                $this->stamps($table);

                $table->index(['sterile_instrument_kit_id', 'started_at'], 'kstc_kit_idx');
            });
        }
    }

    private function procedures(): void
    {
        if (Schema::hasTable('surgical_procedures')) {
            return;
        }

        Schema::create('surgical_procedures', function (Blueprint $table): void {
            $this->base($table);
            $table->string('procedure_code', 40);
            $table->foreignUuid('customer_id')->nullable()->constrained('contacts')->nullOnDelete();
            // Patient identity and clinical data: AES-256-GCM ciphertext.
            $table->text('patient_name');
            $table->text('patient_birth_date')->nullable();
            $table->text('patient_insurance_number')->nullable();
            $table->text('clinical_notes')->nullable();
            $table->text('anesthesia_record')->nullable();
            $table->string('patient_reference', 40);
            $table->string('jurisdiction', 4)->default('CH');
            // Tariff of the intervention: system (tarmed | tardoc | swissdrg | it_nomenclature) and code.
            $table->string('tariff_system', 20)->nullable();
            $table->string('tariff_code', 40)->nullable();
            $table->string('procedure_name', 200);
            $table->string('care_setting', 20)->default('ambulatory');
            $table->foreignUuid('operating_room_id')->constrained('operating_rooms')->restrictOnDelete();
            $table->foreignUuid('recovery_room_id')->nullable()->constrained('operating_rooms')->nullOnDelete();
            $table->foreignUuid('lead_surgeon_id')->constrained('clinic_staff_members')->restrictOnDelete();
            $table->foreignUuid('assistant_surgeon_id')->nullable()->constrained('clinic_staff_members')->nullOnDelete();
            $table->foreignUuid('anesthesiologist_id')->constrained('clinic_staff_members')->restrictOnDelete();
            $table->foreignUuid('scrub_nurse_id')->constrained('clinic_staff_members')->restrictOnDelete();
            $table->foreignUuid('sterile_instrument_kit_id')->nullable()->constrained('sterile_instrument_kits')->nullOnDelete();
            // Timeline: [prep_start, surgery_start, surgery_end, blocked_until] on the operating room, [recovery_start, recovery_end] on the bed.
            $table->dateTime('prep_start_at');
            $table->dateTime('surgery_start_at');
            $table->dateTime('surgery_end_at');
            $table->dateTime('blocked_until_at');
            $table->dateTime('recovery_start_at')->nullable();
            $table->dateTime('recovery_end_at')->nullable();
            $table->unsignedSmallInteger('prep_minutes')->default(15);
            $table->unsignedSmallInteger('duration_minutes');
            $table->unsignedSmallInteger('turnover_minutes')->default(0);
            $table->unsignedSmallInteger('sanitization_minutes')->default(0);
            $table->unsignedSmallInteger('recovery_minutes')->default(0);
            // scheduled | checked_in | signed_in | timed_out | in_surgery | signed_out | completed | cancelled
            $table->string('status', 20)->default('scheduled');
            $table->unsignedSmallInteger('gauze_count_initial')->nullable();
            $table->unsignedSmallInteger('gauze_count_final')->nullable();
            $table->unsignedSmallInteger('instrument_count_initial')->nullable();
            $table->unsignedSmallInteger('instrument_count_final')->nullable();
            $table->boolean('counts_reconciled')->default(false);
            $table->dateTime('incision_at')->nullable();
            $table->dateTime('closed_at')->nullable();
            // Billing bridge: the invoice of the episode and the fees accrued from it.
            $table->decimal('billable_amount', 12, 2)->default(0);
            $table->decimal('room_rental_amount', 12, 2)->default(0);
            $table->decimal('materials_amount', 12, 2)->default(0);
            $table->string('currency', 3)->default('CHF');
            $table->uuid('invoice_id')->nullable();
            $this->stamps($table);

            $table->unique(['tenant_id', 'procedure_code'], 'surgp_code_uq');
            $table->index(['tenant_id', 'status'], 'surgp_status_idx');
            $table->index(['tenant_id', 'operating_room_id', 'prep_start_at', 'blocked_until_at'], 'surgp_room_idx');
            $table->index(['tenant_id', 'recovery_room_id', 'recovery_start_at'], 'surgp_recovery_idx');
            $table->index(['lead_surgeon_id'], 'surgp_surgeon_idx');
            $table->index(['anesthesiologist_id'], 'surgp_anesth_idx');
            $table->index(['scrub_nurse_id'], 'surgp_scrub_idx');
        });
    }

    private function checklists(): void
    {
        if (! Schema::hasTable('who_checklist_template_items')) {
            Schema::create('who_checklist_template_items', function (Blueprint $table): void {
                $this->base($table);
                // sign_in | time_out | sign_out
                $table->string('phase', 12);
                $table->string('item_key', 60);
                $table->boolean('is_mandatory')->default(true);
                $table->unsignedSmallInteger('sort_order')->default(0);
                $this->stamps($table);

                $table->unique(['tenant_id', 'phase', 'item_key'], 'whotpl_item_uq');
            });
        }

        if (! Schema::hasTable('who_safety_checklists')) {
            Schema::create('who_safety_checklists', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('surgical_procedure_id')->constrained('surgical_procedures')->cascadeOnDelete();
                $table->string('phase', 12);
                // Answers of the items: [{key, mandatory, checked, note}]
                $table->json('items');
                // open | completed
                $table->string('status', 12)->default('open');
                $table->dateTime('completed_at')->nullable();
                $table->uuid('signed_by')->nullable();
                $table->string('signature_hash', 64)->nullable();
                $this->stamps($table);

                $table->unique(['surgical_procedure_id', 'phase'], 'whochk_phase_uq');
                $table->index(['tenant_id', 'status'], 'whochk_status_idx');
            });
        }
    }

    private function implants(): void
    {
        if (! Schema::hasTable('implant_stock_lots')) {
            Schema::create('implant_stock_lots', function (Blueprint $table): void {
                $this->base($table);
                $table->string('gtin', 20);
                $table->string('lot_number', 40);
                $table->string('serial_number', 40)->nullable();
                $table->date('expiry_date')->nullable();
                $table->string('device_name', 200);
                $table->string('manufacturer', 160);
                $table->string('supplier', 160)->nullable();
                $table->boolean('is_consignment')->default(false);
                $table->unsignedInteger('quantity_on_hand')->default(0);
                $table->decimal('unit_cost', 12, 2)->default(0);
                $this->stamps($table);

                $table->unique(['tenant_id', 'gtin', 'lot_number', 'serial_number'], 'impstk_lot_uq');
                $table->index(['tenant_id', 'gtin'], 'impstk_gtin_idx');
            });
        }

        if (! Schema::hasTable('implantable_prosthesis_logs')) {
            Schema::create('implantable_prosthesis_logs', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('surgical_procedure_id')->constrained('surgical_procedures')->cascadeOnDelete();
                $table->foreignUuid('implant_stock_lot_id')->nullable()->constrained('implant_stock_lots')->nullOnDelete();
                $table->string('udi_barcode', 200);
                $table->string('gtin', 20);
                $table->string('lot_number', 40)->nullable();
                $table->string('serial_number', 40)->nullable();
                $table->date('expiry_date')->nullable();
                $table->string('device_name', 200);
                $table->string('manufacturer', 160);
                $table->unsignedSmallInteger('quantity')->default(1);
                // The implant is associated with the patient: encrypted patient reference.
                $table->text('patient_name');
                $table->dateTime('implanted_at');
                $table->boolean('is_consignment')->default(false);
                $table->decimal('unit_cost', 12, 2)->default(0);
                $table->uuid('logged_by')->nullable();
                $this->stamps($table);

                $table->index(['tenant_id', 'gtin', 'lot_number'], 'implog_udi_idx');
                $table->index(['surgical_procedure_id'], 'implog_proc_idx');
            });
        }
    }

    private function drugs(): void
    {
        if (Schema::hasTable('surgical_drug_administrations')) {
            return;
        }

        Schema::create('surgical_drug_administrations', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('surgical_procedure_id')->constrained('surgical_procedures')->cascadeOnDelete();
            $table->string('drug_name', 160);
            $table->string('atc_code', 12)->nullable();
            $table->string('lot_number', 40)->nullable();
            $table->decimal('quantity', 10, 3);
            $table->decimal('wasted_quantity', 10, 3)->default(0);
            $table->string('unit', 12)->default('mg');
            $table->string('route', 20)->default('iv');
            $table->boolean('is_narcotic')->default(false);
            // Narcotics register (Swiss BetmG, Italian DPR 309/90): gapless number per company and a witness for every narcotic.
            $table->unsignedInteger('register_number')->nullable();
            $table->foreignUuid('administered_by_id')->constrained('clinic_staff_members')->restrictOnDelete();
            $table->foreignUuid('witness_id')->nullable()->constrained('clinic_staff_members')->nullOnDelete();
            $table->dateTime('administered_at');
            $this->stamps($table);

            $table->index(['surgical_procedure_id'], 'sdrug_proc_idx');
            $table->unique(['tenant_id', 'register_number'], 'sdrug_register_uq');
        });
    }

    private function billing(): void
    {
        if (! Schema::hasTable('clinic_tariff_codes')) {
            Schema::create('clinic_tariff_codes', function (Blueprint $table): void {
                $this->base($table);
                // tarmed | tardoc | swissdrg | it_nomenclature
                $table->string('system', 20);
                $table->string('code', 30);
                $table->string('label_key', 120);
                // Tax points (TARMED / TARDOC) or the cost weight (SwissDRG) of the code.
                $table->decimal('points', 12, 4)->default(0);
                $table->decimal('fixed_amount', 12, 2)->nullable();
                $this->stamps($table);

                $table->unique(['tenant_id', 'system', 'code'], 'ctar_code_uq');
            });
        }

        if (! Schema::hasTable('clinic_billing_profiles')) {
            Schema::create('clinic_billing_profiles', function (Blueprint $table): void {
                $this->base($table);
                // Switzerland: ZSR (concordat number) and GLN of the structure for the MediData invoices.
                $table->string('zsr_number', 20)->nullable();
                $table->string('gln', 20)->nullable();
                $table->string('canton', 2)->nullable();
                // Italy: regional structure code of the SDO / ASA flows.
                $table->string('structure_code', 20)->nullable();
                $this->stamps($table);

                $table->unique(['tenant_id'], 'cbp_tenant_uq');
            });
        }

        if (! Schema::hasTable('clinic_payer_conventions')) {
            Schema::create('clinic_payer_conventions', function (Blueprint $table): void {
                $this->base($table);
                $table->string('code', 30);
                $table->string('name', 120);
                // lamal | lainf | lca | fasi | fasdac | unisalute | previmedical | self_pay
                $table->string('payer_type', 20);
                $table->string('jurisdiction', 4);
                // Coverage rules: coverage_percent, deductible, copay_percent, ceiling.
                $table->decimal('coverage_percent', 5, 2)->default(100);
                $table->decimal('deductible_amount', 12, 2)->default(0);
                $table->decimal('copay_percent', 5, 2)->default(0);
                $table->decimal('ceiling_amount', 12, 2)->nullable();
                $table->boolean('is_active')->default(true);
                $this->stamps($table);

                $table->unique(['tenant_id', 'code'], 'cpay_code_uq');
            });
        }

        if (Schema::hasTable('clinic_insurance_claims')) {
            return;
        }

        Schema::create('clinic_insurance_claims', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('surgical_procedure_id')->constrained('surgical_procedures')->cascadeOnDelete();
            $table->foreignUuid('clinic_payer_convention_id')->nullable()->constrained('clinic_payer_conventions')->nullOnDelete();
            $table->unsignedSmallInteger('sequence')->default(1);
            $table->string('payer_type', 20);
            $table->string('payer_name', 120);
            $table->decimal('gross_amount', 12, 2);
            $table->decimal('covered_amount', 12, 2)->default(0);
            $table->decimal('deductible_amount', 12, 2)->default(0);
            $table->decimal('copay_amount', 12, 2)->default(0);
            $table->decimal('excess_amount', 12, 2)->default(0);
            $table->decimal('patient_amount', 12, 2)->default(0);
            $table->json('coverage_rules')->nullable();
            $table->string('currency', 3)->default('CHF');
            // draft | invoiced | transmitted | accepted | rejected
            $table->string('status', 12)->default('draft');
            // medidata | sistema_ts | sdo_asa
            $table->string('flow_type', 12)->nullable();
            $table->longText('xml_payload')->nullable();
            $table->string('xml_checksum', 64)->nullable();
            $table->string('protocol', 60)->nullable();
            $table->uuid('invoice_id')->nullable();
            $this->stamps($table);

            $table->index(['tenant_id', 'surgical_procedure_id'], 'cicl_proc_idx');
            $table->index(['tenant_id', 'status'], 'cicl_status_idx');
        });
    }

    private function fees(): void
    {
        if (! Schema::hasTable('fee_split_rules')) {
            Schema::create('fee_split_rules', function (Blueprint $table): void {
                $this->base($table);
                // lead_surgeon | assistant_surgeon | anesthesiologist | clinic
                $table->string('role', 30);
                // Optional restriction to one tariff code; null rules apply to every procedure.
                $table->string('tariff_code', 40)->nullable();
                // percentage (of the distributable pool) | fixed (tariff per procedure)
                $table->string('rule_type', 12);
                $table->decimal('rule_value', 12, 2);
                $table->boolean('deduct_room_rental')->default(true);
                $table->boolean('deduct_materials')->default(true);
                $table->boolean('is_active')->default(true);
                $this->stamps($table);

                $table->index(['tenant_id', 'role', 'is_active'], 'fsr_role_idx');
            });
        }

        if (! Schema::hasTable('doctor_fee_splits')) {
            Schema::create('doctor_fee_splits', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('surgical_procedure_id')->constrained('surgical_procedures')->cascadeOnDelete();
                $table->foreignUuid('clinic_staff_member_id')->nullable()->constrained('clinic_staff_members')->nullOnDelete();
                $table->string('role', 30);
                $table->string('rule_type', 12);
                $table->decimal('rule_value', 12, 2);
                $table->decimal('gross_amount', 12, 2);
                $table->decimal('room_rental_deduction', 12, 2)->default(0);
                $table->decimal('materials_deduction', 12, 2)->default(0);
                $table->decimal('accrued_amount', 12, 2);
                // Payment reconciliation: the share of the accrued amount covered by the cash actually received on the invoice.
                $table->decimal('collected_amount', 12, 2)->default(0);
                $table->decimal('settled_amount', 12, 2)->default(0);
                // accrued | partially_collected | liquidatable | settled
                $table->string('status', 20)->default('accrued');
                $table->string('currency', 3)->default('CHF');
                $this->stamps($table);

                $table->index(['tenant_id', 'status'], 'dfs_status_idx');
                $table->index(['surgical_procedure_id'], 'dfs_proc_idx');
                $table->index(['clinic_staff_member_id', 'status'], 'dfs_staff_idx');
            });
        }

        if (! Schema::hasTable('doctor_fee_settlements')) {
            Schema::create('doctor_fee_settlements', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('clinic_staff_member_id')->constrained('clinic_staff_members')->restrictOnDelete();
                $table->string('statement_number', 40);
                $table->decimal('total_amount', 12, 2);
                $table->string('currency', 3)->default('CHF');
                // settled
                $table->string('status', 12)->default('settled');
                $table->date('settled_on');
                $table->uuid('settled_by')->nullable();
                $this->stamps($table);

                $table->unique(['tenant_id', 'statement_number'], 'dfst_number_uq');
                $table->index(['clinic_staff_member_id'], 'dfst_staff_idx');
            });
        }

        if (! Schema::hasTable('doctor_fee_settlement_items')) {
            Schema::create('doctor_fee_settlement_items', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('doctor_fee_settlement_id')->constrained('doctor_fee_settlements')->cascadeOnDelete();
                $table->foreignUuid('doctor_fee_split_id')->constrained('doctor_fee_splits')->restrictOnDelete();
                $table->decimal('amount', 12, 2);
                $this->stamps($table);

                $table->index(['doctor_fee_settlement_id'], 'dfsi_settlement_idx');
            });
        }
    }
};

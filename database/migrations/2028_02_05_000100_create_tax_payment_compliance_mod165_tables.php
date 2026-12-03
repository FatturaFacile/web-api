<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Issue #411 (Mod 165) — Italian F24 delegations with credit offsets and ravvedimento operoso, Swiss IFD / cantonal / ESTV / Verrechnungssteuer installments.
 * Reference tables (tax codes, legal interest rates, sanction tiers, Swiss authority rules) hold global rows (tenant_id null). Money is DECIMAL(15,2), rates
 * DECIMAL(6,4). JSON columns instead of JSONB and no engine specific SQL (SQLite and PostgreSQL).
 */
return new class extends Migration
{
    private const array TABLES = [
        'tpc_pain001_exports',
        'tpc_swiss_installments',
        'tpc_swiss_schedules',
        'tpc_tax_credits',
        'tpc_ravvedimento_calculations',
        'tpc_f24_lines',
        'tpc_f24_delegations',
        'tpc_taxpayer_profiles',
        'tpc_ch_authority_rules',
        'tpc_ravvedimento_tiers',
        'tpc_legal_interest_rates',
        'tpc_tax_codes',
    ];

    public function up(): void
    {
        $this->referenceTables();
        $this->profiles();
        $this->f24();
        $this->swiss();
    }

    public function down(): void
    {
        foreach (self::TABLES as $table) {
            Schema::dropIfExists($table);
        }
    }

    private function base(Blueprint $table): void
    {
        $table->uuid('id')->primary();
        $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
    }

    private function referenceTables(): void
    {
        if (! Schema::hasTable('tpc_tax_codes')) {
            Schema::create('tpc_tax_codes', function (Blueprint $table): void {
                $this->base($table);
                $table->string('code', 12);
                $table->string('section', 20);
                $table->string('tax_group', 20)->default('other');
                $table->string('translation_key', 120);
                $table->boolean('requires_rateazione')->default(false);
                $table->boolean('requires_mese')->default(false);
                $table->boolean('requires_anno')->default(true);
                $table->boolean('requires_codice_ente')->default(false);
                $table->boolean('requires_matricola')->default(false);
                $table->boolean('allowed_debit')->default(true);
                $table->boolean('allowed_credit')->default(false);
                $table->string('penalty_tax_code', 12)->nullable();
                $table->string('interest_tax_code', 12)->nullable();
                $table->boolean('is_ravvedimento_code')->default(false);
                $table->boolean('is_active')->default(true);
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['section', 'code'], 'tpc_tax_code_uq');
                $table->index(['tax_group'], 'tpc_tax_code_group_idx');
            });
        }

        if (! Schema::hasTable('tpc_legal_interest_rates')) {
            Schema::create('tpc_legal_interest_rates', function (Blueprint $table): void {
                $this->base($table);
                $table->date('valid_from');
                $table->date('valid_to')->nullable();
                $table->decimal('annual_percent', 6, 4);
                $table->string('legal_reference', 120);
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['valid_from'], 'tpc_legal_rate_from_uq');
            });
        }

        if (! Schema::hasTable('tpc_ravvedimento_tiers')) {
            Schema::create('tpc_ravvedimento_tiers', function (Blueprint $table): void {
                $this->base($table);
                $table->string('regime', 30);
                $table->string('code', 40);
                $table->string('tier', 40);
                $table->date('violation_from')->nullable();
                $table->date('violation_to')->nullable();
                $table->unsignedSmallInteger('min_days');
                $table->unsignedSmallInteger('max_days')->nullable();
                $table->decimal('percent_per_day', 8, 4)->nullable();
                $table->decimal('fixed_percent', 8, 4)->nullable();
                $table->decimal('base_sanction_percent', 8, 4);
                $table->string('translation_key', 120);
                $table->string('legal_reference', 120);
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['regime', 'code'], 'tpc_tier_uq');
            });
        }

        if (! Schema::hasTable('tpc_ch_authority_rules')) {
            Schema::create('tpc_ch_authority_rules', function (Blueprint $table): void {
                $this->base($table);
                $table->string('authority_level', 50);
                $table->string('canton_code', 2)->nullable();
                $table->string('vat_method', 40)->nullable();
                $table->unsignedSmallInteger('tax_year_from');
                $table->unsignedSmallInteger('tax_year_to')->nullable();
                $table->unsignedSmallInteger('installment_count');
                $table->json('due_dates');
                $table->decimal('remunerative_rate', 6, 4)->default(0);
                $table->decimal('default_rate', 6, 4)->default(0);
                $table->unsignedSmallInteger('grace_days')->default(0);
                $table->unsignedSmallInteger('day_basis')->default(360);
                $table->decimal('profit_tax_rate', 6, 4)->default(0);
                $table->decimal('capital_tax_permille', 6, 4)->default(0);
                $table->string('translation_key', 120);
                $table->timestamps();
                $table->softDeletes();

                $table->index(['authority_level', 'canton_code', 'tax_year_from'], 'tpc_ch_rule_lookup_idx');
            });
        }
    }

    private function profiles(): void
    {
        if (Schema::hasTable('tpc_taxpayer_profiles')) {
            return;
        }

        Schema::create('tpc_taxpayer_profiles', function (Blueprint $table): void {
            $this->base($table);
            $table->string('country', 2)->default('IT');
            $table->string('fiscal_code', 16)->nullable();
            $table->string('vat_number', 20)->nullable();
            $table->string('taxpayer_name', 100)->nullable();
            $table->string('canton_code', 2)->nullable();
            $table->string('swiss_vat_method', 40)->default('not_applicable');
            $table->string('swiss_uid', 20)->nullable();
            $table->decimal('overdue_tax_rolls_amount', 15, 2)->default(0);
            $table->string('debtor_iban', 34)->nullable();
            $table->string('inps_matricola', 20)->nullable();
            $table->string('inps_office_code', 6)->nullable();
            $table->string('inail_office_code', 10)->nullable();
            $table->string('inail_position', 12)->nullable();
            $table->uuid('created_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id'], 'tpc_profile_tenant_uq');
        });
    }

    private function f24(): void
    {
        if (! Schema::hasTable('tpc_f24_delegations')) {
            Schema::create('tpc_f24_delegations', function (Blueprint $table): void {
                $this->base($table);
                $table->string('reference', 30);
                $table->string('model_type', 20)->default('ordinario');
                $table->date('payment_due_date');
                $table->string('taxpayer_fiscal_code', 16);
                $table->string('vat_number', 20)->nullable();
                $table->string('taxpayer_name', 100)->nullable();
                $table->json('sections')->nullable();
                $table->json('section_subtotals')->nullable();
                $table->decimal('total_debit', 15, 2)->default(0);
                $table->decimal('total_credit_offset', 15, 2)->default(0);
                $table->decimal('final_net_balance', 15, 2)->default(0);
                $table->string('transmission_channel', 30)->default('cbi_home_banking');
                $table->string('status', 20)->default('draft');
                $table->json('compile_sources')->nullable();
                $table->string('pdf_path', 255)->nullable();
                $table->string('telematic_file_name', 120)->nullable();
                $table->longText('telematic_file_content')->nullable();
                $table->string('telematic_file_hash', 64)->nullable();
                $table->timestamp('exported_at')->nullable();
                $table->string('quietanza_pdf_path', 255)->nullable();
                $table->string('quietanza_protocol_number', 40)->nullable();
                $table->date('quietanza_paid_on')->nullable();
                $table->uuid('bank_account_id')->nullable();
                $table->uuid('accounting_journal_entry_id')->nullable();
                $table->uuid('payment_journal_entry_id')->nullable();
                $table->uuid('created_by')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['tenant_id', 'reference'], 'tpc_f24_reference_uq');
                $table->index(['tenant_id', 'status', 'payment_due_date'], 'tpc_f24_lookup_idx');
            });
        }

        if (! Schema::hasTable('tpc_f24_lines')) {
            Schema::create('tpc_f24_lines', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('f24_id')->constrained('tpc_f24_delegations')->cascadeOnDelete();
                $table->string('section', 20);
                $table->string('tax_code', 12);
                $table->string('entity_code', 20)->nullable();
                $table->string('installment', 8)->nullable();
                $table->string('reference_number', 20)->nullable();
                $table->string('reference_year', 4)->nullable();
                $table->decimal('debit_amount', 15, 2)->default(0);
                $table->decimal('credit_amount', 15, 2)->default(0);
                $table->string('source', 30)->default('manual');
                $table->uuid('source_id')->nullable();
                $table->uuid('tax_credit_id')->nullable();
                $table->uuid('ravvedimento_reference_id')->nullable();
                $table->unsignedSmallInteger('position')->default(0);
                $table->timestamps();
                $table->softDeletes();

                $table->index(['f24_id', 'position'], 'tpc_f24_line_pos_idx');
            });
        }

        if (! Schema::hasTable('tpc_ravvedimento_calculations')) {
            Schema::create('tpc_ravvedimento_calculations', function (Blueprint $table): void {
                $this->base($table);
                $table->uuid('f24_id')->nullable()->index();
                $table->string('original_tax_code', 12);
                $table->decimal('original_tax_amount', 15, 2);
                $table->date('original_due_date');
                $table->date('planned_late_payment_date');
                $table->unsignedInteger('delay_days_count');
                $table->string('regime', 30);
                $table->string('ravvedimento_tier', 40);
                $table->string('tier_rule_code', 40);
                $table->decimal('reduced_penalty_percentage', 8, 4);
                $table->decimal('calculated_penalty_amount', 15, 2);
                $table->string('penalty_tax_code', 12);
                $table->json('interest_breakdown_by_year');
                $table->decimal('calculated_interest_amount', 15, 2);
                $table->string('interest_tax_code', 12)->nullable();
                $table->boolean('interest_added_to_tax')->default(false);
                $table->uuid('created_by')->nullable();
                $table->timestamps();
                $table->softDeletes();
            });
        }

        if (! Schema::hasTable('tpc_tax_credits')) {
            Schema::create('tpc_tax_credits', function (Blueprint $table): void {
                $this->base($table);
                $table->string('tax_code', 12);
                $table->string('credit_type', 30);
                $table->unsignedSmallInteger('credit_year');
                $table->string('description', 160)->nullable();
                $table->decimal('original_amount', 15, 2);
                $table->decimal('used_amount', 15, 2)->default(0);
                $table->date('available_from')->nullable();
                $table->date('expires_on')->nullable();
                $table->string('source', 30)->default('manual');
                $table->uuid('source_id')->nullable();
                $table->uuid('created_by')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'tax_code', 'credit_year'], 'tpc_credit_lookup_idx');
            });
        }
    }

    private function swiss(): void
    {
        if (! Schema::hasTable('tpc_swiss_schedules')) {
            Schema::create('tpc_swiss_schedules', function (Blueprint $table): void {
                $this->base($table);
                $table->unsignedSmallInteger('tax_year');
                $table->string('canton_code', 2);
                $table->string('authority_level', 50);
                $table->string('vat_method', 40)->default('not_applicable');
                $table->decimal('ytd_profit', 15, 2)->default(0);
                $table->decimal('ytd_capital', 15, 2)->default(0);
                $table->decimal('paid_advances_total', 15, 2)->default(0);
                $table->decimal('estimated_final_tax_liability', 15, 2)->default(0);
                $table->decimal('estimated_balance_delta', 15, 2)->default(0);
                $table->decimal('compensatory_interest_rate', 6, 4)->default(0);
                $table->decimal('default_interest_rate', 6, 4)->default(0);
                $table->decimal('calculated_interest_delta', 15, 2)->default(0);
                $table->decimal('remunerative_interest', 15, 2)->default(0);
                $table->decimal('default_interest', 15, 2)->default(0);
                $table->date('synced_on')->nullable();
                $table->uuid('last_pain001_export_id')->nullable();
                $table->uuid('created_by')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['tenant_id', 'tax_year', 'canton_code', 'authority_level', 'vat_method'], 'tpc_ch_schedule_uq');
            });
        }

        if (! Schema::hasTable('tpc_swiss_installments')) {
            Schema::create('tpc_swiss_installments', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('schedule_id')->constrained('tpc_swiss_schedules')->cascadeOnDelete();
                $table->unsignedSmallInteger('installment_number');
                $table->date('due_date');
                $table->decimal('billed_amount', 15, 2)->default(0);
                $table->decimal('paid_amount', 15, 2)->default(0);
                $table->date('payment_date')->nullable();
                $table->string('status', 20)->default('planned');
                $table->string('qr_bill_reference', 40)->nullable();
                $table->text('qr_bill_payload')->nullable();
                $table->json('qr_bill_data')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['schedule_id', 'installment_number'], 'tpc_ch_installment_uq');
            });
        }

        if (! Schema::hasTable('tpc_pain001_exports')) {
            Schema::create('tpc_pain001_exports', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('schedule_id')->constrained('tpc_swiss_schedules')->cascadeOnDelete();
                $table->string('message_id', 35);
                $table->string('schema_version', 30);
                $table->unsignedSmallInteger('transactions_count');
                $table->decimal('control_sum', 15, 2);
                $table->json('installment_ids');
                $table->longText('xml_content');
                $table->string('xml_hash', 64);
                $table->uuid('created_by')->nullable();
                $table->timestamps();
                $table->softDeletes();
            });
        }
    }
};

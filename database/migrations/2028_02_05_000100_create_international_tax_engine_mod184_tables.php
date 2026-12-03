<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Issue #430 (Mod 184) — international tax rules engine: time-versioned VAT / MWST codes and rate intervals (Switzerland and the EU-27), the prioritised
 * cross-border decision matrix, the per-company cross-border settings with the OSS (EUR 10,000) and Swiss mail-order (CHF 100,000) threshold ledger, ECB
 * reference rates, and the quarterly OSS / IOSS returns with their XML exports. Rows without tenant are the global read-only reference data (rates, rules,
 * translations); a company may add its own rows. JSON columns instead of JSONB and no engine specific SQL (SQLite and PostgreSQL).
 */
return new class extends Migration
{
    public function up(): void
    {
        $this->codes();
        $this->intervals();
        $this->codeTranslations();
        $this->rules();
        $this->ruleTranslations();
        $this->settings();
        $this->exchangeRates();
        $this->transactions();
        $this->xmlFiles();
        $this->returns();
    }

    public function down(): void
    {
        foreach ([
            'tax_engine_oss_return_lines', 'tax_engine_oss_returns', 'tax_engine_oss_xml_files', 'tax_engine_cross_border_transactions', 'tax_engine_exchange_rates',
            'tax_engine_company_settings', 'tax_engine_rule_translations', 'tax_engine_determination_rules', 'tax_engine_vat_code_translations',
            'tax_engine_vat_rate_intervals', 'tax_engine_vat_codes',
        ] as $table) {
            Schema::dropIfExists($table);
        }
    }

    private function base(Blueprint $table): void
    {
        $table->uuid('id')->primary();
        $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
    }

    private function audit(Blueprint $table): void
    {
        $table->uuid('created_by')->nullable();
        $table->timestamps();
        $table->softDeletes();
    }

    private function codes(): void
    {
        if (Schema::hasTable('tax_engine_vat_codes')) {
            return;
        }

        Schema::create('tax_engine_vat_codes', function (Blueprint $table): void {
            $this->base($table);
            $table->string('code', 40);
            $table->string('country_jurisdiction', 2);
            $table->string('tax_category', 20);
            // Lowest sort order wins when several codes of a country share a category (IT 10% before IT 5%).
            $table->unsignedSmallInteger('sort_order')->default(0);
            $table->boolean('is_active')->default(true);
            $this->audit($table);

            $table->unique(['tenant_id', 'code'], 'txe_code_uq');
            $table->index(['country_jurisdiction', 'tax_category', 'is_active'], 'txe_code_lookup_idx');
        });
    }

    private function intervals(): void
    {
        if (Schema::hasTable('tax_engine_vat_rate_intervals')) {
            return;
        }

        Schema::create('tax_engine_vat_rate_intervals', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('vat_code_id')->constrained('tax_engine_vat_codes')->cascadeOnDelete();
            $table->date('valid_from_date');
            // Inclusive; null means currently active.
            $table->date('valid_to_date')->nullable();
            $table->decimal('percentage_rate', 6, 3);
            $table->string('estv_form_code_ch', 10)->nullable();
            $table->string('sdi_natura_code_it', 10)->nullable();
            $this->audit($table);

            $table->index(['vat_code_id', 'valid_from_date'], 'txe_interval_from_idx');
        });
    }

    private function codeTranslations(): void
    {
        if (Schema::hasTable('tax_engine_vat_code_translations')) {
            return;
        }

        Schema::create('tax_engine_vat_code_translations', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('vat_code_id')->constrained('tax_engine_vat_codes')->cascadeOnDelete();
            $table->string('locale', 2);
            $table->string('name', 160);
            $table->text('description')->nullable();
            $table->text('mandatory_invoice_legal_wording')->nullable();
            $this->audit($table);

            $table->unique(['vat_code_id', 'locale'], 'txe_code_tr_uq');
        });
    }

    private function rules(): void
    {
        if (Schema::hasTable('tax_engine_determination_rules')) {
            return;
        }

        Schema::create('tax_engine_determination_rules', function (Blueprint $table): void {
            $this->base($table);
            $table->string('rule_key', 60);
            $table->unsignedInteger('priority_order');
            $table->string('seller_fiscal_country', 8)->default('*');
            $table->string('ship_from_country', 8)->default('*');
            $table->string('ship_to_country', 8)->default('*');
            // Null matches every buyer type / product group.
            $table->string('buyer_type', 40)->nullable();
            $table->string('product_tax_group', 40)->nullable();
            $table->boolean('requires_oss_threshold_exceeded')->nullable();
            $table->boolean('requires_ch_mail_order_threshold_exceeded')->nullable();
            $table->boolean('requires_valid_vies')->nullable();
            // Upper bound of a consignment (EUR) for the IOSS rules; null means no bound.
            $table->decimal('max_consignment_value_eur', 12, 2)->nullable();
            $table->foreignUuid('resolved_vat_code_id')->nullable()->constrained('tax_engine_vat_codes')->nullOnDelete();
            // fixed: the rate of the resolved code; seller_country / ship_to_country: the rate of the country by the category of the product group.
            $table->string('rate_resolution', 20)->default('fixed');
            // oss_union, ioss, ch_mail_order or null.
            $table->string('regime', 20)->nullable();
            $table->json('handling_flags')->nullable();
            $table->boolean('is_active')->default(true);
            $this->audit($table);

            $table->unique(['tenant_id', 'rule_key'], 'txe_rule_key_uq');
            $table->index(['is_active', 'priority_order'], 'txe_rule_order_idx');
        });
    }

    private function ruleTranslations(): void
    {
        if (Schema::hasTable('tax_engine_rule_translations')) {
            return;
        }

        Schema::create('tax_engine_rule_translations', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('rule_id')->constrained('tax_engine_determination_rules')->cascadeOnDelete();
            $table->string('locale', 2);
            $table->string('rule_name', 200);
            // Placeholders: {seller}, {ship_from}, {ship_to}, {code}, {rate}, {natura}, {estv}.
            $table->text('explanation_template');
            $this->audit($table);

            $table->unique(['rule_id', 'locale'], 'txe_rule_tr_uq');
        });
    }

    private function settings(): void
    {
        if (Schema::hasTable('tax_engine_company_settings')) {
            return;
        }

        Schema::create('tax_engine_company_settings', function (Blueprint $table): void {
            $this->base($table);
            $table->string('fiscal_country', 2);
            $table->boolean('vies_active')->default(false);
            $table->string('vat_identification_number', 30)->nullable();
            $table->boolean('oss_voluntary_opt_in')->default(false);
            $table->boolean('ioss_registered')->default(false);
            $table->string('ioss_number', 20)->nullable();
            $table->boolean('ch_mail_order_opt_in')->default(false);
            $table->date('ch_mail_order_registered_at')->nullable();
            // Snapshots of the threshold ledger of the current calendar year (recomputed when a transaction is recorded).
            $table->decimal('eu_b2c_volume_eur_ytd', 14, 2)->default(0);
            $table->decimal('ch_mail_order_volume_chf_ytd', 14, 2)->default(0);
            $table->unsignedSmallInteger('volume_year')->nullable();
            $this->audit($table);

            $table->unique(['tenant_id'], 'txe_settings_tenant_uq');
        });
    }

    private function exchangeRates(): void
    {
        if (Schema::hasTable('tax_engine_exchange_rates')) {
            return;
        }

        Schema::create('tax_engine_exchange_rates', function (Blueprint $table): void {
            $this->base($table);
            $table->date('rate_date');
            $table->string('currency', 3);
            // ECB reference: units of the currency for one euro.
            $table->decimal('rate_per_eur', 14, 6);
            $this->audit($table);

            $table->unique(['tenant_id', 'rate_date', 'currency'], 'txe_fx_uq');
            $table->index(['currency', 'rate_date'], 'txe_fx_lookup_idx');
        });
    }

    private function transactions(): void
    {
        if (Schema::hasTable('tax_engine_cross_border_transactions')) {
            return;
        }

        Schema::create('tax_engine_cross_border_transactions', function (Blueprint $table): void {
            $this->base($table);
            $table->uuid('invoice_id')->nullable();
            $table->string('document_number', 60);
            // invoice or credit_note; a credit note stores negative amounts.
            $table->string('document_type', 12)->default('invoice');
            $table->date('transaction_date');
            $table->date('supply_date');
            $table->string('seller_country', 2);
            $table->string('ship_to_country', 2);
            $table->string('buyer_type', 40);
            $table->string('product_tax_group', 40);
            $table->string('regime', 20)->default('none');
            $table->string('vat_code', 40)->nullable();
            $table->string('tax_category', 20)->nullable();
            $table->string('sdi_natura_code_it', 10)->nullable();
            $table->string('currency', 3);
            $table->decimal('net_amount', 14, 2);
            $table->decimal('net_amount_eur', 14, 2);
            $table->decimal('net_amount_chf', 14, 2)->default(0);
            $table->decimal('vat_rate', 6, 3)->default(0);
            $table->decimal('vat_amount_eur', 14, 2)->default(0);
            $table->boolean('lipe_excluded')->default(false);
            $table->uuid('oss_return_id')->nullable();
            $this->audit($table);

            $table->index(['tenant_id', 'transaction_date'], 'txe_tx_date_idx');
            $table->index(['tenant_id', 'regime', 'transaction_date'], 'txe_tx_regime_idx');
            $table->index(['tenant_id', 'ship_to_country'], 'txe_tx_country_idx');
        });
    }

    private function xmlFiles(): void
    {
        if (Schema::hasTable('tax_engine_oss_xml_files')) {
            return;
        }

        Schema::create('tax_engine_oss_xml_files', function (Blueprint $table): void {
            $this->base($table);
            $table->string('file_name', 160);
            $table->string('schema_version', 30);
            $table->string('sha256_checksum', 64);
            $table->boolean('xsd_valid')->default(false);
            $table->json('validation_errors')->nullable();
            $table->longText('xml_payload');
            $this->audit($table);
        });
    }

    private function returns(): void
    {
        if (! Schema::hasTable('tax_engine_oss_returns')) {
            Schema::create('tax_engine_oss_returns', function (Blueprint $table): void {
                $this->base($table);
                $table->string('regime_type', 12);
                $table->string('quarter_period', 8);
                $table->date('period_start_date');
                $table->date('period_end_date');
                $table->string('member_state_of_identification', 2);
                $table->string('status', 12)->default('draft');
                $table->decimal('total_taxable_base_eur', 14, 2)->default(0);
                $table->decimal('total_oss_vat_payable_eur', 14, 2)->default(0);
                $table->unsignedInteger('transaction_count')->default(0);
                $table->uuid('exported_xml_file_id')->nullable();
                $this->audit($table);

                $table->unique(['tenant_id', 'regime_type', 'quarter_period'], 'txe_return_period_uq');
            });
        }

        if (Schema::hasTable('tax_engine_oss_return_lines')) {
            return;
        }

        Schema::create('tax_engine_oss_return_lines', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('oss_return_id')->constrained('tax_engine_oss_returns')->cascadeOnDelete();
            $table->string('country_iso2', 2);
            $table->string('tax_category', 20);
            $table->decimal('vat_rate_applied', 6, 3);
            $table->decimal('taxable_base_eur', 14, 2);
            $table->decimal('vat_amount_eur', 14, 2);
            $table->unsignedInteger('invoice_count')->default(0);
            $this->audit($table);

            $table->index(['oss_return_id', 'country_iso2'], 'txe_return_line_idx');
        });
    }
};

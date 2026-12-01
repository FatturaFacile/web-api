<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Issue #607 (Mod 361) — notary offices vertical (Italian notaries L. 89/1913 and Swiss Latin-canton notaries): the deed dossier (fascicolo istruttorio)
 * with parties, assets, instructional checklist and AML data, the immutable gap-free repertory with its yearly sequences, the electronic fulfilment
 * (MUI / Grundbuch) with the tax liquidation, the dedicated account ledger L. 147/2013 (Klientengeldkonto) with the price escrow deposits, the monthly
 * archive returns, the fee brackets and the billing documents bridged to the invoicing engine. Tenant isolation is the application level TenantScope
 * (nullable tenant_id on every row; null rows are global read-only reference data). Dialect-agnostic (SQLite and PostgreSQL).
 */
return new class extends Migration
{
    public function up(): void
    {
        $this->dossiers();
        $this->dossierDetails();
        $this->repertory();
        $this->mui();
        $this->ledger();
        $this->archiveAndBilling();
    }

    public function down(): void
    {
        foreach ([
            'notary_billing_documents', 'notary_fee_brackets', 'notary_archive_monthly_returns', 'notary_escrow_deposits', 'notary_dedicated_account_l147_movements',
            'notary_mui_submissions', 'notary_repertory_entries', 'notary_repertory_sequences', 'notary_dossier_checklist_items', 'notary_dossier_assets',
            'notary_dossier_parties', 'notary_deed_dossiers',
        ] as $table) {
            Schema::dropIfExists($table);
        }
    }

    private function base(Blueprint $table): void
    {
        $table->uuid('id')->primary();
        $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
    }

    private function dossiers(): void
    {
        if (Schema::hasTable('notary_deed_dossiers')) {
            return;
        }

        Schema::create('notary_deed_dossiers', function (Blueprint $table): void {
            $this->base($table);
            $table->string('dossier_code', 40);
            $table->string('jurisdiction', 2);
            $table->string('canton', 2)->nullable();
            $table->string('category', 40);
            $table->string('status', 24)->default('draft');
            $table->string('property_scenario', 30)->nullable();
            $table->dateTime('stipulation_at')->nullable();
            $table->string('notary_name', 160);
            $table->string('notary_code', 40);
            $table->foreignUuid('client_contact_id')->nullable()->constrained('contacts')->nullOnDelete();
            $table->boolean('client_is_withholding_agent')->default(false);
            $table->decimal('declared_value', 14, 2)->default(0);
            $table->decimal('mortgage_amount', 14, 2)->default(0);
            $table->decimal('previous_home_tax_paid', 14, 2)->default(0);
            $table->boolean('prezzo_valore')->default(false);
            $table->decimal('acquisition_price', 14, 2)->nullable();
            $table->decimal('investments', 14, 2)->nullable();
            $table->unsignedSmallInteger('holding_years')->nullable();
            // Anti money laundering (D.Lgs. 231/2007 IT, LRD CH).
            $table->string('aml_risk_level', 10)->default('low');
            $table->unsignedSmallInteger('aml_score')->default(0);
            $table->string('aml_status', 20)->default('pending');
            $table->boolean('aml_pep')->default(false);
            $table->boolean('aml_high_risk_country')->default(false);
            $table->boolean('aml_complex_structure')->default(false);
            $table->boolean('aml_identity_verified')->default(false);
            $table->decimal('aml_cash_amount', 14, 2)->default(0);
            $table->json('aml_beneficial_owners')->nullable();
            $table->json('aml_reasons')->nullable();
            $table->boolean('aml_sos_flagged')->default(false);
            $table->string('aml_sos_channel', 10)->default('none');
            $table->text('aml_sos_note')->nullable();
            $table->dateTime('aml_assessed_at')->nullable();
            $table->text('notes')->nullable();
            $table->foreignUuid('created_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'dossier_code'], 'nodos_code_uq');
            $table->index(['tenant_id', 'status'], 'nodos_status_idx');
            $table->index(['tenant_id', 'category'], 'nodos_category_idx');
        });
    }

    private function dossierDetails(): void
    {
        if (! Schema::hasTable('notary_dossier_parties')) {
            Schema::create('notary_dossier_parties', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('dossier_id')->constrained('notary_deed_dossiers')->cascadeOnDelete();
                $table->string('role', 30);
                $table->string('name', 200);
                $table->string('fiscal_code', 40)->nullable();
                $table->string('uid', 40)->nullable();
                $table->boolean('is_company')->default(false);
                $table->string('civil_status', 40)->nullable();
                $table->string('marital_regime', 20)->default('not_applicable');
                $table->boolean('is_pep')->default(false);
                $table->timestamps();
                $table->softDeletes();

                $table->index(['dossier_id', 'role'], 'nopar_role_idx');
            });
        }

        if (! Schema::hasTable('notary_dossier_assets')) {
            Schema::create('notary_dossier_assets', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('dossier_id')->constrained('notary_deed_dossiers')->cascadeOnDelete();
                $table->string('asset_type', 20);
                $table->string('description', 200)->nullable();
                $table->string('foglio', 20)->nullable();
                $table->string('particella', 20)->nullable();
                $table->string('subalterno', 20)->nullable();
                $table->string('cadastral_category', 10)->nullable();
                $table->decimal('cadastral_income', 14, 2)->nullable();
                $table->boolean('is_appurtenance')->default(false);
                $table->string('egrid', 40)->nullable();
                $table->string('grundbuch_folio', 40)->nullable();
                $table->string('zefix_uid', 20)->nullable();
                $table->decimal('declared_price', 14, 2)->default(0);
                $table->decimal('cadastral_value', 14, 2)->default(0);
                $table->timestamps();
                $table->softDeletes();

                $table->index(['dossier_id'], 'noass_dossier_idx');
            });
        }

        if (! Schema::hasTable('notary_dossier_checklist_items')) {
            Schema::create('notary_dossier_checklist_items', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('dossier_id')->constrained('notary_deed_dossiers')->cascadeOnDelete();
                $table->string('item_type', 40);
                $table->string('status', 20)->default('pending');
                $table->string('reference', 120)->nullable();
                $table->date('document_date')->nullable();
                // Payment traceability (assegni circolari / bonifici): serial number, bank, amount.
                $table->string('instrument_kind', 20)->nullable();
                $table->string('serial_number', 60)->nullable();
                $table->string('bank_name', 120)->nullable();
                $table->decimal('amount', 14, 2)->nullable();
                $table->text('notes')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['dossier_id', 'item_type'], 'nochk_type_idx');
            });
        }
    }

    private function repertory(): void
    {
        if (! Schema::hasTable('notary_repertory_sequences')) {
            Schema::create('notary_repertory_sequences', function (Blueprint $table): void {
                $this->base($table);
                $table->string('notary_code', 40);
                $table->unsignedSmallInteger('year');
                $table->string('series', 20);
                $table->unsignedInteger('last_number')->default(0);
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['tenant_id', 'notary_code', 'year', 'series'], 'noseq_scope_uq');
            });
        }

        if (! Schema::hasTable('notary_repertory_entries')) {
            Schema::create('notary_repertory_entries', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('dossier_id')->constrained('notary_deed_dossiers')->cascadeOnDelete();
                $table->string('notary_code', 40);
                $table->string('series', 20);
                $table->unsignedSmallInteger('year');
                $table->unsignedInteger('repertory_number');
                $table->unsignedInteger('collection_number')->nullable();
                $table->date('entry_date');
                $table->string('jurisdiction', 2);
                $table->string('legal_nature', 60);
                $table->text('parties_summary');
                $table->decimal('declared_value', 14, 2)->default(0);
                $table->decimal('repertory_fee', 14, 2)->default(0);
                $table->decimal('archive_tax', 14, 2)->default(0);
                $table->decimal('cassa_contribution', 14, 2)->default(0);
                $table->decimal('cantonal_duties', 14, 2)->default(0);
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['tenant_id', 'notary_code', 'series', 'year', 'repertory_number'], 'norep_number_uq');
                $table->unique(['dossier_id'], 'norep_dossier_uq');
                $table->index(['tenant_id', 'year', 'series'], 'norep_year_idx');
            });
        }
    }

    private function mui(): void
    {
        if (Schema::hasTable('notary_mui_submissions')) {
            return;
        }

        Schema::create('notary_mui_submissions', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('dossier_id')->constrained('notary_deed_dossiers')->cascadeOnDelete();
            $table->string('status', 24)->default('pending_generation');
            $table->string('jurisdiction', 2);
            $table->string('currency', 3);
            $table->decimal('taxable_base', 14, 2)->default(0);
            $table->decimal('registration_tax', 14, 2)->default(0);
            $table->decimal('mortgage_tax', 14, 2)->default(0);
            $table->decimal('cadastral_tax', 14, 2)->default(0);
            $table->decimal('stamp_duty', 14, 2)->default(0);
            $table->decimal('mortgage_fee', 14, 2)->default(0);
            $table->decimal('substitute_tax', 14, 2)->default(0);
            $table->decimal('first_home_credit', 14, 2)->default(0);
            $table->decimal('land_registry_fee', 14, 2)->default(0);
            $table->decimal('transfer_duty', 14, 2)->default(0);
            $table->decimal('stamp_emolument', 14, 2)->default(0);
            $table->decimal('real_estate_gain_tax', 14, 2)->default(0);
            $table->decimal('total_taxes', 14, 2)->default(0);
            $table->json('calculation')->nullable();
            $table->longText('xml_payload')->nullable();
            $table->dateTime('generated_at')->nullable();
            $table->dateTime('transmitted_at')->nullable();
            $table->string('registration_number', 60)->nullable();
            $table->date('registration_date')->nullable();
            $table->string('transcription_note_number', 60)->nullable();
            $table->date('transcription_date')->nullable();
            $table->string('conservatoria', 120)->nullable();
            $table->boolean('transcription_clean')->default(false);
            $table->string('cadastral_transfer_reference', 60)->nullable();
            $table->text('rejection_reason')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'status'], 'nomui_status_idx');
            $table->index(['dossier_id'], 'nomui_dossier_idx');
        });
    }

    private function ledger(): void
    {
        if (! Schema::hasTable('notary_dedicated_account_l147_movements')) {
            Schema::create('notary_dedicated_account_l147_movements', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('dossier_id')->constrained('notary_deed_dossiers')->cascadeOnDelete();
                $table->foreignUuid('contact_id')->nullable()->constrained('contacts')->nullOnDelete();
                $table->string('movement_type', 24);
                $table->string('bucket', 20);
                $table->string('account', 20);
                $table->string('direction', 3);
                $table->decimal('amount', 14, 2);
                $table->date('value_date');
                $table->string('bank_reference', 80)->nullable();
                $table->string('counterparty', 160)->nullable();
                $table->foreignUuid('mui_submission_id')->nullable()->constrained('notary_mui_submissions')->nullOnDelete();
                $table->foreignUuid('escrow_deposit_id')->nullable();
                $table->uuid('payment_group')->nullable();
                $table->text('notes')->nullable();
                $table->foreignUuid('created_by')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'dossier_id', 'bucket'], 'noled_dossier_idx');
                $table->index(['tenant_id', 'value_date'], 'noled_date_idx');
                $table->index(['payment_group'], 'noled_group_idx');
            });
        }

        if (! Schema::hasTable('notary_escrow_deposits')) {
            Schema::create('notary_escrow_deposits', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('dossier_id')->constrained('notary_deed_dossiers')->cascadeOnDelete();
                $table->decimal('amount', 14, 2);
                $table->string('beneficiary', 160);
                $table->string('beneficiary_iban', 34)->nullable();
                $table->string('status', 20)->default('held');
                $table->dateTime('clean_transcription_verified_at')->nullable();
                $table->dateTime('released_at')->nullable();
                $table->foreignUuid('released_by')->nullable();
                $table->decimal('interest_accrued', 14, 2)->default(0);
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'status'], 'noesc_status_idx');
                $table->index(['dossier_id'], 'noesc_dossier_idx');
            });
        }
    }

    private function archiveAndBilling(): void
    {
        if (! Schema::hasTable('notary_archive_monthly_returns')) {
            Schema::create('notary_archive_monthly_returns', function (Blueprint $table): void {
                $this->base($table);
                $table->string('notary_code', 40);
                $table->unsignedSmallInteger('year');
                $table->unsignedTinyInteger('month');
                $table->unsignedInteger('entries_count')->default(0);
                $table->decimal('total_declared_value', 14, 2)->default(0);
                $table->decimal('total_repertory_fees', 14, 2)->default(0);
                $table->decimal('total_archive_tax', 14, 2)->default(0);
                $table->decimal('total_cassa', 14, 2)->default(0);
                $table->json('series_summary')->nullable();
                $table->dateTime('generated_at');
                $table->foreignUuid('generated_by')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['tenant_id', 'notary_code', 'year', 'month'], 'noarc_period_uq');
            });
        }

        if (! Schema::hasTable('notary_fee_brackets')) {
            Schema::create('notary_fee_brackets', function (Blueprint $table): void {
                $this->base($table);
                $table->string('jurisdiction', 2);
                $table->decimal('from_value', 14, 2);
                $table->decimal('to_value', 14, 2)->nullable();
                $table->decimal('fixed_fee', 14, 2)->default(0);
                $table->decimal('percent', 8, 4)->default(0);
                $table->timestamps();
                $table->softDeletes();

                $table->index(['jurisdiction', 'from_value'], 'nofee_range_idx');
            });
        }

        if (! Schema::hasTable('notary_billing_documents')) {
            Schema::create('notary_billing_documents', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('dossier_id')->constrained('notary_deed_dossiers')->cascadeOnDelete();
                $table->string('kind', 10);
                $table->string('channel', 12);
                $table->foreignUuid('invoice_id')->nullable();
                $table->string('currency', 3);
                $table->decimal('anticipated_total', 14, 2)->default(0);
                $table->decimal('taxable_total', 14, 2)->default(0);
                $table->decimal('vat_total', 14, 2)->default(0);
                $table->decimal('withholding_total', 14, 2)->default(0);
                $table->decimal('gross_total', 14, 2)->default(0);
                $table->decimal('payable_total', 14, 2)->default(0);
                $table->json('lines')->nullable();
                $table->foreignUuid('created_by')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['dossier_id', 'kind'], 'nobil_dossier_idx');
            });
        }
    }
};

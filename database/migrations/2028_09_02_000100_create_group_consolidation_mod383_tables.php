<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Issue #629 (Mod 383) — multi-company and multi-currency group consolidation (CHF / EUR) with automatic intercompany eliminations: the consolidation
 * perimeters, the ownership tree of the group, the reporting packages (trial balances of the entities, extracted from the ledger or imported), the exchange
 * rates, the current rate translation runs with the Cumulative Translation Adjustment, the numbered elimination journals, the goodwill schedules, the
 * unrealized profit lots (inventory and fixed assets) and the audit events (OIC 17, Swiss GAAP FER 30 / CO 963-963b, IFRS 10 / IAS 21 / IAS 12 / IFRS 3).
 * Tenant isolation is the application level TenantScope; JSON columns instead of JSONB and no engine specific SQL (SQLite and PostgreSQL).
 */
return new class extends Migration
{
    public function up(): void
    {
        $this->perimeters();
        $this->nodes();
        $this->exchangeRates();
        $this->accountMappings();
        $this->packages();
        $this->translationRuns();
        $this->journals();
        $this->goodwillSchedules();
        $this->inventoryEliminations();
        $this->auditEvents();
    }

    public function down(): void
    {
        foreach ([
            'cons_audit_events', 'cons_inventory_profit_eliminations', 'cons_goodwill_schedules', 'cons_elimination_journal_lines', 'cons_elimination_journals',
            'cons_currency_translation_runs', 'cons_reporting_package_lines', 'cons_reporting_packages', 'cons_account_mappings', 'cons_exchange_rates',
            'cons_subsidiary_nodes', 'cons_perimeters',
        ] as $table) {
            Schema::dropIfExists($table);
        }
    }

    private function base(Blueprint $table): void
    {
        $table->uuid('id')->primary();
        $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
    }

    private function perimeters(): void
    {
        if (Schema::hasTable('cons_perimeters')) {
            return;
        }

        Schema::create('cons_perimeters', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('holding_tenant_id')->nullable()->constrained('tenants')->nullOnDelete();
            $table->string('code', 40);
            $table->string('name', 160);
            $table->string('presentation_currency', 3);
            $table->string('accounting_standard', 30);
            $table->unsignedSmallInteger('fiscal_year');
            $table->date('period_start');
            $table->date('period_end');
            $table->string('status', 20)->default('draft');
            $table->decimal('fx_tolerance', 20, 4)->default(1);
            $table->decimal('in_transit_tolerance', 20, 4)->default(50);
            $table->dateTime('executed_at')->nullable();
            $table->dateTime('finalized_at')->nullable();
            $table->uuid('finalized_by')->nullable();
            $table->uuid('created_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'code'], 'consper_code_uq');
            $table->index(['tenant_id', 'status'], 'consper_status_idx');
            $table->index(['tenant_id', 'fiscal_year'], 'consper_year_idx');
        });
    }

    private function nodes(): void
    {
        if (Schema::hasTable('cons_subsidiary_nodes')) {
            return;
        }

        Schema::create('cons_subsidiary_nodes', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('perimeter_id')->constrained('cons_perimeters')->cascadeOnDelete();
            $table->uuid('parent_node_id')->nullable();
            $table->string('code', 40);
            $table->string('name', 160);
            // Internal entity (a company of the platform whose ledger is read) or external one (reporting package uploaded).
            $table->foreignUuid('company_tenant_id')->nullable()->constrained('tenants')->nullOnDelete();
            $table->boolean('is_external')->default(false);
            $table->string('country', 2);
            $table->string('functional_currency', 3);
            $table->decimal('direct_ownership_pct', 8, 4)->default(100);
            $table->decimal('effective_ownership_pct', 8, 4)->default(100);
            $table->decimal('nci_pct', 8, 4)->default(0);
            $table->string('consolidation_method', 20)->default('full_100');
            $table->date('acquisition_date')->nullable();
            $table->decimal('acquisition_cost', 20, 4)->default(0);
            $table->decimal('net_equity_at_acquisition', 20, 4)->default(0);
            $table->decimal('fair_value_stepup', 20, 4)->default(0);
            $table->string('goodwill_policy', 20)->default('amortize');
            $table->unsignedTinyInteger('goodwill_amortization_years')->nullable();
            $table->decimal('tax_rate_pct', 8, 4)->default(0);
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['perimeter_id', 'code'], 'consnode_code_uq');
            $table->index(['perimeter_id', 'parent_node_id'], 'consnode_parent_idx');
            $table->index(['company_tenant_id'], 'consnode_company_idx');
        });
    }

    private function exchangeRates(): void
    {
        if (Schema::hasTable('cons_exchange_rates')) {
            return;
        }

        Schema::create('cons_exchange_rates', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('perimeter_id')->constrained('cons_perimeters')->cascadeOnDelete();
            // Historical rates are per entity (acquisition / contribution date); the others per currency.
            $table->uuid('node_id')->nullable();
            $table->string('currency', 3);
            $table->string('rate_type', 12);
            $table->decimal('rate', 18, 8);
            $table->date('rate_date')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['perimeter_id', 'currency', 'rate_type'], 'consfx_lookup_idx');
        });
    }

    private function accountMappings(): void
    {
        if (Schema::hasTable('cons_account_mappings')) {
            return;
        }

        Schema::create('cons_account_mappings', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('perimeter_id')->constrained('cons_perimeters')->cascadeOnDelete();
            $table->uuid('node_id')->nullable();
            $table->string('source_account_code', 40);
            $table->string('group_account_code', 20);
            $table->string('ic_tag', 30)->nullable();
            $table->uuid('counterparty_node_id')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['perimeter_id', 'node_id'], 'consmap_node_idx');
        });
    }

    private function packages(): void
    {
        if (! Schema::hasTable('cons_reporting_packages')) {
            Schema::create('cons_reporting_packages', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('perimeter_id')->constrained('cons_perimeters')->cascadeOnDelete();
                $table->uuid('node_id');
                $table->string('source', 12);
                $table->string('currency', 3);
                $table->string('file_name', 200)->nullable();
                $table->unsignedInteger('lines_count')->default(0);
                $table->decimal('total_debit', 20, 4)->default(0);
                $table->decimal('total_credit', 20, 4)->default(0);
                $table->boolean('is_balanced')->default(false);
                $table->dateTime('imported_at');
                $table->uuid('imported_by')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['perimeter_id', 'node_id'], 'conspkg_node_idx');
            });
        }

        if (! Schema::hasTable('cons_reporting_package_lines')) {
            Schema::create('cons_reporting_package_lines', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('package_id')->constrained('cons_reporting_packages')->cascadeOnDelete();
                $table->unsignedInteger('line_no');
                $table->string('account_code', 40);
                $table->string('account_name', 160);
                $table->string('group_account_code', 20);
                $table->string('nature', 12);
                $table->decimal('debit', 20, 4)->default(0);
                $table->decimal('credit', 20, 4)->default(0);
                $table->decimal('balance', 20, 4)->default(0);
                $table->decimal('opening_balance', 20, 4)->nullable();
                $table->uuid('counterparty_node_id')->nullable();
                $table->string('ic_tag', 30)->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['package_id', 'line_no'], 'conspkgl_order_idx');
            });
        }
    }

    private function translationRuns(): void
    {
        if (Schema::hasTable('cons_currency_translation_runs')) {
            return;
        }

        Schema::create('cons_currency_translation_runs', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('perimeter_id')->constrained('cons_perimeters')->cascadeOnDelete();
            $table->uuid('node_id');
            $table->string('local_currency', 3);
            $table->string('presentation_currency', 3);
            $table->decimal('closing_rate', 18, 8);
            $table->decimal('average_rate', 18, 8);
            $table->decimal('historical_rate', 18, 8);
            $table->decimal('opening_rate', 18, 8)->nullable();
            $table->decimal('assets_translated', 20, 4)->default(0);
            $table->decimal('liabilities_translated', 20, 4)->default(0);
            $table->decimal('equity_translated', 20, 4)->default(0);
            $table->decimal('net_income_translated', 20, 4)->default(0);
            $table->decimal('net_assets_closing', 20, 4)->default(0);
            $table->decimal('cta', 20, 4)->default(0);
            $table->json('lines');
            $table->json('opening_lines')->nullable();
            $table->dateTime('executed_at');
            $table->timestamps();
            $table->softDeletes();

            $table->index(['perimeter_id', 'node_id'], 'constr_node_idx');
        });
    }

    private function journals(): void
    {
        if (! Schema::hasTable('cons_elimination_journals')) {
            Schema::create('cons_elimination_journals', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('perimeter_id')->constrained('cons_perimeters')->cascadeOnDelete();
                $table->string('number', 30);
                $table->string('phase', 40);
                $table->string('description', 255);
                $table->string('description_key', 80)->nullable();
                $table->json('description_params')->nullable();
                $table->boolean('is_automatic')->default(true);
                $table->text('rationale')->nullable();
                $table->uuid('node_id')->nullable();
                $table->uuid('created_by')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['perimeter_id', 'phase'], 'consjrn_phase_idx');
                $table->index(['perimeter_id', 'number'], 'consjrn_number_idx');
            });
        }

        if (! Schema::hasTable('cons_elimination_journal_lines')) {
            Schema::create('cons_elimination_journal_lines', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('journal_id')->constrained('cons_elimination_journals')->cascadeOnDelete();
                $table->unsignedInteger('line_no');
                $table->string('account_code', 20);
                $table->string('account_name', 160)->nullable();
                $table->uuid('node_id')->nullable();
                $table->uuid('counterparty_node_id')->nullable();
                $table->decimal('debit', 20, 4)->default(0);
                $table->decimal('credit', 20, 4)->default(0);
                $table->decimal('fx_rate', 18, 8)->nullable();
                $table->string('formula', 500)->nullable();
                $table->string('source_ref', 120)->nullable();
                $table->boolean('is_variance')->default(false);
                $table->timestamps();
                $table->softDeletes();

                $table->index(['journal_id', 'line_no'], 'consjl_order_idx');
                $table->index(['account_code'], 'consjl_account_idx');
            });
        }
    }

    private function goodwillSchedules(): void
    {
        if (Schema::hasTable('cons_goodwill_schedules')) {
            return;
        }

        Schema::create('cons_goodwill_schedules', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('perimeter_id')->constrained('cons_perimeters')->cascadeOnDelete();
            $table->uuid('node_id');
            $table->unsignedSmallInteger('fiscal_year');
            $table->string('kind', 10);
            $table->decimal('initial_difference', 20, 4)->default(0);
            $table->decimal('fair_value_stepup', 20, 4)->default(0);
            $table->decimal('opening', 20, 4)->default(0);
            $table->decimal('amortization', 20, 4)->default(0);
            $table->decimal('impairment', 20, 4)->default(0);
            $table->decimal('accumulated_amortization', 20, 4)->default(0);
            $table->decimal('net_book_value', 20, 4)->default(0);
            $table->string('impairment_reason', 255)->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['perimeter_id', 'node_id', 'fiscal_year'], 'consgw_node_year_idx');
        });
    }

    private function inventoryEliminations(): void
    {
        if (Schema::hasTable('cons_inventory_profit_eliminations')) {
            return;
        }

        Schema::create('cons_inventory_profit_eliminations', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('perimeter_id')->constrained('cons_perimeters')->cascadeOnDelete();
            $table->string('kind', 12);
            $table->string('source', 14)->default('manual');
            $table->uuid('seller_node_id');
            $table->uuid('buyer_node_id');
            $table->string('item_reference', 160);
            $table->string('lot_reference', 160)->nullable();
            $table->decimal('original_quantity', 20, 4)->default(0);
            $table->decimal('remaining_quantity', 20, 4)->default(0);
            $table->decimal('unit_transfer_price', 20, 4)->default(0);
            $table->decimal('remaining_value', 20, 4)->default(0);
            $table->decimal('seller_carrying_value', 20, 4)->nullable();
            $table->decimal('seller_margin_pct', 8, 4)->default(0);
            $table->unsignedTinyInteger('useful_life_years')->nullable();
            $table->decimal('years_elapsed', 6, 2)->nullable();
            $table->decimal('buyer_tax_rate_pct', 8, 4)->default(0);
            $table->decimal('upi_amount', 20, 4)->default(0);
            $table->decimal('dta_amount', 20, 4)->default(0);
            $table->decimal('depreciation_adjustment', 20, 4)->default(0);
            $table->timestamps();
            $table->softDeletes();

            $table->index(['perimeter_id', 'kind'], 'consupi_kind_idx');
            $table->index(['perimeter_id', 'lot_reference'], 'consupi_lot_idx');
        });
    }

    private function auditEvents(): void
    {
        if (Schema::hasTable('cons_audit_events')) {
            return;
        }

        Schema::create('cons_audit_events', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('perimeter_id')->constrained('cons_perimeters')->cascadeOnDelete();
            $table->uuid('user_id')->nullable();
            $table->string('action', 60);
            $table->json('payload')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['perimeter_id', 'created_at'], 'consaud_time_idx');
        });
    }
};

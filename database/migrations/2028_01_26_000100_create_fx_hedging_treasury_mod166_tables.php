<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Issue #412 (Mod 166) — securities, FX hedging (OIC 32 / Swiss GAAP FER 27) and group treasury (cash pooling): FX derivative contracts with their
 * allocations to invoices and orders, valuations and generated accounting entries; the market rate and ESTV safe harbour tables; the securities
 * portfolio and its ledger; the group cash pool structures with participants, daily sweeps, the Hamburg scalar ledger, the quarterly interest
 * liquidations and the compliance audit trail. Tenant isolation is the application level TenantScope (nullable tenant_id on every row; null rows are
 * global read-only reference data). JSON columns instead of JSONB and no engine specific SQL (SQLite and PostgreSQL).
 */
return new class extends Migration
{
    public function up(): void
    {
        $this->marketData();
        $this->derivatives();
        $this->accounting();
        $this->securities();
        $this->cashPools();
        $this->findings();
    }

    public function down(): void
    {
        foreach ([
            'fxh_compliance_findings', 'fxh_cash_pool_liquidation_lines', 'fxh_cash_pool_liquidations', 'fxh_cash_pool_scalar_entries', 'fxh_cash_pool_sweeps',
            'fxh_cash_pool_participants', 'fxh_cash_pools', 'fxh_securities_transactions', 'fxh_securities_holdings', 'fxh_account_mappings', 'fxh_account_templates',
            'fxh_accounting_entries', 'fxh_valuations', 'fxh_contract_allocations', 'fxh_derivative_contracts', 'fxh_estv_safe_harbour_rates', 'fxh_market_rates',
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

    private function marketData(): void
    {
        if (! Schema::hasTable('fxh_market_rates')) {
            Schema::create('fxh_market_rates', function (Blueprint $table): void {
                $this->base($table);
                $table->date('rate_date');
                $table->string('base_currency', 3);
                $table->string('quote_currency', 3);
                // 0 = spot; otherwise the tenor of the forward point in days.
                $table->unsignedInteger('tenor_days')->default(0);
                $table->decimal('rate', 18, 8);
                $table->decimal('swap_points', 18, 8)->default(0);
                $table->string('source', 10);
                $table->boolean('is_manual')->default(false);
                $this->audit($table);
                $table->index(['tenant_id', 'base_currency', 'quote_currency', 'rate_date'], 'fxhrate_pair_idx');
                $table->index(['rate_date', 'tenor_days'], 'fxhrate_date_idx');
            });
        }

        if (! Schema::hasTable('fxh_estv_safe_harbour_rates')) {
            Schema::create('fxh_estv_safe_harbour_rates', function (Blueprint $table): void {
                $this->base($table);
                $table->unsignedSmallInteger('fiscal_year');
                $table->string('currency', 3);
                $table->string('direction', 24);
                $table->string('category', 20)->default('operational');
                // Minimum rate an advance to a related party must carry; maximum rate of a loan from a related party that stays deductible.
                $table->decimal('min_lending_rate', 8, 4)->nullable();
                $table->decimal('max_borrowing_rate', 8, 4)->nullable();
                $table->string('circular_reference', 160)->nullable();
                $table->string('notes', 255)->nullable();
                $this->audit($table);
                $table->unique(['tenant_id', 'fiscal_year', 'currency', 'direction', 'category'], 'fxhestv_rate_uq');
            });
        }
    }

    private function derivatives(): void
    {
        if (! Schema::hasTable('fxh_derivative_contracts')) {
            Schema::create('fxh_derivative_contracts', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('company_id')->nullable()->constrained('companies')->nullOnDelete();
                $table->string('contract_code', 40);
                $table->uuid('bank_counterparty_id')->nullable();
                $table->string('bank_counterparty_name', 160)->nullable();
                $table->string('instrument_type', 24);
                $table->string('hedge_purpose', 28);
                $table->string('buy_currency', 3);
                $table->string('sell_currency', 3);
                $table->decimal('notional_amount', 18, 2);
                $table->decimal('forward_strike_rate', 18, 8);
                $table->decimal('spot_rate_at_inception', 18, 8)->nullable();
                $table->decimal('swap_points', 18, 8)->default(0);
                $table->decimal('option_cap_rate', 18, 8)->nullable();
                $table->decimal('option_floor_rate', 18, 8)->nullable();
                $table->date('trade_date');
                $table->date('value_date');
                $table->date('maturity_date');
                $table->string('status', 24)->default('draft');
                $table->string('jurisdiction', 2);
                $table->string('reporting_currency', 3);
                $table->string('hedged_item_description', 255)->nullable();
                $table->text('hedge_documentation')->nullable();
                // Buy-currency notional allocated to commercial items and settled so far.
                $table->decimal('allocated_notional', 18, 2)->default(0);
                $table->decimal('settled_notional', 18, 2)->default(0);
                // Cumulative valuation in the reporting currency.
                $table->decimal('mark_to_market_fair_value', 18, 2)->default(0);
                $table->decimal('carrying_amount', 18, 2)->default(0);
                $table->date('last_mtm_valuation_date')->nullable();
                $table->decimal('effective_portion_mtm', 18, 2)->default(0);
                $table->decimal('ineffective_portion_mtm', 18, 2)->default(0);
                $this->audit($table);
                $table->unique(['tenant_id', 'contract_code'], 'fxhctr_code_uq');
                $table->index(['tenant_id', 'status', 'maturity_date'], 'fxhctr_status_idx');
            });
        }

        if (! Schema::hasTable('fxh_contract_allocations')) {
            Schema::create('fxh_contract_allocations', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('contract_id')->constrained('fxh_derivative_contracts')->cascadeOnDelete();
                $table->string('item_type', 20);
                $table->uuid('item_id');
                $table->string('item_reference', 60)->nullable();
                $table->string('item_currency', 3);
                $table->date('item_due_date')->nullable();
                // Amount in the currency of the item, its buy-currency equivalent of the contract and the locked-in forward rate.
                $table->decimal('allocated_amount', 18, 2);
                $table->decimal('allocated_notional', 18, 2);
                $table->decimal('locked_rate', 18, 8);
                $table->string('status', 12)->default('open');
                $table->decimal('settled_amount', 18, 2)->default(0);
                $table->date('settlement_date')->nullable();
                $table->decimal('settlement_spot_rate', 18, 8)->nullable();
                $table->decimal('hedged_value_reporting', 18, 2)->nullable();
                $table->decimal('unhedged_value_reporting', 18, 2)->nullable();
                $table->decimal('realized_result', 18, 2)->nullable();
                $this->audit($table);
                $table->index(['contract_id', 'status'], 'fxhalloc_contract_idx');
                $table->index(['tenant_id', 'item_type', 'item_id'], 'fxhalloc_item_idx');
            });
        }

        if (! Schema::hasTable('fxh_valuations')) {
            Schema::create('fxh_valuations', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('contract_id')->constrained('fxh_derivative_contracts')->cascadeOnDelete();
                $table->date('valuation_date');
                $table->decimal('spot_rate', 18, 8);
                $table->decimal('forward_rate', 18, 8);
                $table->decimal('discount_factor', 12, 8);
                $table->decimal('fair_value_sell_currency', 18, 2);
                $table->decimal('fair_value', 18, 2);
                $table->decimal('carrying_amount', 18, 2);
                $table->decimal('hypothetical_fair_value', 18, 2);
                $table->decimal('effective_portion', 18, 2);
                $table->decimal('ineffective_portion', 18, 2);
                $table->decimal('offset_ratio', 10, 2)->nullable();
                $table->boolean('within_corridor')->nullable();
                $table->boolean('market_observable')->default(true);
                $table->string('hierarchy_level', 10);
                $table->string('reporting_currency', 3);
                $this->audit($table);
                $table->index(['tenant_id', 'contract_id', 'valuation_date'], 'fxhval_contract_idx');
            });
        }
    }

    private function accounting(): void
    {
        if (! Schema::hasTable('fxh_accounting_entries')) {
            Schema::create('fxh_accounting_entries', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('contract_id')->constrained('fxh_derivative_contracts')->cascadeOnDelete();
                $table->uuid('allocation_id')->nullable();
                $table->uuid('valuation_id')->nullable();
                $table->string('event_type', 16);
                $table->date('entry_date');
                $table->string('standard', 10);
                $table->string('jurisdiction', 2);
                $table->string('description', 255);
                $table->json('lines');
                $table->decimal('total_amount', 18, 2)->default(0);
                $table->string('status', 12)->default('proposed');
                $table->uuid('journal_entry_id')->nullable();
                $table->timestamp('posted_at')->nullable();
                $this->audit($table);
                $table->index(['tenant_id', 'contract_id', 'status'], 'fxhentry_contract_idx');
            });
        }

        if (! Schema::hasTable('fxh_account_templates')) {
            Schema::create('fxh_account_templates', function (Blueprint $table): void {
                $this->base($table);
                $table->string('jurisdiction', 2);
                $table->string('role', 40);
                $table->string('statement_reference', 60);
                $table->string('suggested_code', 20);
                $table->string('label_key', 80);
                $this->audit($table);
                $table->unique(['jurisdiction', 'role'], 'fxhtpl_role_uq');
                $table->index(['tenant_id', 'jurisdiction'], 'fxhtpl_tenant_idx');
            });
        }

        if (! Schema::hasTable('fxh_account_mappings')) {
            Schema::create('fxh_account_mappings', function (Blueprint $table): void {
                $this->base($table);
                $table->string('role', 40);
                $table->foreignUuid('account_id')->constrained('chart_of_accounts')->cascadeOnDelete();
                $this->audit($table);
                $table->unique(['tenant_id', 'role'], 'fxhmap_role_uq');
            });
        }
    }

    private function securities(): void
    {
        if (! Schema::hasTable('fxh_securities_holdings')) {
            Schema::create('fxh_securities_holdings', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('company_id')->nullable()->constrained('companies')->nullOnDelete();
                $table->foreignUuid('custody_bank_account_id')->nullable()->constrained('bank_accounts')->nullOnDelete();
                $table->string('isin_code', 12);
                $table->string('security_name', 160);
                $table->string('issuer_name', 160)->nullable();
                $table->string('currency', 3);
                $table->string('asset_class', 24);
                $table->decimal('quantity_nominal', 18, 4)->default(0);
                $table->decimal('average_purchase_price', 18, 6)->default(0);
                $table->decimal('current_market_price', 18, 6)->default(0);
                $table->date('price_date')->nullable();
                $table->decimal('accrued_coupon_rateo', 18, 2)->default(0);
                $table->decimal('coupon_rate', 8, 4)->nullable();
                $table->string('coupon_frequency', 16)->default('none');
                $table->date('purchase_date')->nullable();
                $table->date('maturity_date')->nullable();
                $table->decimal('unrealized_pnl', 18, 2)->default(0);
                $table->decimal('realized_pnl', 18, 2)->default(0);
                $table->decimal('income_received', 18, 2)->default(0);
                $table->string('status', 12)->default('open');
                $this->audit($table);
                $table->index(['tenant_id', 'isin_code'], 'fxhsec_isin_idx');
                $table->index(['tenant_id', 'asset_class', 'status'], 'fxhsec_class_idx');
            });
        }

        if (! Schema::hasTable('fxh_securities_transactions')) {
            Schema::create('fxh_securities_transactions', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('holding_id')->constrained('fxh_securities_holdings')->cascadeOnDelete();
                $table->string('transaction_type', 24);
                $table->date('trade_date');
                $table->decimal('quantity', 18, 4)->default(0);
                $table->decimal('price', 18, 6)->default(0);
                $table->decimal('gross_amount', 18, 2)->default(0);
                $table->decimal('fees', 18, 2)->default(0);
                $table->decimal('accrued_interest', 18, 2)->default(0);
                $table->decimal('withholding_tax', 18, 2)->default(0);
                $table->decimal('net_amount', 18, 2)->default(0);
                $table->decimal('realized_pnl', 18, 2)->default(0);
                $table->string('notes', 255)->nullable();
                $this->audit($table);
                $table->index(['tenant_id', 'holding_id', 'trade_date'], 'fxhsectx_holding_idx');
            });
        }
    }

    private function cashPools(): void
    {
        if (! Schema::hasTable('fxh_cash_pools')) {
            Schema::create('fxh_cash_pools', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('group_holding_company_id')->constrained('companies')->cascadeOnDelete();
                $table->string('pool_code', 40);
                $table->string('pool_name', 160);
                $table->string('currency', 3);
                $table->foreignUuid('header_master_account_id')->constrained('bank_accounts')->cascadeOnDelete();
                $table->string('pooling_type', 28);
                $table->decimal('target_balance_amount', 18, 2)->default(0);
                $table->json('intercompany_lending_rate_rule');
                $table->json('intercompany_borrowing_rate_rule');
                $table->string('day_count_convention', 12)->default('act_360');
                $table->json('quarter_liquidation_schedule')->nullable();
                $table->string('safe_harbour_enforcement', 8)->default('warn');
                $table->string('status', 12)->default('draft');
                $this->audit($table);
                $table->unique(['tenant_id', 'pool_code'], 'fxhpool_code_uq');
            });
        }

        if (! Schema::hasTable('fxh_cash_pool_participants')) {
            Schema::create('fxh_cash_pool_participants', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('pool_id')->constrained('fxh_cash_pools')->cascadeOnDelete();
                $table->foreignUuid('subsidiary_company_id')->constrained('companies')->cascadeOnDelete();
                $table->foreignUuid('subsidiary_bank_account_id')->constrained('bank_accounts')->cascadeOnDelete();
                // Ledger account of the intercompany current account of the participant.
                $table->uuid('intercompany_current_account_id')->nullable();
                $table->string('jurisdiction', 2);
                $table->decimal('target_floor', 18, 2)->nullable();
                $table->decimal('target_ceiling', 18, 2)->nullable();
                $table->boolean('is_active')->default(true);
                $this->audit($table);
                $table->unique(['pool_id', 'subsidiary_bank_account_id'], 'fxhpart_account_uq');
                $table->index(['tenant_id', 'pool_id'], 'fxhpart_pool_idx');
            });
        }

        if (! Schema::hasTable('fxh_cash_pool_sweeps')) {
            Schema::create('fxh_cash_pool_sweeps', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('pool_id')->constrained('fxh_cash_pools')->cascadeOnDelete();
                $table->foreignUuid('participant_id')->constrained('fxh_cash_pool_participants')->cascadeOnDelete();
                $table->uuid('run_id');
                $table->date('sweep_date');
                $table->string('status', 12);
                $table->string('direction', 12);
                $table->boolean('is_virtual')->default(false);
                $table->decimal('balance_before', 18, 2);
                $table->decimal('transfer_amount', 18, 2);
                $table->decimal('balance_after', 18, 2);
                $table->decimal('applied_rate', 10, 4)->nullable();
                $table->string('safe_harbour_status', 16)->default('not_applicable');
                $this->audit($table);
                $table->index(['tenant_id', 'pool_id', 'sweep_date'], 'fxhsweep_pool_idx');
                $table->index(['run_id'], 'fxhsweep_run_idx');
            });
        }

        if (! Schema::hasTable('fxh_cash_pool_scalar_entries')) {
            Schema::create('fxh_cash_pool_scalar_entries', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('pool_id')->constrained('fxh_cash_pools')->cascadeOnDelete();
                $table->foreignUuid('participant_id')->constrained('fxh_cash_pool_participants')->cascadeOnDelete();
                $table->uuid('sweep_id')->nullable();
                $table->date('value_date');
                $table->decimal('movement_amount', 18, 2);
                $table->decimal('balance_after', 18, 2);
                $table->string('entry_type', 16)->default('sweep');
                $this->audit($table);
                $table->index(['tenant_id', 'participant_id', 'value_date'], 'fxhscalar_part_idx');
            });
        }

        if (! Schema::hasTable('fxh_cash_pool_liquidations')) {
            Schema::create('fxh_cash_pool_liquidations', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('pool_id')->constrained('fxh_cash_pools')->cascadeOnDelete();
                $table->unsignedSmallInteger('fiscal_year');
                $table->unsignedTinyInteger('quarter');
                $table->date('period_start');
                $table->date('period_end');
                $table->string('status', 12);
                $table->decimal('total_credit_interest', 18, 2)->default(0);
                $table->decimal('total_debit_interest', 18, 2)->default(0);
                $table->unsignedInteger('safe_harbour_breaches')->default(0);
                $table->uuid('journal_entry_id')->nullable();
                $table->timestamp('posted_at')->nullable();
                $this->audit($table);
                $table->index(['tenant_id', 'pool_id', 'fiscal_year', 'quarter'], 'fxhliq_period_idx');
            });
        }

        if (! Schema::hasTable('fxh_cash_pool_liquidation_lines')) {
            Schema::create('fxh_cash_pool_liquidation_lines', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('liquidation_id')->constrained('fxh_cash_pool_liquidations')->cascadeOnDelete();
                $table->foreignUuid('participant_id')->constrained('fxh_cash_pool_participants')->cascadeOnDelete();
                $table->decimal('creditor_numbers', 24, 4)->default(0);
                $table->decimal('debtor_numbers', 24, 4)->default(0);
                $table->decimal('credit_rate', 10, 4)->default(0);
                $table->decimal('debit_rate', 10, 4)->default(0);
                $table->decimal('credit_interest', 18, 2)->default(0);
                $table->decimal('debit_interest', 18, 2)->default(0);
                $table->decimal('net_interest', 18, 2)->default(0);
                $table->decimal('withholding_tax_amount', 18, 2)->default(0);
                $table->string('note_type', 12);
                $table->string('note_number', 60);
                $table->string('safe_harbour_status', 16)->default('not_applicable');
                $table->json('safe_harbour_detail')->nullable();
                $this->audit($table);
                $table->index(['tenant_id', 'liquidation_id'], 'fxhliqline_liq_idx');
            });
        }
    }

    private function findings(): void
    {
        if (Schema::hasTable('fxh_compliance_findings')) {
            return;
        }

        Schema::create('fxh_compliance_findings', function (Blueprint $table): void {
            $this->base($table);
            $table->string('subject_type', 40);
            $table->uuid('subject_id');
            $table->string('rule', 40);
            $table->string('status', 16);
            $table->decimal('applied_rate', 10, 4)->nullable();
            $table->decimal('reference_rate', 10, 4)->nullable();
            $table->decimal('delta', 10, 4)->nullable();
            $table->decimal('hidden_distribution_base', 18, 2)->default(0);
            $table->decimal('withholding_tax_amount', 18, 2)->default(0);
            $table->boolean('blocked')->default(false);
            $table->json('detail')->nullable();
            $this->audit($table);
            $table->index(['tenant_id', 'subject_type', 'subject_id'], 'fxhfind_subject_idx');
        });
    }
};

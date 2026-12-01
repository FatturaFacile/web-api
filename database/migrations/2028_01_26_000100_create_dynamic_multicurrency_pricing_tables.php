<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Issue #455 — dynamic multi-currency price lists (CHF / EUR / USD / GBP): rounding profiles (Swiss 5 Rappen, psychological, industrial and
 * tiered rounding), price lists pegged to a base price list or to the cost with an FX rate, markup and minimum margin, their items, the FX pegging
 * corridor with the breach proposals of the guided bulk repricing, and the margin protection alerts of quotes and sales orders.
 *
 * Tenant isolation is the application level TenantScope (nullable tenant_id on every row; null rows are global read-only reference data such as the
 * default rounding profiles). JSON columns instead of JSONB and no engine specific SQL (SQLite and PostgreSQL). FX rates are DECIMAL(19,6), unit
 * prices and costs DECIMAL(19,4), percentages DECIMAL(8,4).
 */
return new class extends Migration
{
    public function up(): void
    {
        $this->roundingProfiles();
        $this->priceLists();
        $this->priceListItems();
        $this->corridorRules();
        $this->breachProposals();
        $this->marginAlerts();
    }

    public function down(): void
    {
        foreach (['margin_guard_alerts', 'fx_corridor_breach_proposals', 'fx_corridor_rules', 'currency_price_list_items', 'currency_price_lists', 'rounding_profiles'] as $table) {
            Schema::dropIfExists($table);
        }
    }

    private function base(Blueprint $table): void
    {
        $table->uuid('id')->primary();
        $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
    }

    private function roundingProfiles(): void
    {
        if (Schema::hasTable('rounding_profiles')) {
            return;
        }

        Schema::create('rounding_profiles', function (Blueprint $table): void {
            $this->base($table);
            $table->string('code', 40);
            // Translation key of a seeded profile (FXP.ROUNDING.<code>); a profile created by a user carries its own name.
            $table->string('name_key', 160)->nullable();
            $table->string('name', 160)->nullable();
            // CHF, EUR, USD, GBP or * (any currency).
            $table->string('currency_code', 3)->default('*');
            $table->string('strategy', 30);
            $table->string('direction', 10)->default('NEAREST');
            $table->decimal('step_value', 19, 4)->nullable();
            $table->unsignedTinyInteger('decimal_places')->default(2);
            // Tier rules by price magnitude: [{from, to, strategy, step_value?, decimal_places?}] (from inclusive, to exclusive).
            $table->json('price_tiers')->nullable();
            $table->boolean('is_default')->default(false);
            $table->boolean('is_active')->default(true);
            $table->uuid('created_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'code'], 'fxrp_code_idx');
            $table->index(['tenant_id', 'currency_code', 'is_active'], 'fxrp_currency_idx');
        });
    }

    private function priceLists(): void
    {
        if (Schema::hasTable('currency_price_lists')) {
            return;
        }

        Schema::create('currency_price_lists', function (Blueprint $table): void {
            $this->base($table);
            $table->string('code', 40);
            $table->string('name_key', 160)->nullable();
            $table->string('name', 160)->nullable();
            $table->foreignUuid('base_price_list_id')->nullable()->constrained('price_lists')->nullOnDelete();
            $table->string('peg_source_type', 30);
            $table->string('base_currency', 3);
            $table->string('target_currency', 3);
            $table->decimal('pegged_fx_rate', 19, 6);
            $table->string('fx_source', 10);
            $table->decimal('markup_percentage', 8, 4)->default(0);
            $table->foreignUuid('rounding_profile_id')->nullable()->constrained('rounding_profiles')->nullOnDelete();
            $table->decimal('min_margin_percentage', 8, 4)->nullable();
            $table->boolean('fx_clause_enabled')->default(false);
            $table->decimal('fx_clause_threshold_pct', 8, 4)->nullable();
            $table->string('fx_clause_template_key', 120)->nullable();
            $table->date('valid_from')->nullable();
            $table->date('valid_to')->nullable();
            $table->boolean('is_active')->default(true);
            // The standard price list the items are published to, so quotes and orders price from the pegged prices (see PriceListPublisher).
            $table->foreignUuid('published_price_list_id')->nullable()->constrained('price_lists')->nullOnDelete();
            $table->timestamp('last_repriced_at')->nullable();
            $table->uuid('created_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'code'], 'fxpl_code_idx');
            $table->index(['tenant_id', 'target_currency', 'is_active'], 'fxpl_target_idx');
        });
    }

    private function priceListItems(): void
    {
        if (Schema::hasTable('currency_price_list_items')) {
            return;
        }

        Schema::create('currency_price_list_items', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('currency_price_list_id')->constrained('currency_price_lists')->cascadeOnDelete();
            $table->foreignUuid('product_id')->constrained('products')->cascadeOnDelete();
            $table->decimal('unit_price', 19, 4);
            $table->decimal('calculated_raw_price', 19, 4)->nullable();
            $table->boolean('is_manual_override')->default(false);
            $table->decimal('min_margin_override_pct', 8, 4)->nullable();
            $table->decimal('last_synced_fx_rate', 19, 6)->nullable();
            $table->timestamp('last_synced_at')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['currency_price_list_id', 'product_id'], 'fxpli_list_product_idx');
            $table->index(['tenant_id', 'product_id'], 'fxpli_product_idx');
        });
    }

    private function corridorRules(): void
    {
        if (Schema::hasTable('fx_corridor_rules')) {
            return;
        }

        Schema::create('fx_corridor_rules', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('currency_price_list_id')->constrained('currency_price_lists')->cascadeOnDelete();
            $table->decimal('reference_fx_rate', 19, 6);
            $table->decimal('lower_tolerance_pct', 8, 4);
            $table->decimal('upper_tolerance_pct', 8, 4);
            $table->unsignedSmallInteger('consecutive_breach_days_threshold')->default(3);
            $table->unsignedSmallInteger('current_breach_streak_days')->default(0);
            $table->string('last_breach_direction', 15)->nullable();
            $table->timestamp('last_evaluated_at')->nullable();
            // Effective date of the spot rate of the last evaluation: a rate is counted once, whatever the number of runs per day.
            $table->date('last_evaluated_rate_date')->nullable();
            $table->decimal('last_spot_rate', 19, 6)->nullable();
            $table->boolean('auto_propose_recalculation')->default(true);
            $table->boolean('is_active')->default(true);
            $table->timestamps();
            $table->softDeletes();

            $table->index(['currency_price_list_id'], 'fxcr_list_idx');
            $table->index(['tenant_id', 'is_active'], 'fxcr_active_idx');
        });
    }

    private function breachProposals(): void
    {
        if (Schema::hasTable('fx_corridor_breach_proposals')) {
            return;
        }

        Schema::create('fx_corridor_breach_proposals', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('currency_price_list_id')->constrained('currency_price_lists')->cascadeOnDelete();
            $table->foreignUuid('fx_corridor_rule_id')->constrained('fx_corridor_rules')->cascadeOnDelete();
            $table->decimal('detected_spot_rate', 19, 6);
            $table->decimal('reference_rate', 19, 6);
            $table->decimal('deviation_pct', 8, 4);
            $table->unsignedSmallInteger('breach_days');
            $table->string('status', 15)->default('PENDING');
            $table->decimal('proposed_new_fx_rate', 19, 6);
            $table->uuid('reviewed_by_user_id')->nullable();
            $table->timestamp('reviewed_at')->nullable();
            $table->timestamp('notified_at')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'status'], 'fxbp_status_idx');
            $table->index(['currency_price_list_id', 'status'], 'fxbp_list_status_idx');
        });
    }

    private function marginAlerts(): void
    {
        if (Schema::hasTable('margin_guard_alerts')) {
            return;
        }

        Schema::create('margin_guard_alerts', function (Blueprint $table): void {
            $this->base($table);
            $table->string('document_type', 15);
            $table->uuid('document_id');
            $table->uuid('document_line_id');
            $table->uuid('product_id')->nullable();
            $table->string('currency_code', 3);
            $table->decimal('selling_unit_price', 19, 4);
            $table->decimal('purchase_cost_original', 19, 4);
            $table->string('purchase_currency_code', 3);
            $table->decimal('spot_fx_rate_used', 19, 6);
            $table->decimal('converted_purchase_cost', 19, 4);
            $table->decimal('calculated_margin_pct', 8, 4);
            $table->decimal('required_min_margin_pct', 8, 4);
            $table->string('status', 20)->default('BLOCKED');
            $table->uuid('resolved_by_user_id')->nullable();
            $table->timestamp('resolved_at')->nullable();
            $table->text('override_reason')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'document_type', 'document_id'], 'fxma_document_idx');
            $table->index(['document_line_id'], 'fxma_line_idx');
            $table->index(['tenant_id', 'status'], 'fxma_status_idx');
        });
    }
};

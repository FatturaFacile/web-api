<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Issue #431 (Mod 185) — multi-branch management: branches / local units (REA, ZEFIX-BUR), sectional document sequences, geographic price lists, separate VAT
 * activities (Art. 36 DPR 633/72) and the branch scoping of the users. Tenant isolation is the application level TenantScope. JSON columns instead of JSONB and
 * no engine specific SQL (SQLite and PostgreSQL). The links added to the existing commercial / accounting / warehouse documents are nullable and backwards
 * compatible.
 */
return new class extends Migration
{
    /** Existing tables that receive `branch_id` and `separate_vat_activity_art36_id`. */
    private const array DOCUMENT_TABLES = ['invoices', 'sales_orders', 'delivery_notes', 'stock_movements', 'journal_entries'];

    public function up(): void
    {
        $this->vatActivities();
        $this->branches();
        $this->sequences();
        $this->priceLists();
        $this->assignments();
        $this->internalTransfers();
        $this->documentLinks();
    }

    public function down(): void
    {
        foreach (array_merge(self::DOCUMENT_TABLES, ['it_vat_register_entries']) as $table) {
            if (! Schema::hasTable($table)) {
                continue;
            }

            foreach (['branch_id', 'separate_vat_activity_art36_id'] as $column) {
                if (Schema::hasColumn($table, $column)) {
                    Schema::table($table, function (Blueprint $blueprint) use ($table, $column): void {
                        $blueprint->dropIndex($this->indexName($table, $column));
                        $blueprint->dropColumn($column);
                    });
                }
            }
        }

        if (Schema::hasTable('invoices') && Schema::hasColumn('invoices', 'transport_surcharge_amount')) {
            Schema::table('invoices', function (Blueprint $table): void {
                $table->dropColumn('transport_surcharge_amount');
            });
        }

        foreach (['art36_internal_transfers', 'user_branch_assignments', 'geographic_price_list_item_overrides', 'geographic_regional_price_lists', 'sectional_document_sequences', 'company_branch_locations', 'separate_vat_activities_art36'] as $table) {
            Schema::dropIfExists($table);
        }
    }

    private function base(Blueprint $table): void
    {
        $table->uuid('id')->primary();
        $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
    }

    private function indexName(string $table, string $column): string
    {
        return $table.'_'.$column.'_index';
    }

    private function vatActivities(): void
    {
        if (Schema::hasTable('separate_vat_activities_art36')) {
            return;
        }

        Schema::create('separate_vat_activities_art36', function (Blueprint $table): void {
            $this->base($table);
            $table->string('activity_code', 30);
            $table->string('ateco_code', 12)->nullable();
            $table->string('description', 255);
            $table->string('regime_type', 40);
            $table->decimal('pro_rata_deduction_pct', 5, 2)->default(100);
            $table->boolean('is_main_activity')->default(false);
            $table->boolean('is_active')->default(true);
            $table->uuid('created_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'activity_code'], 'sva36_activity_code_uq');
            $table->index(['tenant_id', 'is_active'], 'sva36_active_idx');
        });
    }

    private function branches(): void
    {
        if (Schema::hasTable('company_branch_locations')) {
            return;
        }

        Schema::create('company_branch_locations', function (Blueprint $table): void {
            $this->base($table);
            $table->string('branch_code', 30);
            $table->string('name', 200);
            $table->string('branch_type', 60);
            // Swiss compliance: BUR / REE establishment (UST/BFS), ZEFIX branch UID, canton, language of the documents, QR-IBAN.
            $table->string('bur_ree_establishment_id', 30)->nullable();
            $table->string('zefix_branch_uid', 20)->nullable();
            $table->string('canton_code', 2)->nullable();
            $table->string('default_language', 2)->default('it');
            $table->string('qr_iban', 34)->nullable();
            $table->uuid('bank_account_id')->nullable();
            // Italian compliance: REA office province and number of the local unit (unità locale), separate VAT activity of Art. 36.
            $table->string('rea_office_province', 2)->nullable();
            $table->string('rea_local_unit_number', 20)->nullable();
            $table->foreignUuid('separate_vat_activity_art36_id')->nullable()->constrained('separate_vat_activities_art36')->nullOnDelete();
            // Operations and branding.
            $table->uuid('default_warehouse_id')->nullable();
            $table->uuid('default_bank_account_id')->nullable();
            $table->uuid('default_geo_price_list_id')->nullable();
            $table->string('address_street', 200)->nullable();
            $table->string('address_city', 120)->nullable();
            $table->string('address_postal_code', 12)->nullable();
            $table->string('address_country', 2)->default('IT');
            $table->text('letterhead_header_html')->nullable();
            $table->text('letterhead_footer_html')->nullable();
            $table->uuid('logo_media_id')->nullable();
            $table->boolean('is_active')->default(true);
            $table->boolean('is_headquarters')->default(false);
            $table->uuid('created_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'branch_code'], 'cbl_branch_code_uq');
            $table->index(['tenant_id', 'is_active'], 'cbl_active_idx');
            $table->index(['tenant_id', 'address_country'], 'cbl_country_idx');
        });
    }

    private function sequences(): void
    {
        if (Schema::hasTable('sectional_document_sequences')) {
            return;
        }

        Schema::create('sectional_document_sequences', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('branch_id')->constrained('company_branch_locations')->cascadeOnDelete();
            $table->foreignUuid('separate_vat_activity_art36_id')->nullable()->constrained('separate_vat_activities_art36')->nullOnDelete();
            $table->string('document_type', 40);
            $table->unsignedSmallInteger('fiscal_year');
            $table->string('prefix_pattern', 120);
            $table->unsignedTinyInteger('padding_length')->default(4);
            $table->unsignedBigInteger('current_last_number')->default(0);
            $table->date('last_issued_document_date')->nullable();
            $table->boolean('strict_chronological_lock')->default(true);
            $table->string('sdi_series_code', 20)->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'branch_id', 'document_type', 'fiscal_year', 'prefix_pattern'], 'sds_sequence_uq');
            $table->index(['tenant_id', 'branch_id', 'document_type', 'fiscal_year'], 'sds_lookup_idx');
        });
    }

    private function priceLists(): void
    {
        if (! Schema::hasTable('geographic_regional_price_lists')) {
            Schema::create('geographic_regional_price_lists', function (Blueprint $table): void {
                $this->base($table);
                $table->string('code', 30);
                $table->string('name', 200);
                $table->string('currency_code', 3)->default('CHF');
                $table->uuid('base_price_list_id')->nullable();
                // Target cantons, Italian regions / provinces, countries and the ids of the emitting branches: {"countries": [], "cantons": [], "regions": [], "provinces": [], "branch_ids": []}.
                $table->json('region_canton_or_branch_list')->nullable();
                $table->decimal('regional_markup_or_discount_pct', 7, 2)->default(0);
                $table->string('transport_zone_surcharge_type', 20)->default('Fixed');
                $table->decimal('transport_zone_surcharge_value', 14, 4)->default(0);
                $table->json('transport_zone_weight_tiers')->nullable();
                $table->integer('priority')->default(100);
                $table->date('valid_from')->nullable();
                $table->date('valid_to')->nullable();
                $table->boolean('is_active')->default(true);
                $table->uuid('created_by')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['tenant_id', 'code'], 'grpl_code_uq');
                $table->index(['tenant_id', 'is_active', 'priority'], 'grpl_resolve_idx');
            });
        }

        if (! Schema::hasTable('geographic_price_list_item_overrides')) {
            Schema::create('geographic_price_list_item_overrides', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('geo_price_list_id')->constrained('geographic_regional_price_lists')->cascadeOnDelete();
                $table->uuid('product_id');
                $table->decimal('override_unit_price', 14, 4);
                $table->decimal('min_quantity', 14, 4)->default(1);
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['geo_price_list_id', 'product_id', 'min_quantity'], 'gplio_item_uq');
                $table->index(['tenant_id', 'product_id'], 'gplio_product_idx');
            });
        }
    }

    private function assignments(): void
    {
        if (Schema::hasTable('user_branch_assignments')) {
            return;
        }

        Schema::create('user_branch_assignments', function (Blueprint $table): void {
            $this->base($table);
            $table->uuid('user_id');
            // Null for the "all branches" grant of management and accounting users.
            $table->foreignUuid('branch_id')->nullable()->constrained('company_branch_locations')->cascadeOnDelete();
            $table->boolean('is_default_branch')->default(false);
            $table->boolean('can_view_all_branches')->default(false);
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'user_id', 'branch_id'], 'uba_assignment_uq');
            $table->index(['tenant_id', 'user_id'], 'uba_user_idx');
        });
    }

    private function internalTransfers(): void
    {
        if (Schema::hasTable('art36_internal_transfers')) {
            return;
        }

        Schema::create('art36_internal_transfers', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('from_activity_id')->constrained('separate_vat_activities_art36')->restrictOnDelete();
            $table->foreignUuid('to_activity_id')->constrained('separate_vat_activities_art36')->restrictOnDelete();
            $table->foreignUuid('branch_id')->nullable()->constrained('company_branch_locations')->nullOnDelete();
            $table->foreignUuid('sequence_id')->nullable()->constrained('sectional_document_sequences')->nullOnDelete();
            $table->string('document_number', 60);
            $table->date('transfer_date');
            $table->string('description', 255);
            $table->decimal('taxable_amount', 15, 2);
            $table->decimal('vat_rate', 5, 2);
            $table->decimal('vat_amount', 15, 2);
            $table->decimal('deduction_percentage', 5, 2);
            $table->decimal('deductible_vat', 15, 2);
            $table->uuid('sales_register_entry_id')->nullable();
            $table->uuid('purchase_register_entry_id')->nullable();
            $table->uuid('created_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'document_number'], 'a36it_document_number_uq');
            $table->index(['tenant_id', 'transfer_date'], 'a36it_date_idx');
        });
    }

    private function documentLinks(): void
    {
        foreach (array_merge(self::DOCUMENT_TABLES, ['it_vat_register_entries']) as $table) {
            if (! Schema::hasTable($table)) {
                continue;
            }

            Schema::table($table, function (Blueprint $blueprint) use ($table): void {
                if (! Schema::hasColumn($table, 'branch_id')) {
                    $blueprint->uuid('branch_id')->nullable()->index();
                }

                if (! Schema::hasColumn($table, 'separate_vat_activity_art36_id')) {
                    $blueprint->uuid('separate_vat_activity_art36_id')->nullable()->index();
                }
            });
        }

        if (Schema::hasTable('invoices') && ! Schema::hasColumn('invoices', 'transport_surcharge_amount')) {
            Schema::table('invoices', function (Blueprint $table): void {
                $table->decimal('transport_surcharge_amount', 15, 2)->default(0);
            });
        }
    }
};

<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Schema;

/**
 * Mod 205 — universal supplier price list importer, virtual ETIM catalogue and multi-supplier price comparison (Issue #451).
 *
 * `external_catalog_items` is the staging catalogue (5M+ rows): on PostgreSQL it is hash-partitioned by tenant (16 partitions, so every
 * tenant-scoped query prunes to one partition) and carries pg_trgm GIN indexes for the substring search; on SQLite (local development and
 * tests) it is a plain table with the same columns and the same B-Tree indexes. Rows of the other tables never reference it with a
 * foreign key: a partitioned table can only be referenced through a key that contains the partition column.
 */
return new class extends Migration
{
    private const string ITEMS = 'external_catalog_items';

    private const int PARTITIONS = 16;

    public function up(): void
    {
        $this->createImports();
        $this->createItems();
        $this->createDiscountMatrices();
        $this->createDiffReports();
    }

    public function down(): void
    {
        Schema::dropIfExists('catalog_price_diff_items');
        Schema::dropIfExists('catalog_price_diff_reports');
        Schema::dropIfExists('supplier_discount_matrices');

        if ($this->isPostgres()) {
            for ($index = 0; $index < self::PARTITIONS; $index++) {
                DB::statement('DROP TABLE IF EXISTS '.self::ITEMS.'_p'.$index);
            }
        }

        Schema::dropIfExists(self::ITEMS);
        Schema::dropIfExists('supplier_catalog_imports');
    }

    private function createImports(): void
    {
        if (Schema::hasTable('supplier_catalog_imports')) {
            return;
        }

        Schema::create('supplier_catalog_imports', function (Blueprint $table): void {
            $this->tenant($table);
            $table->foreignUuid('supplier_id')->constrained('suppliers')->cascadeOnDelete();
            $table->string('format', 20);
            $table->string('detected_format', 20)->nullable();
            $table->string('status', 20)->default('pending');
            $table->string('file_name', 255);
            $table->string('file_path', 500);
            $table->unsignedBigInteger('file_size')->default(0);
            $table->string('charset', 20)->nullable();
            $table->string('currency', 3)->default('EUR');
            $table->decimal('diff_threshold', 6, 2)->default(5);
            $table->jsonb('mapping')->nullable();
            $table->jsonb('options')->nullable();
            $table->unsignedBigInteger('total_rows')->nullable();
            $table->unsignedBigInteger('processed_rows')->default(0);
            $table->unsignedBigInteger('inserted_rows')->default(0);
            $table->unsignedBigInteger('updated_rows')->default(0);
            $table->unsignedBigInteger('skipped_rows')->default(0);
            $table->unsignedBigInteger('error_rows')->default(0);
            $table->jsonb('error_log')->nullable();
            $table->text('error_summary')->nullable();
            $table->uuid('diff_report_id')->nullable();
            $table->timestamp('started_at')->nullable();
            $table->timestamp('finished_at')->nullable();
            $table->uuid('created_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'supplier_id', 'status'], 'scimp_supplier_status_idx');
            $table->index(['tenant_id', 'created_at'], 'scimp_created_idx');
        });
    }

    private function createItems(): void
    {
        if (Schema::hasTable(self::ITEMS)) {
            return;
        }

        Schema::create(self::ITEMS, function (Blueprint $table): void {
            $table->uuid('id');
            $table->uuid('tenant_id')->nullable();
            $table->uuid('supplier_id');
            $table->uuid('import_id')->nullable();
            $table->string('supplier_sku', 80);
            $table->string('manufacturer_code', 80)->nullable();
            $table->string('mpn_key', 80)->nullable();
            $table->string('manufacturer_name', 120)->nullable();
            $table->string('ean_gtin', 14)->nullable();
            $table->string('etim_class_code', 16)->nullable();
            $table->string('etim_version', 16)->nullable();
            $table->jsonb('etim_features')->nullable();
            $table->string('merchandise_group_code', 40)->nullable();
            $table->string('short_description', 500)->nullable();
            $table->text('long_description')->nullable();
            $table->string('unit_of_measure', 10)->nullable();
            $table->unsignedSmallInteger('price_unit_multiplier')->default(1);
            $table->decimal('list_price', 15, 4)->default(0);
            $table->decimal('net_price_cached', 15, 4)->default(0);
            $table->boolean('is_net_price')->default(false);
            $table->string('currency', 3)->default('EUR');
            $table->decimal('vat_rate', 5, 2)->nullable();
            $table->string('discount_family_code', 40)->nullable();
            $table->decimal('applied_discount_1', 7, 3)->default(0);
            $table->decimal('applied_discount_2', 7, 3)->default(0);
            $table->decimal('applied_discount_3', 7, 3)->default(0);
            $table->decimal('moq', 12, 3)->default(1);
            $table->decimal('order_multiple', 12, 3)->default(1);
            $table->unsignedSmallInteger('lead_time_days')->nullable();
            $table->string('availability_status', 20)->nullable();
            $table->decimal('stock_quantity_supplier', 14, 3)->nullable();
            $table->jsonb('image_urls')->nullable();
            $table->jsonb('datasheet_urls')->nullable();
            $table->jsonb('raw_attributes')->nullable();
            $table->date('valid_from')->nullable();
            $table->date('valid_until')->nullable();
            $table->timestamp('last_imported_at')->nullable();
            $table->uuid('promoted_product_id')->nullable();
            $table->timestamps();
            $table->softDeletes();

            if (! $this->isPostgres()) {
                $table->primary('id');
                $table->foreign('tenant_id')->references('id')->on('tenants')->cascadeOnDelete();
            }
        });

        if ($this->isPostgres()) {
            $this->partition();
        }

        Schema::table(self::ITEMS, function (Blueprint $table): void {
            $table->unique(['tenant_id', 'supplier_id', 'supplier_sku'], 'extcat_sku_uq');
            $table->index(['tenant_id', 'ean_gtin'], 'extcat_ean_idx');
            $table->index(['tenant_id', 'manufacturer_code'], 'extcat_mpn_idx');
            $table->index(['tenant_id', 'mpn_key'], 'extcat_mpnkey_idx');
            $table->index(['tenant_id', 'etim_class_code'], 'extcat_etim_idx');
            $table->index(['tenant_id', 'merchandise_group_code'], 'extcat_group_idx');
            $table->index(['tenant_id', 'import_id'], 'extcat_import_idx');
            $table->index(['tenant_id', 'promoted_product_id'], 'extcat_promoted_idx');
        });

        if ($this->isPostgres()) {
            $this->postgresSearchIndexes();
        }
    }

    /**
     * Replaces the plain table by its hash-partitioned twin (same columns). The key of the table is the unique index
     * (tenant_id, id): a primary key would force tenant_id to be NOT NULL, which the repository tenancy rules forbid.
     */
    private function partition(): void
    {
        $plain = self::ITEMS.'_plain';

        DB::statement('ALTER TABLE '.self::ITEMS.' RENAME TO '.$plain);
        DB::statement('CREATE TABLE '.self::ITEMS.' (LIKE '.$plain.' INCLUDING DEFAULTS) PARTITION BY HASH (tenant_id)');
        DB::statement('DROP TABLE '.$plain);

        for ($index = 0; $index < self::PARTITIONS; $index++) {
            DB::statement(sprintf(
                'CREATE TABLE %1$s_p%2$d PARTITION OF %1$s FOR VALUES WITH (MODULUS %3$d, REMAINDER %2$d)',
                self::ITEMS,
                $index,
                self::PARTITIONS,
            ));
        }

        Schema::table(self::ITEMS, function (Blueprint $table): void {
            $table->unique(['tenant_id', 'id'], 'extcat_id_uq');
            $table->foreign('tenant_id', 'extcat_tenant_fk')->references('id')->on('tenants')->cascadeOnDelete();
        });
    }

    /**
     * Trigram indexes on the lower-cased text columns serve `LOWER(column) LIKE '%term%'` (the portable spelling the search uses);
     * the GIN index on the ETIM features serves the technical attribute filters.
     */
    private function postgresSearchIndexes(): void
    {
        DB::statement('CREATE EXTENSION IF NOT EXISTS pg_trgm');
        DB::statement('CREATE INDEX extcat_desc_trgm ON '.self::ITEMS.' USING gin (lower(short_description) gin_trgm_ops)');
        DB::statement('CREATE INDEX extcat_mpn_trgm ON '.self::ITEMS.' USING gin (lower(manufacturer_code) gin_trgm_ops)');
        DB::statement('CREATE INDEX extcat_sku_trgm ON '.self::ITEMS.' USING gin (lower(supplier_sku) gin_trgm_ops)');
        DB::statement('CREATE INDEX extcat_etim_gin ON '.self::ITEMS.' USING gin (etim_features jsonb_path_ops)');
    }

    private function createDiscountMatrices(): void
    {
        if (Schema::hasTable('supplier_discount_matrices')) {
            return;
        }

        Schema::create('supplier_discount_matrices', function (Blueprint $table): void {
            $this->tenant($table);
            $table->foreignUuid('supplier_id')->constrained('suppliers')->cascadeOnDelete();
            $table->string('rule_type', 20);
            $table->string('code', 60);
            $table->string('description', 255)->nullable();
            $table->decimal('discount_1', 7, 3)->default(0);
            $table->decimal('discount_2', 7, 3)->default(0);
            $table->decimal('discount_3', 7, 3)->default(0);
            $table->decimal('net_override_price', 15, 4)->nullable();
            $table->unsignedSmallInteger('multiplier_override')->nullable();
            $table->date('valid_from')->nullable();
            $table->date('valid_until')->nullable();
            $table->string('source', 20)->default('manual');
            $table->uuid('import_id')->nullable();
            $table->boolean('is_active')->default(true);
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'supplier_id', 'rule_type', 'code'], 'scdm_lookup_idx');
        });
    }

    private function createDiffReports(): void
    {
        if (! Schema::hasTable('catalog_price_diff_reports')) {
            Schema::create('catalog_price_diff_reports', function (Blueprint $table): void {
                $this->tenant($table);
                $table->foreignUuid('import_id')->constrained('supplier_catalog_imports')->cascadeOnDelete();
                $table->foreignUuid('supplier_id')->constrained('suppliers')->cascadeOnDelete();
                $table->decimal('threshold_percent', 6, 2)->default(5);
                $table->unsignedBigInteger('items_compared')->default(0);
                $table->unsignedBigInteger('items_changed')->default(0);
                $table->unsignedBigInteger('items_above_threshold')->default(0);
                $table->unsignedBigInteger('items_new')->default(0);
                $table->unsignedBigInteger('promoted_impacted')->default(0);
                $table->string('status', 20)->default('building');
                $table->timestamp('generated_at')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'supplier_id', 'created_at'], 'cpdr_supplier_idx');
            });
        }

        if (! Schema::hasTable('catalog_price_diff_items')) {
            Schema::create('catalog_price_diff_items', function (Blueprint $table): void {
                $this->tenant($table);
                $table->foreignUuid('report_id')->constrained('catalog_price_diff_reports')->cascadeOnDelete();
                $table->uuid('external_item_id');
                $table->uuid('supplier_id');
                $table->string('supplier_sku', 80);
                $table->string('manufacturer_code', 80)->nullable();
                $table->string('ean_gtin', 14)->nullable();
                $table->string('description', 255)->nullable();
                $table->string('currency', 3)->default('EUR');
                $table->decimal('old_list_price', 15, 4)->default(0);
                $table->decimal('new_list_price', 15, 4)->default(0);
                $table->decimal('old_net_price', 15, 4)->default(0);
                $table->decimal('new_net_price', 15, 4)->default(0);
                $table->decimal('delta_percent', 9, 3)->default(0);
                $table->boolean('exceeds_threshold')->default(false);
                $table->boolean('is_promoted_product')->default(false);
                $table->uuid('promoted_product_id')->nullable();
                $table->decimal('product_cost_price', 15, 4)->nullable();
                $table->decimal('product_sale_price', 15, 4)->nullable();
                $table->unsignedInteger('impacted_quotes_count')->default(0);
                $table->unsignedInteger('impacted_boms_count')->default(0);
                $table->timestamp('recalculated_at')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['report_id', 'exceeds_threshold', 'delta_percent'], 'cpdi_report_idx');
                $table->index(['tenant_id', 'promoted_product_id'], 'cpdi_product_idx');
            });
        }
    }

    private function tenant(Blueprint $table): void
    {
        $table->uuid('id')->primary();
        $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
    }

    private function isPostgres(): bool
    {
        return DB::connection()->getDriverName() === 'pgsql';
    }
};

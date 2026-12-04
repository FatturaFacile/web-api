<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Mod 205 gap-fill: the mapping of ETIM classes to the internal product categories, the preferential origin status of the
 * catalogue articles of a supplier (with the duty rates the landed cost comparison needs) and the proofs of origin (EUR.1
 * certificates, REX and approved exporter declarations) with their validity. Articles are referenced by plain uuid columns:
 * the article table is partitioned on PostgreSQL and cannot be the target of a foreign key.
 */
return new class extends Migration
{
    public function up(): void
    {
        if (! Schema::hasTable('supplier_etim_category_mappings')) {
            Schema::create('supplier_etim_category_mappings', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->string('etim_class_code', 20);
                $table->string('etim_version', 10)->nullable();
                $table->foreignUuid('product_category_id')->constrained('product_categories')->cascadeOnDelete();
                $table->boolean('is_active')->default(true);
                $table->uuid('created_by')->nullable();
                $table->uuid('updated_by')->nullable();
                $table->uuid('deleted_by')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'etim_class_code'], 'scem_class_idx');
            });
        }

        if (! Schema::hasTable('supplier_origin_statuses')) {
            Schema::create('supplier_origin_statuses', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->foreignUuid('supplier_id')->constrained('suppliers')->cascadeOnDelete();
                $table->uuid('item_id')->nullable();
                $table->string('origin_country', 2);
                $table->string('preferential_status', 12)->default('none');
                $table->string('agreement_code', 60)->nullable();
                $table->string('hs_code', 12)->nullable();
                $table->decimal('duty_rate_percent', 7, 3)->default(0);
                $table->decimal('preferential_duty_rate_percent', 7, 3)->nullable();
                $table->date('valid_from')->nullable();
                $table->date('valid_until')->nullable();
                $table->text('notes')->nullable();
                $table->uuid('created_by')->nullable();
                $table->uuid('updated_by')->nullable();
                $table->uuid('deleted_by')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'supplier_id', 'item_id'], 'sos_lookup_idx');
            });
        }

        if (! Schema::hasTable('supplier_origin_documents')) {
            Schema::create('supplier_origin_documents', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->foreignUuid('supplier_id')->constrained('suppliers')->cascadeOnDelete();
                $table->string('document_type', 24);
                $table->string('number', 80);
                $table->date('issue_date');
                $table->date('valid_until')->nullable();
                $table->string('issuing_authority', 160)->nullable();
                $table->string('agreement_code', 60)->nullable();
                $table->string('status', 12)->default('active');
                $table->string('file_path', 500)->nullable();
                $table->string('file_name', 255)->nullable();
                $table->string('file_mime', 100)->nullable();
                $table->text('notes')->nullable();
                $table->timestamp('last_alerted_at')->nullable();
                $table->unsignedSmallInteger('last_alert_days')->nullable();
                $table->uuid('created_by')->nullable();
                $table->uuid('updated_by')->nullable();
                $table->uuid('deleted_by')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'supplier_id', 'document_type'], 'sod_lookup_idx');
                $table->index(['tenant_id', 'valid_until'], 'sod_expiry_idx');
            });
        }

        if (! Schema::hasTable('supplier_origin_document_items')) {
            Schema::create('supplier_origin_document_items', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->foreignUuid('document_id')->constrained('supplier_origin_documents')->cascadeOnDelete();
                $table->uuid('item_id');
                $table->uuid('created_by')->nullable();
                $table->uuid('updated_by')->nullable();
                $table->uuid('deleted_by')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['document_id', 'item_id'], 'sodi_doc_item_idx');
                $table->index(['tenant_id', 'item_id'], 'sodi_item_idx');
            });
        }
    }

    public function down(): void
    {
        Schema::dropIfExists('supplier_origin_document_items');
        Schema::dropIfExists('supplier_origin_documents');
        Schema::dropIfExists('supplier_origin_statuses');
        Schema::dropIfExists('supplier_etim_category_mappings');
    }
};

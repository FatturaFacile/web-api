<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

return new class extends Migration
{
    /**
     * Technical document vault of the PLM (drawings, datasheets, certificates, work instructions: versioned, checksummed,
     * approved) and the hand-off of a configured CPQ instance to production (routing link and production orders).
     */
    public function up(): void
    {
        Schema::create('plm_documents', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->index()->constrained('tenants')->cascadeOnDelete();
            $table->uuid('mfg_item_id')->index();
            $table->uuid('revision_id')->nullable()->index();
            $table->string('code', 60);
            $table->string('title', 190);
            $table->string('category', 30)->default('drawing');
            $table->string('status', 20)->default('draft');
            $table->text('description')->nullable();
            $table->unsignedInteger('current_version')->default(0);
            $table->uuid('created_by')->nullable();
            $table->uuid('decided_by')->nullable();
            $table->timestamp('decided_at')->nullable();
            $table->text('decision_comment')->nullable();
            $table->json('audit_trail_json')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'code']);
            $table->index(['tenant_id', 'mfg_item_id', 'status']);
        });

        Schema::create('plm_document_versions', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->index()->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('document_id')->constrained('plm_documents')->cascadeOnDelete();
            $table->unsignedInteger('version');
            $table->string('file_name', 255);
            $table->string('extension', 12);
            $table->string('mime_type', 120)->nullable();
            $table->unsignedBigInteger('size_bytes');
            $table->string('checksum_sha256', 64);
            $table->string('storage_disk', 40);
            $table->string('storage_path', 500);
            $table->text('change_note')->nullable();
            $table->uuid('uploaded_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['document_id', 'version']);
            $table->index(['tenant_id', 'checksum_sha256']);
        });

        Schema::create('cpq_production_handoffs', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->index()->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('instance_id')->constrained('cpq_configured_instances')->cascadeOnDelete();
            $table->uuid('production_order_id')->index();
            $table->uuid('sales_order_id')->nullable()->index();
            $table->uuid('quote_id')->nullable()->index();
            $table->decimal('quantity', 15, 4);
            $table->date('planned_start_date');
            $table->date('planned_end_date');
            $table->text('notes')->nullable();
            $table->uuid('created_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'instance_id']);
        });

        Schema::table('cpq_configured_instances', function (Blueprint $table): void {
            $table->uuid('mfg_routing_id')->nullable()->after('mfg_bom_id');
        });
    }

    public function down(): void
    {
        Schema::table('cpq_configured_instances', function (Blueprint $table): void {
            $table->dropColumn('mfg_routing_id');
        });

        foreach (['cpq_production_handoffs', 'plm_document_versions', 'plm_documents'] as $table) {
            Schema::dropIfExists($table);
        }
    }
};

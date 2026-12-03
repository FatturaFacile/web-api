<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * DMS vault, dossiers and capture (issue 210): content-addressable blobs with reference counting (deduplication per
 * tenant), tenant storage quotas, a confidentiality flag on documents, the OCR text used by full-text search, and the
 * origin / capture metadata / signature lock of every version. New tables and nullable or defaulted columns only, so the
 * migration runs unchanged on SQLite and PostgreSQL.
 */
return new class extends Migration
{
    public function up(): void
    {
        if (! Schema::hasTable('dms_blobs')) {
            Schema::create('dms_blobs', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->string('sha256', 64);
                $table->string('disk', 60);
                $table->string('path', 500);
                $table->unsignedBigInteger('size')->default(0);
                $table->unsignedBigInteger('stored_size')->default(0);
                $table->boolean('is_encrypted')->default(false);
                $table->unsignedInteger('ref_count')->default(0);
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['tenant_id', 'sha256']);
            });
        }

        if (! Schema::hasTable('dms_tenant_quotas')) {
            Schema::create('dms_tenant_quotas', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->constrained('tenants')->cascadeOnDelete();
                $table->unsignedBigInteger('quota_bytes')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->unique('tenant_id');
            });
        }

        Schema::table('dms_documents', function (Blueprint $table): void {
            if (! Schema::hasColumn('dms_documents', 'is_confidential')) {
                $table->boolean('is_confidential')->default(false);
            }
            if (! Schema::hasColumn('dms_documents', 'source')) {
                $table->string('source', 30)->default('web');
            }
            if (! Schema::hasColumn('dms_documents', 'ocr_text')) {
                $table->text('ocr_text')->nullable();
            }
        });

        Schema::table('dms_document_versions', function (Blueprint $table): void {
            if (! Schema::hasColumn('dms_document_versions', 'blob_id')) {
                $table->uuid('blob_id')->nullable();
                $table->index('blob_id');
            }
            if (! Schema::hasColumn('dms_document_versions', 'source')) {
                $table->string('source', 30)->default('web');
            }
            if (! Schema::hasColumn('dms_document_versions', 'capture_metadata')) {
                $table->text('capture_metadata')->nullable();
            }
            if (! Schema::hasColumn('dms_document_versions', 'restored_from_version')) {
                $table->unsignedInteger('restored_from_version')->nullable();
            }
            if (! Schema::hasColumn('dms_document_versions', 'is_locked')) {
                $table->boolean('is_locked')->default(false);
            }
            if (! Schema::hasColumn('dms_document_versions', 'signature_envelope_id')) {
                $table->uuid('signature_envelope_id')->nullable();
            }
        });
    }

    public function down(): void
    {
        Schema::table('dms_document_versions', function (Blueprint $table): void {
            foreach (['signature_envelope_id', 'is_locked', 'restored_from_version', 'capture_metadata', 'source'] as $column) {
                if (Schema::hasColumn('dms_document_versions', $column)) {
                    $table->dropColumn($column);
                }
            }
        });

        Schema::table('dms_document_versions', function (Blueprint $table): void {
            if (Schema::hasColumn('dms_document_versions', 'blob_id')) {
                $table->dropIndex(['blob_id']);
                $table->dropColumn('blob_id');
            }
        });

        Schema::table('dms_documents', function (Blueprint $table): void {
            foreach (['ocr_text', 'source', 'is_confidential'] as $column) {
                if (Schema::hasColumn('dms_documents', $column)) {
                    $table->dropColumn($column);
                }
            }
        });

        Schema::dropIfExists('dms_tenant_quotas');
        Schema::dropIfExists('dms_blobs');
    }
};

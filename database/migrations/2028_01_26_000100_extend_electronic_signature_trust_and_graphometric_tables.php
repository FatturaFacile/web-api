<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Electronic signatures, second step (Issue #390): the trust anchors of the EU List of Trusted Lists and of the Swiss
 * ZertES trusted list that the signature validator checks certificate chains against, the log of their synchronisation, and
 * the encrypted graphometric (biometric) evidence of a signature written on a tablet.
 * Dialect-agnostic: runs identically on SQLite and PostgreSQL.
 */
return new class extends Migration
{
    public function up(): void
    {
        if (! Schema::hasTable('signature_trust_anchors')) {
            // Global reference data (no tenant): the trusted lists are public.
            Schema::create('signature_trust_anchors', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->string('source', 20); // eu_lotl | zertes_tsl
                $table->string('country', 2)->nullable();
                $table->string('service_name', 300)->nullable();
                $table->string('service_type', 200)->nullable(); // ETSI TS 119 612 service type identifier
                $table->boolean('qualified')->default(false); // granted status of a qualified certificate service
                $table->text('subject_dn');
                $table->string('subject_key_id', 80)->nullable();
                $table->string('fingerprint_sha256', 64);
                $table->text('certificate_pem');
                $table->timestamp('valid_from')->nullable();
                $table->timestamp('valid_to')->nullable();
                $table->timestamp('synced_at');
                $table->timestamps();
                $table->unique(['source', 'fingerprint_sha256'], 'sig_trust_anchor_uq');
                $table->index('subject_key_id', 'sig_trust_anchor_ski_idx');
            });
        }

        if (! Schema::hasTable('signature_trust_list_syncs')) {
            Schema::create('signature_trust_list_syncs', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->string('source', 20);
                $table->string('status', 20); // ok | failed
                $table->unsignedInteger('anchors_count')->default(0);
                $table->string('error', 300)->nullable();
                $table->timestamp('synced_at');
                $table->timestamps();
                $table->index(['source', 'synced_at'], 'sig_trust_sync_idx');
            });
        }

        if (Schema::hasTable('signature_recipients') && ! Schema::hasColumn('signature_recipients', 'biometric_payload')) {
            Schema::table('signature_recipients', function (Blueprint $table): void {
                $table->longText('biometric_payload')->nullable(); // AES-256-GCM sealed pressure / speed / acceleration / tilt vectors
                $table->string('biometric_document_sha256', 64)->nullable(); // the document hash the vectors are bound to
                $table->timestamp('biometric_captured_at')->nullable();
            });
        }
    }

    public function down(): void
    {
        if (Schema::hasTable('signature_recipients') && Schema::hasColumn('signature_recipients', 'biometric_payload')) {
            Schema::table('signature_recipients', function (Blueprint $table): void {
                $table->dropColumn(['biometric_payload', 'biometric_document_sha256', 'biometric_captured_at']);
            });
        }

        Schema::dropIfExists('signature_trust_list_syncs');
        Schema::dropIfExists('signature_trust_anchors');
    }
};

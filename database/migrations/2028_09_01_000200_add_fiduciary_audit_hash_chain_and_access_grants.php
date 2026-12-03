<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Fiduciary portal: SHA-256 hash chain on the audit log (per tenant sequence, previous hash, own hash) and the client
 * scoped access grants (invitation, scope by section and period, expiry, revocation) of external accountants.
 *
 * Dialect-agnostic (SQLite and PostgreSQL).
 */
return new class extends Migration
{
    public function up(): void
    {
        Schema::table('fiduciary_audit_logs', function (Blueprint $table): void {
            $table->unsignedBigInteger('sequence')->nullable();
            $table->string('prev_hash', 64)->nullable();
            $table->string('hash', 64)->nullable();

            $table->unique(['tenant_id', 'sequence'], 'uq_fid_audit_tenant_sequence');
        });

        Schema::create('fiduciary_access_grants', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->index()->constrained('tenants')->cascadeOnDelete();
            $table->string('invitee_email', 190);
            $table->string('invitee_name', 160)->nullable();
            $table->string('role', 40);
            $table->string('access_level', 10)->default('read');
            $table->json('scopes')->nullable();
            $table->date('period_from')->nullable();
            $table->date('period_to')->nullable();
            $table->timestamp('expires_at');
            $table->string('token_hash', 64)->unique();
            $table->uuid('invited_by')->nullable();
            $table->uuid('user_id')->nullable()->index();
            $table->timestamp('accepted_at')->nullable();
            $table->timestamp('revoked_at')->nullable();
            $table->uuid('revoked_by')->nullable();
            $table->string('revoke_reason', 500)->nullable();
            $table->uuid('created_by')->nullable();
            $table->uuid('updated_by')->nullable();
            $table->uuid('deleted_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'invitee_email'], 'idx_fid_grant_tenant_email');
            $table->index(['tenant_id', 'user_id'], 'idx_fid_grant_tenant_user');
        });
    }

    public function down(): void
    {
        Schema::dropIfExists('fiduciary_access_grants');

        Schema::table('fiduciary_audit_logs', function (Blueprint $table): void {
            $table->dropUnique('uq_fid_audit_tenant_sequence');
            $table->dropColumn(['sequence', 'prev_hash', 'hash']);
        });
    }
};

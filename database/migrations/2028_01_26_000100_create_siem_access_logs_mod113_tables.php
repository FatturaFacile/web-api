<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Issue #359 (Mod 113) — SIEM, active sessions and technical logs: the append-only hash-chained access audit log, the active session registry that
 * backs the immediate revocation of a session, the W3C trace correlated technical error log and the personal data access journal (CH nLPD / OFDo art. 4).
 * The tenant isolation is the application level filter on `tenant_id` (nullable: a failed sign-in of an unknown account belongs to no tenant and a
 * platform component error to none either); the two audit tables are append-only (the models refuse updates and deletions and the hash chain detects
 * any tampering). No engine specific SQL: SQLite and PostgreSQL.
 */
return new class extends Migration
{
    public function up(): void
    {
        if (! Schema::hasTable('user_access_logs')) {
            Schema::create('user_access_logs', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->uuid('tenant_id')->nullable();
                $table->string('chain_key', 64);
                $table->unsignedBigInteger('chain_sequence');
                $table->uuid('user_id')->nullable();
                $table->string('email_attempted', 190)->nullable();
                $table->string('event_type', 40);
                $table->string('anomaly', 24)->nullable();
                $table->string('ip_address', 45)->nullable();
                $table->string('geo_country_code', 2)->nullable();
                $table->string('geo_city', 120)->nullable();
                $table->decimal('geo_latitude', 10, 7)->nullable();
                $table->decimal('geo_longitude', 10, 7)->nullable();
                $table->string('user_agent', 512)->nullable();
                $table->string('client_platform', 24);
                $table->string('device_fingerprint', 128)->nullable();
                $table->boolean('is_sysadmin_action')->default(false);
                $table->json('metadata')->nullable();
                $table->timestampTz('occurred_at', 6);
                $table->char('previous_hash', 64);
                $table->char('immutable_hash', 64);

                $table->unique(['chain_key', 'chain_sequence']);
                $table->index(['tenant_id', 'occurred_at']);
                $table->index(['tenant_id', 'user_id', 'occurred_at']);
                $table->index(['tenant_id', 'event_type', 'occurred_at']);
                $table->index(['ip_address', 'occurred_at']);
                $table->index('immutable_hash');
            });
        }

        if (! Schema::hasTable('active_user_sessions')) {
            Schema::create('active_user_sessions', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->uuid('tenant_id')->nullable();
                $table->uuid('user_id');
                $table->string('jwt_id_jti', 128)->unique();
                $table->uuid('refresh_token_family_id');
                $table->string('client_platform', 24);
                $table->string('ip_address', 45)->nullable();
                $table->string('geo_country_code', 2)->nullable();
                $table->string('geo_city', 120)->nullable();
                $table->string('user_agent', 512)->nullable();
                $table->string('device_fingerprint', 128)->nullable();
                $table->timestampTz('started_at');
                $table->timestampTz('last_activity_at');
                $table->timestampTz('expires_at')->nullable();
                $table->timestampTz('revoked_at')->nullable();
                $table->uuid('revoked_by_user_id')->nullable();
                $table->string('revocation_reason', 60)->nullable();

                $table->index('refresh_token_family_id');
                $table->index(['tenant_id', 'user_id', 'revoked_at']);
                $table->index(['tenant_id', 'revoked_at', 'last_activity_at']);
            });
        }

        if (! Schema::hasTable('system_technical_error_logs')) {
            Schema::create('system_technical_error_logs', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->uuid('tenant_id')->nullable();
                $table->char('trace_id', 32)->nullable();
                $table->char('span_id', 16)->nullable();
                $table->string('service_component', 30);
                $table->string('severity', 12);
                $table->string('exception_class', 255)->nullable();
                $table->text('message');
                $table->text('stack_trace_sanitized')->nullable();
                $table->string('request_route', 255)->nullable();
                $table->unsignedSmallInteger('http_status_code')->nullable();
                $table->json('context_sanitized')->nullable();
                $table->timestampTz('occurred_at', 6);

                $table->index('trace_id');
                $table->index(['tenant_id', 'occurred_at']);
                $table->index(['tenant_id', 'service_component', 'occurred_at']);
                $table->index(['tenant_id', 'severity', 'occurred_at']);
            });
        }

        if (! Schema::hasTable('personal_data_access_audit_logs')) {
            Schema::create('personal_data_access_audit_logs', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->uuid('tenant_id')->nullable();
                $table->string('chain_key', 64);
                $table->unsignedBigInteger('chain_sequence');
                $table->uuid('actor_user_id')->nullable();
                $table->string('subject_entity_type', 120);
                $table->string('subject_entity_id', 64)->nullable();
                $table->string('action', 12);
                $table->char('trace_id', 32)->nullable();
                $table->string('ip_address', 45)->nullable();
                $table->timestampTz('occurred_at', 6);
                $table->char('previous_hash', 64);
                $table->char('immutable_hash', 64);

                $table->unique(['chain_key', 'chain_sequence']);
                $table->index(['tenant_id', 'occurred_at']);
                $table->index(['tenant_id', 'subject_entity_type', 'subject_entity_id']);
                $table->index(['tenant_id', 'actor_user_id', 'occurred_at']);
            });
        }
    }

    public function down(): void
    {
        foreach (['personal_data_access_audit_logs', 'system_technical_error_logs', 'active_user_sessions', 'user_access_logs'] as $table) {
            Schema::dropIfExists($table);
        }
    }
};

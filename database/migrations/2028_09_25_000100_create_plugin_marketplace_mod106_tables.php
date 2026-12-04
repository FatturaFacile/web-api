<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Issue #256 (Mod 106) — plugin framework and extension marketplace: the signed catalog of plugin manifests (global rows, tenant_id null), the plugins a
 * company installed (encrypted settings, circuit breaker state), the audit of every sandboxed hook execution and the ledger of the declarative plugin
 * migrations already applied. Tenant isolation is the application level TenantScope (nullable tenant_id). JSON columns instead of JSONB and no engine
 * specific SQL (SQLite and PostgreSQL).
 */
return new class extends Migration
{
    public function up(): void
    {
        if (! Schema::hasTable('plugin_marketplace_manifests')) {
            Schema::create('plugin_marketplace_manifests', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->string('plugin_id', 120)->unique();
                $table->string('name', 160);
                $table->text('description');
                $table->string('version', 64);
                $table->string('author', 160);
                $table->string('license', 40);
                $table->string('min_core_version', 64);
                $table->string('max_core_version', 64)->nullable();
                $table->json('required_permissions');
                $table->json('allowed_outbound_domains');
                $table->json('entry_points_json');
                $table->json('config_schema_json')->nullable();
                $table->string('package_sha256', 64);
                $table->text('signature_public_key');
                $table->text('package_signature');
                $table->boolean('is_verified')->default(false);
                $table->string('category', 40)->index();
                $table->text('readme')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index('tenant_id', 'plg_manifest_tenant_idx');
                $table->index(['is_verified', 'category'], 'plg_manifest_verified_idx');
            });
        }

        if (! Schema::hasTable('plugin_tenant_installed')) {
            Schema::create('plugin_tenant_installed', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->string('plugin_id', 120);
                $table->string('installed_version', 64);
                $table->text('encrypted_settings_json')->nullable();
                $table->boolean('is_enabled')->default(true);
                $table->string('circuit_breaker_state', 12)->default('CLOSED');
                $table->unsignedInteger('consecutive_failures')->default(0);
                $table->timestamp('circuit_opened_at')->nullable();
                $table->uuid('installed_by_user_id')->nullable();
                $table->json('granted_permissions')->nullable();
                $table->timestamp('installed_at')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['tenant_id', 'plugin_id'], 'plg_installed_unique');
                $table->index(['tenant_id', 'is_enabled'], 'plg_installed_enabled_idx');
            });
        }

        if (! Schema::hasTable('plugin_execution_audits')) {
            Schema::create('plugin_execution_audits', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->string('plugin_id', 120);
                $table->string('hook_event_name', 120);
                $table->string('extension_point', 60)->nullable();
                $table->unsignedInteger('duration_ms')->default(0);
                $table->boolean('success')->default(true);
                $table->text('error_log')->nullable();
                $table->timestamp('executed_at');

                $table->index(['tenant_id', 'plugin_id', 'executed_at'], 'plg_audit_plugin_idx');
                $table->index(['tenant_id', 'success', 'executed_at'], 'plg_audit_success_idx');
            });
        }

        if (! Schema::hasTable('plugin_applied_migrations')) {
            Schema::create('plugin_applied_migrations', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->string('plugin_id', 120);
                $table->string('migration_key', 120);
                $table->string('plugin_version', 64);
                $table->timestamp('applied_at');
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['tenant_id', 'plugin_id', 'migration_key'], 'plg_applied_unique');
            });
        }
    }

    public function down(): void
    {
        foreach (['plugin_applied_migrations', 'plugin_execution_audits', 'plugin_tenant_installed', 'plugin_marketplace_manifests'] as $table) {
            Schema::dropIfExists($table);
        }
    }
};

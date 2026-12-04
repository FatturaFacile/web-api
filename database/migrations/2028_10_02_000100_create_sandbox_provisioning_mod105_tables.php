<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Issue #351 (Mod 105) — tenant sandbox and demo provisioning: the national seed blueprints, the localized texts of the demo screens, the sandbox
 * environments (public demos, holding demo and masked clones of a production tenant) and the log of the outbound traffic caught by the sink-hole.
 *
 * Blueprints and UI contents are shared reference data (tenant_id stays null). A sandbox environment keeps the id of the production tenant it was cloned from
 * in tenant_id (null for the public demos) and the id of its own tenant in sandbox_tenant_id, a plain column so the record outlives the purge of the tenant.
 * No engine specific SQL (SQLite and PostgreSQL); JSON columns instead of JSONB.
 */
return new class extends Migration
{
    public function up(): void
    {
        if (! Schema::hasTable('demo_seed_blueprints')) {
            Schema::create('demo_seed_blueprints', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->uuid('tenant_id')->nullable();
                $table->string('code', 60)->unique();
                $table->string('environment_type', 40);
                $table->string('country_code', 5);
                $table->string('default_locale', 10);
                $table->string('chart_of_accounts_template', 60);
                $table->unsignedInteger('sample_catalog_count')->default(0);
                $table->unsignedSmallInteger('historical_months_to_generate')->default(12);
                $table->json('localized_titles');
                $table->json('localized_descriptions');
                $table->json('persona_definitions');
                $table->json('company_profile');
                $table->json('holding_members')->nullable();
                $table->boolean('is_active')->default(true);
                $table->unsignedSmallInteger('sort_order')->default(0);
                $table->uuid('template_tenant_id')->nullable();
                $table->timestamp('template_built_at')->nullable();
                $table->unsignedInteger('template_build_ms')->nullable();
                $table->json('template_report')->nullable();
                $table->timestamps();

                $table->index(['tenant_id', 'is_active'], 'demo_bp_tenant_active_ix');
            });
        }

        if (! Schema::hasTable('demo_ui_contents')) {
            Schema::create('demo_ui_contents', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->uuid('tenant_id')->nullable();
                $table->string('content_group', 40);
                $table->string('content_key', 120);
                $table->string('locale', 5);
                $table->text('text');
                $table->timestamps();

                $table->unique(['content_key', 'locale'], 'demo_ui_key_locale_uq');
                $table->index(['tenant_id', 'content_group'], 'demo_ui_tenant_group_ix');
            });
        }

        if (! Schema::hasTable('sandbox_environments')) {
            Schema::create('sandbox_environments', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->uuid('tenant_id')->nullable();
                $table->uuid('source_production_tenant_id')->nullable();
                $table->uuid('sandbox_tenant_id');
                $table->string('environment_type', 40);
                $table->string('seed_profile_code', 60);
                $table->boolean('mask_pii_on_clone')->default(false);
                $table->timestamp('expires_at')->nullable();
                $table->string('status', 20)->default('provisioning');
                $table->unsignedSmallInteger('progress_percent')->default(0);
                $table->string('progress_step', 40)->nullable();
                $table->unsignedInteger('provisioning_duration_ms')->default(0);
                $table->string('access_token_hash', 64)->nullable();
                $table->uuid('created_by_user_id')->nullable();
                $table->string('locale', 10)->default('it');
                $table->text('failure_reason')->nullable();
                $table->json('metadata')->nullable();
                $table->timestamp('purged_at')->nullable();
                $table->timestamps();

                $table->index(['tenant_id', 'status'], 'sbx_env_tenant_status_ix');
                $table->index('sandbox_tenant_id', 'sbx_env_sandbox_tenant_ix');
                $table->index(['status', 'expires_at'], 'sbx_env_status_expiry_ix');
            });
        }

        if (! Schema::hasTable('sandbox_outbound_sinkhole_logs')) {
            Schema::create('sandbox_outbound_sinkhole_logs', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->uuid('tenant_id')->nullable();
                $table->uuid('sandbox_environment_id')->nullable();
                $table->string('channel', 20);
                $table->string('destination', 500)->nullable();
                $table->string('subject', 500)->nullable();
                $table->json('payload')->nullable();
                $table->string('payload_hash', 64)->nullable();
                $table->string('status', 20)->default('intercepted');
                $table->timestamp('occurred_at');
                $table->timestamps();

                $table->index(['tenant_id', 'occurred_at'], 'sbx_sink_tenant_time_ix');
                $table->index(['tenant_id', 'channel'], 'sbx_sink_tenant_channel_ix');
                $table->index('sandbox_environment_id', 'sbx_sink_env_ix');
            });
        }
    }

    public function down(): void
    {
        Schema::dropIfExists('sandbox_outbound_sinkhole_logs');
        Schema::dropIfExists('sandbox_environments');
        Schema::dropIfExists('demo_ui_contents');
        Schema::dropIfExists('demo_seed_blueprints');
    }
};

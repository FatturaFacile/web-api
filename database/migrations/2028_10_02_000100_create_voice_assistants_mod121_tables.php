<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Issue #367 (Mod 121) — hands-free voice assistants: the account linkings of Amazon Alexa, Google Assistant, Apple Siri Shortcuts and the in-app voice
 * console (with the hashed personal Voice PIN, its lockout and its elevation window), the append-only execution log of every spoken command, and the
 * localised text templates (spoken answers, prompts and sample utterances) that the seeders fill.
 * Tenant isolation is the application level TenantScope (nullable tenant_id on every row; a null tenant is a global, read-only template). JSON columns
 * instead of JSONB, no engine specific SQL (SQLite and PostgreSQL).
 */
return new class extends Migration
{
    public function up(): void
    {
        if (! Schema::hasTable('voice_account_linkings')) {
            Schema::create('voice_account_linkings', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->foreignUuid('user_id')->constrained('users')->cascadeOnDelete();
                $table->string('voice_platform', 40);
                $table->string('display_name', 160)->nullable();
                $table->string('oauth_client_id', 120)->nullable();
                $table->string('access_token_hash', 64)->nullable();
                $table->timestamp('access_token_expires_at')->nullable();
                $table->string('refresh_token_hash', 64)->nullable();
                $table->timestamp('refresh_token_expires_at')->nullable();
                $table->string('external_account_id', 191)->nullable();
                $table->string('device_fingerprint', 191)->nullable();
                $table->string('voice_pin_hash', 255)->nullable();
                $table->unsignedSmallInteger('pin_failed_attempts')->default(0);
                $table->timestamp('pin_locked_until')->nullable();
                $table->timestamp('pin_set_at')->nullable();
                $table->timestamp('voice_pin_verified_until')->nullable();
                $table->json('allowed_voice_intents_json')->nullable();
                $table->string('locale', 8)->default('it-CH');
                $table->boolean('is_active')->default(true);
                $table->timestamp('last_used_at')->nullable();
                $table->timestamp('revoked_at')->nullable();
                $table->uuid('created_by')->nullable();
                $table->uuid('updated_by')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'user_id', 'voice_platform'], 'voice_lnk_tenant_user_ix');
                $table->index(['tenant_id', 'is_active'], 'voice_lnk_tenant_active_ix');
                $table->unique('access_token_hash', 'voice_lnk_access_uq');
                $table->unique('refresh_token_hash', 'voice_lnk_refresh_uq');
                $table->index(['voice_platform', 'external_account_id'], 'voice_lnk_external_ix');
            });
        }

        if (! Schema::hasTable('voice_command_execution_logs')) {
            Schema::create('voice_command_execution_logs', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->foreignUuid('user_id')->nullable()->constrained('users')->nullOnDelete();
                $table->foreignUuid('voice_assistant_account_linking_id')->nullable()->constrained('voice_account_linkings')->nullOnDelete();
                $table->string('voice_platform', 40);
                $table->string('session_id', 191)->nullable();
                $table->string('correlation_id', 64)->nullable();
                $table->text('transcribed_utterance')->nullable();
                $table->string('resolved_intent_name', 80)->nullable();
                $table->json('slot_parameters_json')->nullable();
                $table->string('executed_command_or_query', 160)->nullable();
                $table->text('spoken_response_text')->nullable();
                $table->boolean('requires_pin_verification')->default(false);
                $table->boolean('pin_verified')->default(false);
                $table->boolean('success')->default(false);
                $table->string('error_code', 60)->nullable();
                $table->unsignedInteger('execution_duration_ms')->default(0);
                $table->timestamp('created_at')->nullable();
                $table->timestamp('updated_at')->nullable();
                $table->softDeletes();

                $table->index(['tenant_id', 'created_at'], 'voice_log_tenant_time_ix');
                $table->index(['tenant_id', 'voice_platform', 'resolved_intent_name'], 'voice_log_platform_intent_ix');
                $table->index(['tenant_id', 'user_id', 'created_at'], 'voice_log_user_time_ix');
                $table->index('correlation_id', 'voice_log_correlation_ix');
            });
        }

        if (! Schema::hasTable('voice_text_templates')) {
            Schema::create('voice_text_templates', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->string('kind', 20);
                $table->string('template_key', 120);
                $table->string('locale', 8);
                $table->text('body');
                $table->uuid('created_by')->nullable();
                $table->uuid('updated_by')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['tenant_id', 'kind', 'template_key', 'locale'], 'voice_txt_key_locale_uq');
                $table->index(['kind', 'locale'], 'voice_txt_kind_locale_ix');
            });
        }
    }

    public function down(): void
    {
        Schema::dropIfExists('voice_text_templates');
        Schema::dropIfExists('voice_command_execution_logs');
        Schema::dropIfExists('voice_account_linkings');
    }
};

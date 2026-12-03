<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Issue #366 (Mod 120) — Microsoft Teams, Slack and Google Workspace integration: the connected workspaces (tokens stored encrypted as text), the
 * interactive approval cards sent into chats, the Outlook / Google calendar bindings with their event mappings (echo loop guard of the delta sync)
 * and the verified link between an ERP user and an external chat / directory identity. Tenant isolation is the application level TenantScope
 * (nullable tenant_id on every row). JSON columns instead of JSONB, no engine specific SQL (SQLite and PostgreSQL).
 */
return new class extends Migration
{
    public function up(): void
    {
        if (! Schema::hasTable('collaboration_workspace_integrations')) {
            Schema::create('collaboration_workspace_integrations', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->string('platform_type', 40);
                $table->string('external_tenant_or_workspace_id', 120);
                $table->string('external_workspace_name', 200)->nullable();
                $table->text('encrypted_oauth_tokens_json')->nullable();
                $table->string('default_alerts_channel_id', 120)->nullable();
                $table->string('bot_user_id', 120)->nullable();
                $table->boolean('is_active')->default(true);
                $table->uuid('connected_by_user_id')->nullable();
                $table->timestamp('last_health_check_at')->nullable();
                $table->string('last_health_status', 20)->nullable();
                $table->text('last_health_error')->nullable();
                $table->uuid('created_by')->nullable();
                $table->uuid('updated_by')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'platform_type', 'is_active'], 'collab_ws_tenant_platform_ix');
                $table->index(['platform_type', 'external_tenant_or_workspace_id'], 'collab_ws_external_ix');
            });
        }

        if (! Schema::hasTable('interactive_approval_card_deliveries')) {
            Schema::create('interactive_approval_card_deliveries', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->uuid('approval_instance_id');
                $table->uuid('approval_step_id')->nullable();
                $table->uuid('recipient_user_id');
                $table->string('platform_type', 40);
                $table->string('external_channel_or_chat_id', 160)->nullable();
                $table->string('external_message_id', 160)->nullable();
                $table->string('card_state', 30)->default('pending_action');
                $table->string('locale', 5)->nullable();
                $table->text('action_comment')->nullable();
                $table->string('actioned_by_external_user_id', 160)->nullable();
                $table->timestamp('actioned_at')->nullable();
                $table->timestamp('expires_at')->nullable();
                $table->uuid('created_by')->nullable();
                $table->uuid('updated_by')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'card_state', 'expires_at'], 'collab_card_state_ix');
                $table->index(['tenant_id', 'approval_instance_id'], 'collab_card_instance_ix');
                $table->index(['platform_type', 'external_message_id'], 'collab_card_message_ix');
                $table->unique(['approval_step_id', 'recipient_user_id', 'platform_type'], 'collab_card_step_recipient_uq');
            });
        }

        if (! Schema::hasTable('calendar_sync_bindings')) {
            Schema::create('calendar_sync_bindings', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->uuid('user_id');
                $table->string('provider', 40);
                $table->string('external_calendar_id', 255);
                $table->string('external_calendar_name', 255)->nullable();
                $table->string('sync_direction', 30)->default('bi_directional');
                $table->boolean('sync_crm_meetings')->default(true);
                $table->boolean('sync_field_service_visits')->default(true);
                $table->boolean('sync_approved_leaves')->default(false);
                $table->boolean('sync_tax_deadlines')->default(false);
                $table->text('delta_sync_token')->nullable();
                $table->timestamp('last_synced_at')->nullable();
                $table->text('last_sync_error')->nullable();
                $table->uuid('created_by')->nullable();
                $table->uuid('updated_by')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'user_id'], 'collab_cal_user_ix');
                $table->index(['tenant_id', 'provider'], 'collab_cal_provider_ix');
            });
        }

        if (! Schema::hasTable('calendar_synced_event_mappings')) {
            Schema::create('calendar_synced_event_mappings', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->foreignUuid('binding_id')->constrained('calendar_sync_bindings')->cascadeOnDelete();
                $table->string('erp_entity_type', 30);
                $table->string('erp_entity_id', 64);
                $table->string('external_event_id', 255);
                $table->string('external_etag', 255)->nullable();
                $table->string('last_synced_hash', 80);
                $table->timestamp('event_ends_at')->nullable();
                $table->uuid('created_by')->nullable();
                $table->uuid('updated_by')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'binding_id', 'erp_entity_type', 'erp_entity_id'], 'collab_map_entity_ix');
                $table->index(['binding_id', 'external_event_id'], 'collab_map_external_ix');
            });
        }

        if (! Schema::hasTable('collaboration_user_identities')) {
            Schema::create('collaboration_user_identities', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->uuid('user_id');
                $table->string('platform_type', 40);
                $table->string('external_user_id', 160);
                $table->string('external_email', 255)->nullable();
                $table->text('encrypted_oauth_tokens_json')->nullable();
                $table->timestamp('verified_at')->nullable();
                $table->uuid('created_by')->nullable();
                $table->uuid('updated_by')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'user_id', 'platform_type'], 'collab_ident_user_ix');
                $table->index(['tenant_id', 'platform_type', 'external_user_id'], 'collab_ident_external_ix');
            });
        }
    }

    public function down(): void
    {
        Schema::dropIfExists('collaboration_user_identities');
        Schema::dropIfExists('calendar_synced_event_mappings');
        Schema::dropIfExists('calendar_sync_bindings');
        Schema::dropIfExists('interactive_approval_card_deliveries');
        Schema::dropIfExists('collaboration_workspace_integrations');
    }
};

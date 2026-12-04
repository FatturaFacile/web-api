<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Issue #389 (Mod 143) — omnichannel messaging: the channel accounts (WhatsApp Cloud API, Telegram bot, SMS gateways), the pre-approved templates,
 * the conversation threads of the shared inbox, the delivery log with the cascade fallback chain and the per channel consent register.
 * Tenant isolation is the application level TenantScope (nullable tenant_id on every row). JSON columns instead of JSONB, encrypted secrets stored
 * as text, no engine specific SQL (SQLite and PostgreSQL).
 */
return new class extends Migration
{
    public function up(): void
    {
        if (! Schema::hasTable('omni_messaging_accounts')) {
            Schema::create('omni_messaging_accounts', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->string('channel_type', 40);
                $table->string('display_name', 160);
                $table->string('waba_phone_number_id', 60)->nullable();
                $table->string('waba_business_account_id', 60)->nullable();
                $table->string('telegram_bot_username', 120)->nullable();
                $table->string('alphanumeric_sender_id', 11)->nullable();
                $table->string('agcom_alias_registration_code', 60)->nullable();
                $table->text('api_credentials_encrypted')->nullable();
                $table->text('webhook_secret')->nullable();
                $table->json('opt_out_keywords')->nullable();
                $table->unsignedInteger('fallback_delay_minutes')->default(5);
                $table->boolean('is_active')->default(true);
                $table->boolean('is_default_for_channel')->default(false);
                $table->uuid('created_by')->nullable();
                $table->uuid('updated_by')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'channel_type', 'is_active'], 'omni_acc_tenant_channel_ix');
            });
        }

        if (! Schema::hasTable('omni_message_templates')) {
            Schema::create('omni_message_templates', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->foreignUuid('account_id')->constrained('omni_messaging_accounts')->cascadeOnDelete();
                $table->string('template_code', 80);
                $table->string('external_template_name', 120)->nullable();
                $table->string('category', 20);
                $table->string('locale_code', 8);
                $table->string('header_media_type', 20)->default('none');
                $table->text('body_text');
                $table->json('body_placeholders_schema')->nullable();
                $table->json('interactive_buttons')->nullable();
                $table->string('approval_status', 20)->default('draft');
                $table->boolean('is_active')->default(true);
                $table->uuid('created_by')->nullable();
                $table->uuid('updated_by')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['tenant_id', 'account_id', 'template_code', 'locale_code'], 'omni_tpl_code_locale_uq');
                $table->index(['tenant_id', 'approval_status', 'is_active'], 'omni_tpl_tenant_status_ix');
            });
        }

        if (! Schema::hasTable('omni_conversation_threads')) {
            Schema::create('omni_conversation_threads', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->foreignUuid('contact_id')->nullable()->constrained('contacts')->nullOnDelete();
                $table->foreignUuid('account_id')->nullable()->constrained('omni_messaging_accounts')->nullOnDelete();
                $table->string('recipient_phone_e164', 20)->nullable();
                $table->string('recipient_telegram_chat_id', 40)->nullable();
                $table->string('linked_entity_type', 20)->nullable();
                $table->uuid('linked_entity_id')->nullable();
                $table->string('preferred_channel', 40);
                $table->foreignUuid('assigned_user_id')->nullable()->constrained('users')->nullOnDelete();
                $table->string('status', 20)->default('open');
                $table->unsignedInteger('unread_count')->default(0);
                $table->timestamp('last_message_at')->nullable();
                $table->timestamp('last_inbound_at')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'recipient_phone_e164'], 'omni_thr_phone_ix');
                $table->index(['tenant_id', 'recipient_telegram_chat_id'], 'omni_thr_chat_ix');
                $table->index(['tenant_id', 'status', 'last_message_at'], 'omni_thr_status_ix');
                $table->index(['tenant_id', 'linked_entity_type', 'linked_entity_id'], 'omni_thr_entity_ix');
                $table->index(['tenant_id', 'assigned_user_id'], 'omni_thr_assignee_ix');
            });
        }

        if (! Schema::hasTable('omni_message_delivery_logs')) {
            Schema::create('omni_message_delivery_logs', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->foreignUuid('thread_id')->constrained('omni_conversation_threads')->cascadeOnDelete();
                $table->foreignUuid('account_id')->nullable()->constrained('omni_messaging_accounts')->nullOnDelete();
                $table->foreignUuid('template_id')->nullable()->constrained('omni_message_templates')->nullOnDelete();
                $table->string('channel_type', 40);
                $table->string('direction', 10);
                $table->string('external_message_id', 120)->nullable();
                $table->string('sender_identifier', 80)->nullable();
                $table->string('recipient_identifier', 80)->nullable();
                $table->text('message_body');
                $table->string('attachment_document_type', 40)->nullable();
                $table->string('attachment_storage_path', 255)->nullable();
                $table->text('payment_link_url')->nullable();
                $table->string('category', 20)->nullable();
                $table->json('interactive_payload')->nullable();
                $table->string('delivery_status', 24)->default('queued');
                $table->text('failure_reason')->nullable();
                $table->boolean('is_fallback_attempt')->default(false);
                $table->boolean('is_system')->default(false);
                $table->uuid('parent_message_id')->nullable();
                $table->decimal('cost_credits_used', 10, 4)->default(0);
                $table->timestamp('queued_at')->nullable();
                $table->timestamp('sent_at')->nullable();
                $table->timestamp('delivered_at')->nullable();
                $table->timestamp('read_at')->nullable();
                $table->timestamp('replied_at')->nullable();
                $table->uuid('created_by')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'thread_id', 'created_at'], 'omni_log_thread_ix');
                $table->index(['account_id', 'external_message_id'], 'omni_log_external_ix');
                $table->index(['tenant_id', 'delivery_status'], 'omni_log_status_ix');
                $table->index('parent_message_id', 'omni_log_parent_ix');
                $table->foreign('parent_message_id', 'omni_log_parent_fk')->references('id')->on('omni_message_delivery_logs')->nullOnDelete();
            });
        }

        if (! Schema::hasTable('omni_contact_consents')) {
            Schema::create('omni_contact_consents', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->foreignUuid('contact_id')->nullable()->constrained('contacts')->nullOnDelete();
                $table->string('phone_e164', 20);
                $table->string('channel_type', 40);
                $table->boolean('utility_opt_in')->default(false);
                $table->boolean('marketing_opt_in')->default(false);
                $table->timestamp('opted_out_at')->nullable();
                $table->string('opt_out_reason', 255)->nullable();
                $table->string('consent_source', 60);
                $table->timestamp('recorded_at');
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['tenant_id', 'phone_e164', 'channel_type'], 'omni_consent_phone_channel_uq');
                $table->index(['tenant_id', 'contact_id'], 'omni_consent_contact_ix');
            });
        }
    }

    public function down(): void
    {
        Schema::dropIfExists('omni_contact_consents');
        Schema::dropIfExists('omni_message_delivery_logs');
        Schema::dropIfExists('omni_conversation_threads');
        Schema::dropIfExists('omni_message_templates');
        Schema::dropIfExists('omni_messaging_accounts');
    }
};

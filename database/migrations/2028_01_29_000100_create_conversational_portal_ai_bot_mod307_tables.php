<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Schema;

/**
 * Issue #553 (Mod 307) — Conversational portal AI bot for customers and suppliers: channel configuration, sessions bound to the authenticated account,
 * messages with rich cards and guardrail verdicts, the audit of every tool call, the multilingual knowledge base (RAG) and the handoffs to the customer care.
 * Tenant isolation is the application level TenantScope (nullable tenant_id; null rows are global read-only knowledge). On PostgreSQL the tables are also
 * protected by row level security keyed on the `app.tenant_id` setting, and the knowledge chunks get a pgvector column when the extension is installed.
 * JSON columns instead of JSONB and no engine specific SQL outside the guarded PostgreSQL block (SQLite and PostgreSQL).
 */
return new class extends Migration
{
    private const array TENANT_TABLES = [
        'chatbot_channel_configs', 'chatbot_sessions', 'chatbot_messages', 'chatbot_tool_audit', 'chatbot_knowledge_chunks', 'human_agent_handoffs',
    ];

    public function up(): void
    {
        $this->channelConfigs();
        $this->sessions();
        $this->messages();
        $this->toolAudit();
        $this->knowledgeChunks();
        $this->handoffs();
        $this->postgresExtras();
    }

    public function down(): void
    {
        foreach (array_reverse(self::TENANT_TABLES) as $table) {
            Schema::dropIfExists($table);
        }
    }

    private function base(Blueprint $table): void
    {
        $table->uuid('id')->primary();
        $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
    }

    private function audit(Blueprint $table): void
    {
        $table->uuid('created_by')->nullable();
        $table->uuid('updated_by')->nullable();
        $table->uuid('deleted_by')->nullable();
        $table->timestamps();
        $table->softDeletes();
    }

    private function channelConfigs(): void
    {
        if (Schema::hasTable('chatbot_channel_configs')) {
            return;
        }

        Schema::create('chatbot_channel_configs', function (Blueprint $table): void {
            $this->base($table);
            $table->string('name', 120);
            $table->string('channel', 20);
            $table->string('public_key', 64)->unique();
            $table->boolean('is_enabled')->default(true);
            $table->json('enabled_locales');
            $table->string('default_locale', 5)->default('en');
            $table->json('persona')->nullable();
            $table->json('business_hours')->nullable();
            $table->decimal('handoff_sentiment_threshold', 4, 2)->default(-0.4);
            $table->unsignedSmallInteger('max_fallback_turns')->default(3);
            $table->json('human_request_triggers')->nullable();
            $table->unsignedSmallInteger('rate_limit_per_minute')->default(20);
            $table->json('allowed_tools')->nullable();
            $table->json('widget_appearance')->nullable();
            $table->text('credentials')->nullable();
            $table->text('webhook_secret')->nullable();
            $this->audit($table);

            $table->index(['tenant_id', 'channel']);
        });
    }

    private function sessions(): void
    {
        if (Schema::hasTable('chatbot_sessions')) {
            return;
        }

        Schema::create('chatbot_sessions', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('channel_config_id')->nullable()->constrained('chatbot_channel_configs')->nullOnDelete();
            $table->string('channel', 20);
            $table->string('party_role', 12);
            $table->uuid('account_id')->nullable();
            $table->uuid('user_id')->nullable();
            $table->string('external_identity', 190)->nullable();
            $table->string('access_token_hash', 64)->nullable();
            $table->string('locale', 5)->default('en');
            $table->string('status', 20)->default('active');
            $table->decimal('sentiment_score', 4, 2)->nullable();
            $table->unsignedSmallInteger('fallback_count')->default(0);
            $table->unsignedSmallInteger('blocked_input_count')->default(0);
            $table->text('context_summary')->nullable();
            $table->json('metadata')->nullable();
            $table->unsignedSmallInteger('rating')->nullable();
            $table->text('rating_comment')->nullable();
            $table->timestamp('started_at')->nullable();
            $table->timestamp('last_activity_at')->nullable();
            $table->timestamp('closed_at')->nullable();
            $this->audit($table);

            $table->index(['tenant_id', 'status']);
            $table->index(['tenant_id', 'account_id']);
            $table->index(['channel', 'external_identity']);
        });
    }

    private function messages(): void
    {
        if (Schema::hasTable('chatbot_messages')) {
            return;
        }

        Schema::create('chatbot_messages', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('session_id')->constrained('chatbot_sessions')->cascadeOnDelete();
            $table->unsignedInteger('sequence');
            $table->string('sender_type', 12);
            $table->uuid('sender_user_id')->nullable();
            $table->text('content');
            $table->text('sanitized_content');
            $table->string('locale', 5)->nullable();
            $table->json('cards')->nullable();
            $table->json('citations')->nullable();
            $table->json('verified_facts')->nullable();
            $table->string('guardrail_status', 10)->default('verified');
            $table->json('guardrail_notes')->nullable();
            $table->decimal('sentiment_score', 4, 2)->nullable();
            $table->unsignedInteger('tokens_in')->default(0);
            $table->unsignedInteger('tokens_out')->default(0);
            $table->unsignedInteger('latency_ms')->default(0);
            $this->audit($table);

            $table->unique(['session_id', 'sequence']);
            $table->index(['tenant_id', 'session_id']);
        });
    }

    private function toolAudit(): void
    {
        if (Schema::hasTable('chatbot_tool_audit')) {
            return;
        }

        Schema::create('chatbot_tool_audit', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('session_id')->constrained('chatbot_sessions')->cascadeOnDelete();
            $table->uuid('message_id')->nullable();
            $table->string('tool_name', 80);
            $table->json('arguments')->nullable();
            $table->json('stripped_arguments')->nullable();
            $table->uuid('context_tenant_id')->nullable();
            $table->uuid('context_account_id')->nullable();
            $table->string('party_role', 12);
            $table->string('outcome', 24);
            $table->unsignedInteger('latency_ms')->default(0);
            $table->string('result_hash', 64)->nullable();
            $table->text('error')->nullable();
            $this->audit($table);

            $table->index(['tenant_id', 'session_id']);
            $table->index(['tenant_id', 'outcome']);
        });
    }

    private function knowledgeChunks(): void
    {
        if (Schema::hasTable('chatbot_knowledge_chunks')) {
            return;
        }

        Schema::create('chatbot_knowledge_chunks', function (Blueprint $table): void {
            $this->base($table);
            $table->string('locale', 2);
            $table->string('source_type', 12);
            $table->string('source_id', 64)->nullable();
            $table->string('source_title', 190);
            $table->string('section_ref', 190)->nullable();
            $table->string('page_ref', 40)->nullable();
            $table->text('content');
            $table->text('content_normalized');
            $table->string('content_hash', 64);
            $table->json('embedding')->nullable();
            $table->boolean('is_active')->default(true);
            $table->timestamp('indexed_at')->nullable();
            $this->audit($table);

            $table->index(['tenant_id', 'locale', 'is_active']);
            $table->index(['tenant_id', 'source_type', 'source_id']);
        });
    }

    private function handoffs(): void
    {
        if (Schema::hasTable('human_agent_handoffs')) {
            return;
        }

        Schema::create('human_agent_handoffs', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('session_id')->constrained('chatbot_sessions')->cascadeOnDelete();
            $table->string('trigger_reason', 24);
            $table->string('status', 16)->default('queued');
            $table->string('priority', 8)->default('normal');
            $table->string('queue', 40)->default('customer_care');
            $table->uuid('assigned_user_id')->nullable();
            $table->uuid('helpdesk_ticket_id')->nullable();
            $table->decimal('sentiment_score', 4, 2)->nullable();
            $table->json('summary')->nullable();
            $table->timestamp('sla_due_at')->nullable();
            $table->timestamp('claimed_at')->nullable();
            $table->timestamp('resolved_at')->nullable();
            $table->text('resolution_note')->nullable();
            $this->audit($table);

            $table->index(['tenant_id', 'status', 'priority']);
            $table->index(['tenant_id', 'assigned_user_id']);
        });
    }

    /**
     * PostgreSQL only: row level security keyed on the `app.tenant_id` setting (rows stay visible when the setting is empty so the console and the jobs of the
     * application, which scope by the TenantScope, keep working) and the pgvector column of the knowledge chunks when the extension is available.
     */
    private function postgresExtras(): void
    {
        if (DB::getDriverName() !== 'pgsql') {
            return;
        }

        foreach (self::TENANT_TABLES as $table) {
            DB::statement(sprintf('ALTER TABLE %s ENABLE ROW LEVEL SECURITY', $table));
            DB::statement(sprintf('DROP POLICY IF EXISTS %s_tenant_isolation ON %s', $table, $table));
            DB::statement(sprintf(
                "CREATE POLICY %s_tenant_isolation ON %s USING (tenant_id IS NULL OR COALESCE(current_setting('app.tenant_id', true), '') = '' OR CAST(tenant_id AS TEXT) = current_setting('app.tenant_id', true))",
                $table,
                $table,
            ));
        }

        $available = DB::selectOne("SELECT 1 AS present FROM pg_available_extensions WHERE name = 'vector'");

        if ($available !== null) {
            DB::statement('CREATE EXTENSION IF NOT EXISTS vector');
            DB::statement('ALTER TABLE chatbot_knowledge_chunks ADD COLUMN IF NOT EXISTS embedding_vector vector(1536)');
        }
    }
};

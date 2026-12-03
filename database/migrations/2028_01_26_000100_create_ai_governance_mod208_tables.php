<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Issue #454 (Mod 208) — AI governance and PII gateway: the tenant AI policy, the sovereign LLM routing rules, the token budgets and the append only
 * token ledger, the immutable (hash chained) transparency register of the AI executions and the opt-out register (nLPD / GDPR right to object).
 * The pseudonymisation vault is never a table: it lives in an encrypted cache with a TTL. JSON columns instead of JSONB and no engine specific SQL
 * (SQLite and PostgreSQL). Tenant isolation is the application level TenantScope.
 */
return new class extends Migration
{
    public function up(): void
    {
        $this->policies();
        $this->routing();
        $this->budgets();
        $this->ledgers();
        $this->auditLogs();
        $this->optOuts();
    }

    public function down(): void
    {
        foreach (['ai_opt_outs', 'ai_audit_logs', 'ai_token_ledgers', 'ai_token_budgets', 'tenant_llm_routing_policies', 'tenant_ai_policies'] as $table) {
            Schema::dropIfExists($table);
        }
    }

    private function base(Blueprint $table): void
    {
        $table->uuid('id')->primary();
        $table->foreignUuid('tenant_id')->constrained('tenants')->cascadeOnDelete();
    }

    private function policies(): void
    {
        if (Schema::hasTable('tenant_ai_policies')) {
            return;
        }

        Schema::create('tenant_ai_policies', function (Blueprint $table): void {
            $this->base($table);
            $table->boolean('is_ai_enabled')->default(true);
            $table->string('default_redaction_mode', 20)->default('strict');
            $table->unsignedInteger('vault_ttl_seconds')->default(300);
            $table->boolean('require_hitl_for_accounting')->default(true);
            $table->boolean('require_hitl_for_tax')->default(true);
            $table->boolean('require_hitl_for_hr')->default(true);
            $table->boolean('zero_data_retention_enforced')->default(false);
            $table->json('allowed_regions')->nullable();
            $table->json('pii_entity_rules')->nullable();
            $table->uuid('created_by')->nullable();
            $table->uuid('updated_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique('tenant_id', 'aipol_tenant_uq');
        });
    }

    private function routing(): void
    {
        if (Schema::hasTable('tenant_llm_routing_policies')) {
            return;
        }

        Schema::create('tenant_llm_routing_policies', function (Blueprint $table): void {
            $this->base($table);
            $table->string('data_sensitivity_class', 40);
            // Null = every feature of the sensitivity class.
            $table->string('feature_module', 40)->nullable();
            $table->string('primary_provider', 40);
            $table->string('fallback_provider', 40)->nullable();
            $table->string('model_name', 120);
            $table->string('endpoint_url', 500)->nullable();
            $table->string('region_code', 4);
            $table->boolean('is_sovereign_local')->default(false);
            $table->boolean('zero_data_retention')->default(false);
            $table->string('fallback_model_name', 120)->nullable();
            $table->string('fallback_endpoint_url', 500)->nullable();
            $table->string('fallback_region_code', 4)->nullable();
            $table->boolean('fallback_zero_data_retention')->default(false);
            // Laravel encrypted cast: the key of the provider never leaves the server.
            $table->text('encrypted_api_key')->nullable();
            $table->unsignedInteger('max_tokens_per_request')->default(4096);
            $table->decimal('temperature_cap', 3, 2)->default(1.00);
            $table->boolean('is_active')->default(true);
            $table->uuid('created_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'data_sensitivity_class', 'is_active'], 'airoute_lookup_idx');
        });
    }

    private function budgets(): void
    {
        if (Schema::hasTable('ai_token_budgets')) {
            return;
        }

        Schema::create('ai_token_budgets', function (Blueprint $table): void {
            $this->base($table);
            $table->uuid('department_id')->nullable();
            $table->uuid('user_id')->nullable();
            $table->string('feature_code', 40)->default('all');
            $table->string('period_type', 20)->default('monthly');
            $table->string('currency', 3)->default('CHF');
            // Null = no cap on that measure.
            $table->unsignedBigInteger('monthly_token_limit')->nullable();
            $table->decimal('monthly_cost_limit', 12, 4)->nullable();
            $table->unsignedTinyInteger('alert_threshold_percent')->default(80);
            $table->boolean('hard_cap_enabled')->default(true);
            $table->dateTime('last_alert_sent_at')->nullable();
            $table->uuid('created_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'user_id'], 'aibud_user_idx');
            $table->index(['tenant_id', 'department_id'], 'aibud_dept_idx');
            $table->index(['tenant_id', 'feature_code'], 'aibud_feature_idx');
        });
    }

    private function ledgers(): void
    {
        if (Schema::hasTable('ai_token_ledgers')) {
            return;
        }

        Schema::create('ai_token_ledgers', function (Blueprint $table): void {
            $this->base($table);
            $table->uuid('user_id')->nullable();
            $table->uuid('department_id')->nullable();
            $table->uuid('audit_log_id')->nullable();
            $table->string('feature_code', 40);
            $table->string('provider', 40);
            $table->string('model_name', 120);
            $table->string('region_code', 4);
            $table->unsignedInteger('input_tokens')->default(0);
            $table->unsignedInteger('output_tokens')->default(0);
            $table->unsignedInteger('total_tokens')->default(0);
            // Price of 1000 tokens in the currency of the row.
            $table->decimal('unit_input_cost', 12, 6)->default(0);
            $table->decimal('unit_output_cost', 12, 6)->default(0);
            $table->decimal('estimated_cost', 14, 6)->default(0);
            $table->string('currency', 3)->default('CHF');
            $table->string('billing_period', 7);
            $table->timestamp('created_at')->nullable();

            $table->index(['tenant_id', 'billing_period'], 'ailed_period_idx');
            $table->index(['tenant_id', 'billing_period', 'user_id'], 'ailed_user_idx');
            $table->index(['tenant_id', 'billing_period', 'department_id'], 'ailed_dept_idx');
            $table->index(['tenant_id', 'billing_period', 'feature_code'], 'ailed_feature_idx');
        });
    }

    private function auditLogs(): void
    {
        if (Schema::hasTable('ai_audit_logs')) {
            return;
        }

        Schema::create('ai_audit_logs', function (Blueprint $table): void {
            $this->base($table);
            // Position in the hash chain of the tenant.
            $table->unsignedBigInteger('chain_sequence');
            $table->string('previous_hash', 64);
            $table->string('payload_hash', 64);
            $table->uuid('user_id')->nullable();
            $table->string('correlation_id', 64);
            $table->string('feature_code', 40);
            $table->string('data_sensitivity_class', 40);
            $table->string('action_category', 20)->default('none');
            $table->string('provider_used', 40)->nullable();
            $table->string('model_used', 120)->nullable();
            $table->string('region_code', 4)->nullable();
            $table->boolean('is_sovereign_route')->default(false);
            $table->unsignedInteger('pii_entities_detected_count')->default(0);
            // Counts per kind only: raw personal data never reaches the register.
            $table->json('pii_entity_types_summary')->nullable();
            $table->text('prompt_sanitized_preview')->nullable();
            $table->text('response_sanitized_preview')->nullable();
            $table->string('status', 40);
            $table->boolean('requires_hitl')->default(false);
            $table->string('hitl_status', 20)->default('not_required');
            $table->uuid('hitl_reviewed_by')->nullable();
            $table->dateTime('hitl_reviewed_at')->nullable();
            $table->text('hitl_notes')->nullable();
            $table->unsignedInteger('latency_ms')->default(0);
            $table->timestamp('created_at')->nullable();
            $table->timestamp('updated_at')->nullable();

            $table->unique(['tenant_id', 'chain_sequence'], 'aiaud_chain_uq');
            $table->index(['tenant_id', 'created_at'], 'aiaud_created_idx');
            $table->index(['tenant_id', 'status'], 'aiaud_status_idx');
            $table->index(['tenant_id', 'hitl_status'], 'aiaud_hitl_idx');
            $table->index(['tenant_id', 'correlation_id'], 'aiaud_corr_idx');
        });
    }

    private function optOuts(): void
    {
        if (Schema::hasTable('ai_opt_outs')) {
            return;
        }

        Schema::create('ai_opt_outs', function (Blueprint $table): void {
            $this->base($table);
            $table->string('subject_type', 20);
            $table->uuid('subject_id');
            $table->text('reason')->nullable();
            $table->uuid('opted_out_by')->nullable();
            $table->dateTime('opted_out_at');
            $table->dateTime('revoked_at')->nullable();
            $table->uuid('revoked_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'subject_type', 'subject_id'], 'aioptout_subject_idx');
        });
    }
};

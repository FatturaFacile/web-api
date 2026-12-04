<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Schema;

/**
 * Issue #365 (Mod 119) — Multi-AI and LLM orchestrator: the routing policy of every task capability of a company (primary and fallback
 * provider, model, endpoint, encrypted API key, data residency, PII scrubbing, monthly budget), the multi-tenant RAG chunks with their
 * embeddings, and the telemetry of every AI invocation (tokens, cost, latency, cache, redactions, status).
 *
 * Tenant isolation is the application level TenantScope (nullable tenant_id on every row). The embedding column is a native pgvector
 * `vector(1536)` with an HNSW cosine index when the PostgreSQL server has the extension; on SQLite (local development and tests) and on a
 * PostgreSQL server without the extension it is a JSON text column and the similarity is computed by the application after the tenant and
 * permission filter ran in SQL. The vector extension is created only on PostgreSQL, so the migration runs unchanged on both engines.
 */
return new class extends Migration
{
    public function up(): void
    {
        $this->routingPolicies();
        $this->ragChunks();
        $this->telemetries();
    }

    public function down(): void
    {
        foreach (['ai_invocation_telemetries', 'rag_vector_document_chunks', 'tenant_ai_provider_routings'] as $table) {
            Schema::dropIfExists($table);
        }
    }

    private function routingPolicies(): void
    {
        if (Schema::hasTable('tenant_ai_provider_routings')) {
            return;
        }

        Schema::create('tenant_ai_provider_routings', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->string('task_capability', 40);
            $table->string('primary_provider', 30);
            $table->string('fallback_provider', 30)->nullable();
            $table->string('model_identifier', 160);
            $table->string('fallback_model_identifier', 160)->nullable();
            $table->string('endpoint_base_url', 500)->nullable();
            // Laravel `encrypted` cast: ciphertext, never a plain key. TEXT because the ciphertext is longer than the key.
            $table->text('encrypted_api_key')->nullable();
            // The fallback may be another vendor or a local server on another host: it has its own endpoint and key.
            $table->string('fallback_endpoint_base_url', 500)->nullable();
            $table->text('fallback_encrypted_api_key')->nullable();
            $table->string('data_residency_mode', 30)->default('CloudAllowed');
            $table->boolean('enable_pii_scrubbing_before_cloud_call')->default(true);
            $table->decimal('monthly_token_budget_cap_amount', 14, 2)->nullable();
            $table->string('budget_currency', 3)->default('CHF');
            $table->boolean('degrade_to_local_on_budget_exceeded')->default(true);
            $table->boolean('is_active')->default(true);
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'task_capability'], 'tenant_ai_routings_tenant_capability_unique');
            $table->index(['tenant_id', 'is_active']);
        });
    }

    private function ragChunks(): void
    {
        if (Schema::hasTable('rag_vector_document_chunks')) {
            return;
        }

        $native = $this->nativeVectorAvailable();

        if ($native) {
            DB::statement('CREATE EXTENSION IF NOT EXISTS vector');
        }

        Schema::create('rag_vector_document_chunks', function (Blueprint $table) use ($native): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->string('source_entity_type', 80);
            $table->string('source_entity_id', 64);
            $table->string('required_rbac_permission', 120)->nullable();
            $table->unsignedInteger('chunk_index');
            $table->text('chunk_text');
            if (! $native) {
                $table->text('embedding_vector')->nullable();
            }
            $table->json('metadata_json')->nullable();
            $table->timestamps();

            $table->index(['tenant_id', 'source_entity_type', 'source_entity_id'], 'rag_chunks_entity_index');
            $table->index(['tenant_id', 'required_rbac_permission'], 'rag_chunks_permission_index');
            $table->unique(['tenant_id', 'source_entity_type', 'source_entity_id', 'chunk_index'], 'rag_chunks_entity_chunk_unique');
        });

        if ($native) {
            DB::statement('ALTER TABLE rag_vector_document_chunks ADD COLUMN embedding_vector vector(1536)');
            DB::statement('CREATE INDEX rag_chunks_embedding_hnsw ON rag_vector_document_chunks USING hnsw (embedding_vector vector_cosine_ops)');
        }
    }

    private function telemetries(): void
    {
        if (Schema::hasTable('ai_invocation_telemetries')) {
            return;
        }

        Schema::create('ai_invocation_telemetries', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->uuid('user_id')->nullable();
            $table->string('task_capability', 40);
            $table->string('provider_used', 30);
            $table->string('model_used', 160);
            $table->boolean('is_fallback')->default(false);
            $table->boolean('is_cache_hit')->default(false);
            $table->unsignedInteger('input_tokens')->default(0);
            $table->unsignedInteger('output_tokens')->default(0);
            $table->decimal('estimated_cost', 12, 6)->default(0);
            $table->string('currency', 3)->default('CHF');
            $table->unsignedInteger('latency_ms')->default(0);
            $table->unsignedInteger('pii_redacted_count')->default(0);
            $table->string('status', 30);
            $table->string('error_code', 80)->nullable();
            $table->timestamp('created_at')->nullable();

            $table->index(['tenant_id', 'created_at'], 'ai_telemetry_tenant_created_index');
            $table->index(['tenant_id', 'task_capability', 'created_at'], 'ai_telemetry_capability_index');
        });
    }

    private function nativeVectorAvailable(): bool
    {
        if (DB::getDriverName() !== 'pgsql') {
            return false;
        }

        return DB::selectOne("SELECT 1 AS available FROM pg_available_extensions WHERE name = 'vector'") !== null;
    }
};

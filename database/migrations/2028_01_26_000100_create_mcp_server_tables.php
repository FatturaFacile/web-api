<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * MCP (Model Context Protocol) server: one connection per AI client of a tenant (hashed bearer token, scopes, allowed
 * tools) and an append-only audit log of every JSON-RPC call. Plain portable column types, so it runs unchanged on
 * SQLite and PostgreSQL.
 */
return new class extends Migration
{
    public function up(): void
    {
        Schema::create('mcp_connections', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->string('name', 100);
            $table->string('client_type', 30)->default('custom');
            $table->string('token_prefix', 16);
            $table->string('token_hash', 64)->unique();
            $table->json('scopes');
            $table->json('allowed_tools');
            $table->json('client_info')->nullable();
            $table->string('protocol_version', 20)->nullable();
            $table->timestamp('expires_at')->nullable();
            $table->timestamp('last_connected_at')->nullable();
            $table->timestamp('revoked_at')->nullable();
            $table->timestamps();
            $table->softDeletes();
            $table->uuid('created_by')->nullable();
            $table->uuid('updated_by')->nullable();
            $table->uuid('deleted_by')->nullable();

            $table->index(['tenant_id', 'revoked_at']);
        });

        Schema::create('mcp_tool_calls', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('mcp_connection_id')->constrained('mcp_connections')->cascadeOnDelete();
            $table->string('rpc_method', 60);
            $table->string('tool_name', 80)->nullable();
            $table->json('arguments')->nullable();
            $table->string('status', 20);
            $table->integer('error_code')->nullable();
            $table->string('error_message', 500)->nullable();
            $table->unsignedInteger('duration_ms')->default(0);
            $table->timestamps();
            $table->softDeletes();
            $table->uuid('created_by')->nullable();
            $table->uuid('updated_by')->nullable();
            $table->uuid('deleted_by')->nullable();

            $table->index(['tenant_id', 'created_at']);
            $table->index(['mcp_connection_id', 'created_at']);
        });
    }

    public function down(): void
    {
        Schema::dropIfExists('mcp_tool_calls');
        Schema::dropIfExists('mcp_connections');
    }
};

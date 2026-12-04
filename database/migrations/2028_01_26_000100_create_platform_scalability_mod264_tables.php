<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Issue #264 — persistent background task tracking (status, progress, error report, artifact) and the per plan scale limits (API rate, concurrent
 * heavy jobs, batch and payload ceilings). Tenant isolation is the application level TenantScope (scale_plans rows with a null tenant_id are the global
 * plans, a row of a tenant overrides them). No engine specific SQL (SQLite and PostgreSQL).
 */
return new class extends Migration
{
    public function up(): void
    {
        if (! Schema::hasTable('background_tasks')) {
            Schema::create('background_tasks', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->uuid('user_id')->nullable();
                $table->string('type', 60);
                $table->string('queue', 40)->default('default');
                $table->string('status', 20)->default('pending');
                $table->string('idempotency_key', 120)->nullable();
                $table->string('title', 160)->nullable();
                $table->unsignedTinyInteger('progress')->default(0);
                $table->unsignedBigInteger('total_rows')->nullable();
                $table->unsignedBigInteger('processed_rows')->default(0);
                $table->unsignedBigInteger('failed_rows')->default(0);
                $table->unsignedSmallInteger('attempts')->default(0);
                $table->json('parameters')->nullable();
                $table->json('result')->nullable();
                $table->string('error_code', 60)->nullable();
                $table->text('error_message')->nullable();
                $table->string('input_path', 255)->nullable();
                $table->string('artifact_disk', 40)->nullable();
                $table->string('artifact_path', 255)->nullable();
                $table->string('artifact_name', 160)->nullable();
                $table->string('artifact_mime', 80)->nullable();
                $table->string('error_report_path', 255)->nullable();
                $table->timestamp('started_at')->nullable();
                $table->timestamp('finished_at')->nullable();
                $table->timestamp('cancel_requested_at')->nullable();
                $table->timestamp('expires_at')->nullable();
                $table->timestamps();
                $table->softDeletes();
                $table->uuid('created_by')->nullable();
                $table->uuid('updated_by')->nullable();
                $table->uuid('deleted_by')->nullable();

                $table->index(['tenant_id', 'status', 'created_at'], 'bgt_tenant_status_created_idx');
                $table->index(['tenant_id', 'user_id', 'created_at'], 'bgt_tenant_user_created_idx');
                $table->index(['tenant_id', 'type', 'created_at'], 'bgt_tenant_type_created_idx');
                $table->unique(['tenant_id', 'idempotency_key'], 'bgt_tenant_idempotency_unique');
            });
        }

        if (! Schema::hasTable('scale_plans')) {
            Schema::create('scale_plans', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->string('plan_code', 50);
                $table->unsignedInteger('api_requests_per_minute');
                $table->unsignedInteger('api_requests_per_user_per_minute');
                $table->unsignedSmallInteger('concurrent_heavy_jobs');
                $table->unsignedInteger('max_batch_rows');
                $table->unsignedInteger('max_payload_kb');
                $table->unsignedBigInteger('max_export_rows');
                $table->timestamps();
                $table->softDeletes();
                $table->uuid('created_by')->nullable();
                $table->uuid('updated_by')->nullable();
                $table->uuid('deleted_by')->nullable();

                $table->unique(['tenant_id', 'plan_code'], 'scale_plans_tenant_code_unique');
            });
        }
    }

    public function down(): void
    {
        Schema::dropIfExists('scale_plans');
        Schema::dropIfExists('background_tasks');
    }
};

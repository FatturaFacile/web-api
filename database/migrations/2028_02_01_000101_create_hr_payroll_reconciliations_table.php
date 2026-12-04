<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * The snapshot stored when a payroll month is locked after the reconciliation (quadratura): the payable-hours breakdown
 * per employee, the anomalies found at lock time and the acknowledged override reason when blocking anomalies were
 * overridden. Several rows may exist for the same month (a reopened month locked again): only the latest is active.
 * Cross-module references are plain uuid columns.
 */
return new class extends Migration
{
    public function up(): void
    {
        Schema::create('hr_payroll_reconciliations', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->integer('year');
            $table->integer('month');
            $table->uuid('time_period_closing_id')->nullable();
            $table->string('status', 16)->default('active');
            $table->unsignedInteger('blocking_count')->default(0);
            $table->unsignedInteger('warning_count')->default(0);
            $table->text('override_reason')->nullable();
            $table->timestamp('locked_at')->nullable();
            $table->uuid('locked_by')->nullable();
            $table->json('totals')->nullable();
            $table->json('employees')->nullable();
            $table->json('anomalies')->nullable();
            $table->timestamps();
            $table->softDeletes();
            $table->uuid('created_by')->nullable();
            $table->uuid('updated_by')->nullable();
            $table->uuid('deleted_by')->nullable();

            $table->index(['tenant_id', 'year', 'month', 'status'], 'hr_payroll_recon_period_idx');
            $table->index(['tenant_id', 'time_period_closing_id'], 'hr_payroll_recon_closing_idx');
        });
    }

    public function down(): void
    {
        Schema::dropIfExists('hr_payroll_reconciliations');
    }
};

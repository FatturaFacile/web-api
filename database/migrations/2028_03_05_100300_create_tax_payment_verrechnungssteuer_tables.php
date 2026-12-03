<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Tax payment compliance, Swiss Verrechnungssteuer (withholding tax, 35%): the declaration of a taxable benefit such as a dividend
 * (ESTV forms 103 and 102) with the tax due and its payment deadline, and the refund claim of the beneficiary (form 25) with its
 * expiry. Money is DECIMAL(15,2), rates DECIMAL(6,2). No engine specific SQL (SQLite and PostgreSQL).
 */
return new class extends Migration
{
    public function up(): void
    {
        if (! Schema::hasTable('tpc_vst_declarations')) {
            Schema::create('tpc_vst_declarations', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->string('form_code', 3);
                $table->unsignedSmallInteger('tax_year');
                $table->string('benefit_type', 30)->default('dividend');
                $table->string('beneficiary_name', 190)->nullable();
                $table->string('beneficiary_country', 2)->nullable();
                $table->date('resolution_date')->nullable();
                $table->date('due_date');
                $table->decimal('gross_amount', 15, 2);
                $table->decimal('rate_percent', 6, 2);
                $table->decimal('tax_amount', 15, 2);
                $table->decimal('net_amount', 15, 2);
                $table->date('payment_deadline');
                $table->string('status', 20)->default('draft');
                $table->timestamp('declared_at')->nullable();
                $table->date('paid_on')->nullable();
                $table->decimal('paid_amount', 15, 2)->nullable();
                $table->string('payment_reference', 80)->nullable();
                $table->json('form_data')->nullable();
                $table->string('notes', 255)->nullable();
                $table->uuid('created_by')->nullable();
                $table->uuid('updated_by')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'status', 'payment_deadline'], 'tpc_vst_decl_deadline_idx');
            });
        }

        if (! Schema::hasTable('tpc_vst_refund_claims')) {
            Schema::create('tpc_vst_refund_claims', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->uuid('declaration_id')->nullable()->index();
                $table->string('claimant_name', 190)->nullable();
                $table->unsignedSmallInteger('claim_year');
                $table->date('due_date');
                $table->decimal('gross_income', 15, 2);
                $table->decimal('rate_percent', 6, 2);
                $table->decimal('withheld_amount', 15, 2);
                $table->decimal('refund_amount', 15, 2);
                $table->date('claim_deadline');
                $table->string('status', 20)->default('draft');
                $table->timestamp('filed_at')->nullable();
                $table->date('refunded_on')->nullable();
                $table->decimal('refunded_amount', 15, 2)->nullable();
                $table->json('form_data')->nullable();
                $table->string('notes', 255)->nullable();
                $table->uuid('created_by')->nullable();
                $table->uuid('updated_by')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'status', 'claim_deadline'], 'tpc_vst_claim_deadline_idx');
            });
        }
    }

    public function down(): void
    {
        Schema::dropIfExists('tpc_vst_refund_claims');
        Schema::dropIfExists('tpc_vst_declarations');
    }
};

<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

return new class extends Migration
{
    /**
     * Emergency overrides of the compliance block: a supplier with a blocking document issue may still receive purchase
     * orders and/or payments until the override expires or is revoked. A reason and an expiry are mandatory; every use
     * is counted and audited. New table only; the scope is validated by the application.
     */
    public function up(): void
    {
        Schema::create('sp_compliance_overrides', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->uuid('supplier_id');
            $table->string('scope', 20);
            $table->text('reason');
            $table->uuid('granted_by');
            $table->timestamp('granted_at');
            $table->timestamp('expires_at');
            $table->timestamp('revoked_at')->nullable();
            $table->uuid('revoked_by')->nullable();
            $table->text('revoke_reason')->nullable();
            $table->unsignedInteger('use_count')->default(0);
            $table->timestamp('last_used_at')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'supplier_id'], 'sp_compl_ovr_supplier_idx');
            $table->index(['tenant_id', 'expires_at'], 'sp_compl_ovr_expiry_idx');
        });
    }

    public function down(): void
    {
        Schema::dropIfExists('sp_compliance_overrides');
    }
};

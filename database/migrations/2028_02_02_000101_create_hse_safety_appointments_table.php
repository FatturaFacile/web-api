<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Formal safety appointments of an employee (RSPP, RLS, fire and first aid officers, preposto, Swiss safety officer,
 * ASA/MSSL and SUVA contacts) with their validity window and the appointing document reference. Cross-module references
 * are plain uuid columns.
 */
return new class extends Migration
{
    public function up(): void
    {
        Schema::create('hse_safety_appointments', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->uuid('employee_id');
            $table->string('role', 32);
            $table->date('valid_from');
            $table->date('valid_to')->nullable();
            $table->string('appointing_document_reference', 191)->nullable();
            $table->uuid('document_id')->nullable();
            $table->text('notes')->nullable();
            $table->timestamp('revoked_at')->nullable();
            $table->timestamps();
            $table->softDeletes();
            $table->uuid('created_by')->nullable();
            $table->uuid('updated_by')->nullable();
            $table->uuid('deleted_by')->nullable();

            $table->index(['tenant_id', 'employee_id', 'role']);
            $table->index(['tenant_id', 'valid_to']);
        });
    }

    public function down(): void
    {
        Schema::dropIfExists('hse_safety_appointments');
    }
};

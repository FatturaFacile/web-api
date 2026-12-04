<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Time bank (banca ore / TOIL): an append-only ledger of signed minutes per employee (the time tracking identity is the
 * user), the opt-in of an overtime rule to be converted into time off, and the cap and expiry rules of a recording profile.
 */
return new class extends Migration
{
    public function up(): void
    {
        Schema::create('hr_time_bank_entries', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->uuid('user_id');
            $table->string('entry_type', 24);
            $table->integer('minutes');
            $table->date('effective_date');
            $table->date('expires_on')->nullable();
            $table->string('source_key', 191)->nullable();
            $table->unsignedInteger('capped_minutes')->default(0);
            $table->text('reason')->nullable();
            $table->uuid('actor_id')->nullable();
            $table->string('actor_name', 191)->nullable();
            $table->timestamp('created_at')->nullable();

            $table->index(['tenant_id', 'user_id', 'effective_date']);
            $table->index(['tenant_id', 'user_id', 'source_key']);
        });

        Schema::table('hr_overtime_rules', function (Blueprint $table): void {
            $table->boolean('time_bank_eligible')->default(false);
            $table->decimal('time_bank_credit_percent', 6, 2)->default(100);
        });

        Schema::table('time_recording_profiles', function (Blueprint $table): void {
            $table->unsignedInteger('time_bank_cap_minutes')->nullable();
            $table->unsignedSmallInteger('time_bank_expiry_months')->nullable();
        });
    }

    public function down(): void
    {
        Schema::table('time_recording_profiles', function (Blueprint $table): void {
            $table->dropColumn(['time_bank_cap_minutes', 'time_bank_expiry_months']);
        });
        Schema::table('hr_overtime_rules', function (Blueprint $table): void {
            $table->dropColumn(['time_bank_eligible', 'time_bank_credit_percent']);
        });
        Schema::dropIfExists('hr_time_bank_entries');
    }
};

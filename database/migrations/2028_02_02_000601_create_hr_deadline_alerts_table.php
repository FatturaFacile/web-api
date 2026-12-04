<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Idempotency log of the HR deadline alerts (end of a fixed-term contract, end of probation, expiry of a residence
 * permit): each threshold (60, 30, 7 days) is sent once per deadline.
 */
return new class extends Migration
{
    public function up(): void
    {
        Schema::create('hr_deadline_alerts', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->string('subject_type', 32);
            $table->uuid('subject_id');
            $table->unsignedSmallInteger('threshold_days');
            $table->date('alert_date');
            $table->unsignedInteger('recipients_count')->default(0);
            $table->timestamps();
            $table->softDeletes();
            $table->uuid('created_by')->nullable();
            $table->uuid('updated_by')->nullable();
            $table->uuid('deleted_by')->nullable();

            $table->unique(['tenant_id', 'subject_type', 'subject_id', 'threshold_days', 'alert_date'], 'hr_deadline_alert_unique');
        });
    }

    public function down(): void
    {
        Schema::dropIfExists('hr_deadline_alerts');
    }
};

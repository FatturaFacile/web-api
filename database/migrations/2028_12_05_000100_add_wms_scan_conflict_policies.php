<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Epic 153: automatic conflict resolution for the offline queue of the scanning terminals. A company-wide setting table, the
 * policy a scanner profile can override, and on the sync log the subject the event wrote to (to find a competing newer write)
 * with the policy that closed it without a supervisor. Plain columns, no engine specific SQL: runs unchanged on SQLite and
 * PostgreSQL.
 */
return new class extends Migration
{
    public function up(): void
    {
        Schema::create('wms_scan_sync_settings', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->string('conflict_policy', 30)->default('manual');
            $table->timestamps();
            $table->softDeletes();

            $table->unique('tenant_id');
        });

        Schema::table('wms_scanner_profiles', function (Blueprint $table): void {
            $table->string('conflict_policy', 30)->nullable();
        });

        Schema::table('wms_scan_sync_logs', function (Blueprint $table): void {
            $table->string('subject_key', 160)->nullable();
            $table->string('auto_resolution_policy', 30)->nullable();

            $table->index(['tenant_id', 'subject_key']);
        });
    }

    public function down(): void
    {
        Schema::table('wms_scan_sync_logs', function (Blueprint $table): void {
            $table->dropIndex(['tenant_id', 'subject_key']);
            $table->dropColumn(['subject_key', 'auto_resolution_policy']);
        });

        Schema::table('wms_scanner_profiles', function (Blueprint $table): void {
            $table->dropColumn('conflict_policy');
        });

        Schema::dropIfExists('wms_scan_sync_settings');
    }
};

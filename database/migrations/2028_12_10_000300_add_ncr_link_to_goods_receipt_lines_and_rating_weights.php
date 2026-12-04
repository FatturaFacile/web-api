<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Mod 047: the Non-Conformity Report raised from a goods receipt line, and the points per NCR severity the supplier
 * rating takes off the quality component (Mod 043 / SRM).
 */
return new class extends Migration
{
    public function up(): void
    {
        Schema::table('goods_receiving_lines', function (Blueprint $table): void {
            $table->uuid('ncr_id')->nullable()->index();
            $table->string('ncr_number', 40)->nullable();
            $table->string('ncr_severity', 20)->nullable();
            $table->timestamp('ncr_raised_at')->nullable();
            $table->uuid('ncr_raised_by')->nullable();
        });

        Schema::table('procurement_settings', function (Blueprint $table): void {
            $table->unsignedSmallInteger('ncr_penalty_minor')->default(2);
            $table->unsignedSmallInteger('ncr_penalty_major')->default(5);
            $table->unsignedSmallInteger('ncr_penalty_critical')->default(15);
        });
    }

    public function down(): void
    {
        Schema::table('procurement_settings', function (Blueprint $table): void {
            $table->dropColumn(['ncr_penalty_minor', 'ncr_penalty_major', 'ncr_penalty_critical']);
        });

        Schema::table('goods_receiving_lines', function (Blueprint $table): void {
            $table->dropIndex(['ncr_id']);
            $table->dropColumn(['ncr_id', 'ncr_number', 'ncr_severity', 'ncr_raised_at', 'ncr_raised_by']);
        });
    }
};

<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Mod 046: automatic reorder triggers. The nightly run generates purchase suggestions from the reorder rules and the
 * demand forecast, and may turn the ones with a supplier offer into draft purchase orders.
 */
return new class extends Migration
{
    public function up(): void
    {
        Schema::table('procurement_settings', function (Blueprint $table): void {
            $table->boolean('auto_generate_purchase_suggestions')->default(false);
            $table->boolean('auto_convert_suggestions_to_draft_po')->default(false);
            $table->boolean('use_forecast_demand')->default(true);
            $table->unsignedSmallInteger('forecast_extra_cover_days')->default(0);
        });
    }

    public function down(): void
    {
        Schema::table('procurement_settings', function (Blueprint $table): void {
            $table->dropColumn(['auto_generate_purchase_suggestions', 'auto_convert_suggestions_to_draft_po', 'use_forecast_demand', 'forecast_extra_cover_days']);
        });
    }
};

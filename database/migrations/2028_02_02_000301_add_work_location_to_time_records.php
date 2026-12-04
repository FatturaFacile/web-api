<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Work location (office, remote, smart working, client site, field) with an optional note on the clock events and on the
 * daily records. Existing rows keep NULL: the location was not recorded.
 */
return new class extends Migration
{
    public function up(): void
    {
        foreach (['time_clock_events', 'time_daily_records'] as $name) {
            Schema::table($name, function (Blueprint $table): void {
                $table->string('work_location', 16)->nullable();
                $table->string('work_location_note', 255)->nullable();
            });
        }
    }

    public function down(): void
    {
        foreach (['time_clock_events', 'time_daily_records'] as $name) {
            Schema::table($name, function (Blueprint $table): void {
                $table->dropColumn(['work_location', 'work_location_note']);
            });
        }
    }
};

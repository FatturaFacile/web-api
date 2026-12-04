<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

return new class extends Migration
{
    public function up(): void
    {
        Schema::table('approval_matrix_tiers', function (Blueprint $table): void {
            // Null keeps the legacy reading: thresholds are in the functional currency of the company.
            $table->string('currency', 3)->nullable();
        });
    }

    public function down(): void
    {
        Schema::table('approval_matrix_tiers', function (Blueprint $table): void {
            $table->dropColumn('currency');
        });
    }
};

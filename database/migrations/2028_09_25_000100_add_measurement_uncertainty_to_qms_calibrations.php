<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * ISO/IEC 17025 data of a calibration certificate: expanded measurement uncertainty (U, coverage factor k), the reference
 * standard with its traceability chain and the decision rule used to state conformity against the tolerance.
 */
return new class extends Migration
{
    public function up(): void
    {
        Schema::table('qms_calibrations', function (Blueprint $table): void {
            $table->decimal('expanded_uncertainty', 18, 6)->nullable();
            $table->decimal('coverage_factor', 6, 3)->nullable();
            $table->string('reference_standard', 160)->nullable();
            $table->string('traceability_reference', 160)->nullable();
            $table->string('decision_rule', 30)->nullable();
        });
    }

    public function down(): void
    {
        Schema::table('qms_calibrations', function (Blueprint $table): void {
            $table->dropColumn(['expanded_uncertainty', 'coverage_factor', 'reference_standard', 'traceability_reference', 'decision_rule']);
        });
    }
};

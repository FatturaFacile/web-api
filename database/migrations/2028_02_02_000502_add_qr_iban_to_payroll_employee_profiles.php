<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * QR-IBAN of an employee for the salary payout, kept next to the ordinary IBAN (stored encrypted, hence text).
 */
return new class extends Migration
{
    public function up(): void
    {
        Schema::table('payroll_employee_profiles', function (Blueprint $table): void {
            $table->text('qr_iban')->nullable();
        });
    }

    public function down(): void
    {
        Schema::table('payroll_employee_profiles', function (Blueprint $table): void {
            $table->dropColumn('qr_iban');
        });
    }
};

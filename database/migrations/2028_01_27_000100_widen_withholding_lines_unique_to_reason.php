<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

return new class extends Migration
{
    /**
     * One payment can carry several withholding blocks of the same type with different causali (reason codes): they stay
     * separate lines, so the unique key of a line is the payment, the type and the reason.
     */
    public function up(): void
    {
        Schema::table('withholding_settlement_lines', function (Blueprint $table): void {
            $table->dropUnique('withholding_lines_payment_type_unique');
            $table->unique(['supplier_payment_id', 'withholding_type', 'reason'], 'withholding_lines_payment_type_reason_unique');
        });
    }

    public function down(): void
    {
        Schema::table('withholding_settlement_lines', function (Blueprint $table): void {
            $table->dropUnique('withholding_lines_payment_type_reason_unique');
            $table->unique(['supplier_payment_id', 'withholding_type'], 'withholding_lines_payment_type_unique');
        });
    }
};

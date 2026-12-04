<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

return new class extends Migration
{
    public function up(): void
    {
        Schema::table('procurement_supplier_quotes', function (Blueprint $table): void {
            $table->decimal('customs_duty_percent', 7, 4)->default(0);
            $table->decimal('insurance_cost', 18, 4)->default(0);
            $table->decimal('other_landed_charges', 18, 4)->default(0);
            $table->decimal('financing_cost', 18, 4)->default(0);
            $table->decimal('total_cost_of_ownership', 18, 4)->default(0);
        });
    }

    public function down(): void
    {
        Schema::table('procurement_supplier_quotes', function (Blueprint $table): void {
            $table->dropColumn([
                'customs_duty_percent',
                'insurance_cost',
                'other_landed_charges',
                'financing_cost',
                'total_cost_of_ownership',
            ]);
        });
    }
};

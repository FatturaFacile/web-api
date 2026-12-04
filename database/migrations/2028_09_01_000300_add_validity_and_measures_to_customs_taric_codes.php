<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * HS/CN/TARIC catalog: validity dates and structured duty and measure columns, so a code can be resolved on a customs
 * declaration date and its conventional duty read without parsing free text. Dialect-agnostic.
 */
return new class extends Migration
{
    public function up(): void
    {
        Schema::table('customs_taric_codes', function (Blueprint $table): void {
            $table->date('valid_from')->nullable();
            $table->date('valid_to')->nullable();
            $table->decimal('duty_rate_percent', 8, 4)->nullable();
            $table->decimal('duty_specific_amount', 14, 4)->nullable();
            $table->string('duty_specific_currency', 3)->nullable();
            $table->string('duty_specific_unit', 20)->nullable();
            $table->json('measures_json')->nullable();
            $table->string('source', 20)->nullable();
            $table->timestamp('imported_at')->nullable();

            $table->index(['valid_from', 'valid_to'], 'idx_taric_validity');
        });
    }

    public function down(): void
    {
        Schema::table('customs_taric_codes', function (Blueprint $table): void {
            $table->dropIndex('idx_taric_validity');
            $table->dropColumn(['valid_from', 'valid_to', 'duty_rate_percent', 'duty_specific_amount', 'duty_specific_currency', 'duty_specific_unit', 'measures_json', 'source', 'imported_at']);
        });
    }
};

<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Mod 043: the payment stage of the supplier compliance gate (certificate vault checked before a payment run, a payment
 * proposal or a bank export). "warn" by default: switching to block is a deliberate company decision.
 */
return new class extends Migration
{
    public function up(): void
    {
        if (! Schema::hasTable('supplier_rating_settings') || Schema::hasColumn('supplier_rating_settings', 'block_mode_payment')) {
            return;
        }

        Schema::table('supplier_rating_settings', function (Blueprint $table): void {
            $table->string('block_mode_payment', 8)->default('warn')->after('block_mode_issue'); // off, warn, block
        });
    }

    public function down(): void
    {
        if (Schema::hasTable('supplier_rating_settings') && Schema::hasColumn('supplier_rating_settings', 'block_mode_payment')) {
            Schema::table('supplier_rating_settings', function (Blueprint $table): void {
                $table->dropColumn('block_mode_payment');
            });
        }
    }
};

<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * A goods receipt does not always carry a supplier delivery note (receipts booked from an ASN or by hand) and a receipt that
 * needs no inspection has no inspection verdict. The model, the OpenAPI schema and the self-billing receipt source already
 * treat both columns as optional; the original create migration left them NOT NULL.
 */
return new class extends Migration
{
    public function up(): void
    {
        if (! Schema::hasTable('purchase_receipts')) {
            return;
        }

        Schema::table('purchase_receipts', function (Blueprint $table): void {
            $table->string('supplier_delivery_note_ref', 100)->nullable()->change();
            $table->string('inspection_status', 50)->nullable()->default('passed')->change();
        });
    }

    public function down(): void
    {
        // Irreversible on purpose: restoring NOT NULL would fail on rows that legitimately carry no value.
    }
};

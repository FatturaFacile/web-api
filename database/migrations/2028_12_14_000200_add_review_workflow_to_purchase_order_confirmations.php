<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Schema;

/**
 * Review workflow of the supplier order confirmations (Mod 046): a confirmation whose variance exceeds the tolerance stays
 * pending until a buyer approves or rejects it; the promised date and price reach the order only on approval.
 * Dialect-agnostic: runs unchanged on SQLite and PostgreSQL.
 */
return new class extends Migration
{
    public function up(): void
    {
        Schema::table('purchase_order_confirmations', function (Blueprint $table): void {
            $table->string('review_status', 20)->default('auto_accepted'); // pending, approved, rejected, auto_accepted
            $table->date('promised_delivery_date')->nullable();
            $table->boolean('price_applied')->default(false);
            $table->timestamp('applied_at')->nullable();
            $table->uuid('reviewed_by')->nullable();
            $table->timestamp('reviewed_at')->nullable();
            $table->text('review_notes')->nullable();
            $table->text('rejection_reason')->nullable();

            $table->index(['tenant_id', 'review_status'], 'po_conf_tenant_review_idx');
        });

        // Confirmations recorded before the workflow existed were applied to the order straight away.
        DB::table('purchase_order_confirmations')->update(['review_status' => 'auto_accepted', 'applied_at' => DB::raw('created_at')]);
    }

    public function down(): void
    {
        Schema::table('purchase_order_confirmations', function (Blueprint $table): void {
            $table->dropIndex('po_conf_tenant_review_idx');
            $table->dropColumn(['review_status', 'promised_delivery_date', 'price_applied', 'applied_at', 'reviewed_by', 'reviewed_at', 'review_notes', 'rejection_reason']);
        });
    }
};

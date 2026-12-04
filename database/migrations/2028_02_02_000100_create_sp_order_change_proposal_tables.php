<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

return new class extends Migration
{
    /**
     * Order collaboration on the supplier portal: change proposals of a supplier on a purchase order (quantity, unit price
     * and delivery date per line) with the snapshot of the order they were made against, and the technical attachments
     * of an order (drawings, specifications) shared with the supplier. Purchase orders, their lines and the files
     * (`attachments`) are referenced by id, never duplicated. Statuses are validated by the application so the schema
     * runs unchanged on SQLite and PostgreSQL. `open_slot` holds 'open' while a proposal waits for a decision and NULL
     * afterwards: the unique index then allows a single open proposal per order and any number of closed ones.
     */
    public function up(): void
    {
        Schema::create('sp_order_change_proposals', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->uuid('supplier_id');
            $table->uuid('purchase_order_id');
            $table->string('status', 20)->default('PENDING');
            $table->string('open_slot', 4)->nullable();
            $table->text('header_note')->nullable();
            $table->uuid('requested_by_user_id')->nullable();
            $table->timestamp('submitted_at')->nullable();
            $table->decimal('original_total_net', 18, 2)->default(0);
            $table->decimal('proposed_total_net', 18, 2)->default(0);
            $table->uuid('decided_by')->nullable();
            $table->timestamp('decided_at')->nullable();
            $table->text('decision_reason')->nullable();
            $table->timestamp('withdrawn_at')->nullable();
            $table->uuid('confirmation_id')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'purchase_order_id', 'open_slot'], 'sp_order_change_proposals_open_unique');
            $table->index(['tenant_id', 'status']);
            $table->index(['tenant_id', 'supplier_id', 'status']);
            $table->index(['tenant_id', 'purchase_order_id']);
        });

        Schema::create('sp_order_change_proposal_lines', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('proposal_id')->constrained('sp_order_change_proposals')->cascadeOnDelete();
            $table->uuid('purchase_order_line_id');
            $table->unsignedInteger('line_number');
            $table->string('description', 500)->nullable();
            $table->string('uom', 20)->nullable();
            $table->decimal('original_quantity', 18, 4);
            $table->decimal('original_unit_price', 18, 4);
            $table->date('original_delivery_date')->nullable();
            $table->decimal('proposed_quantity', 18, 4)->nullable();
            $table->decimal('proposed_unit_price', 18, 4)->nullable();
            $table->date('proposed_delivery_date')->nullable();
            $table->decimal('quantity_variance_percent', 12, 4)->nullable();
            $table->decimal('price_variance_percent', 12, 4)->nullable();
            $table->integer('delivery_variance_days')->nullable();
            $table->text('note')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'proposal_id']);
            $table->index(['tenant_id', 'purchase_order_line_id']);
        });

        Schema::create('sp_order_attachment_shares', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->uuid('attachment_id');
            $table->uuid('purchase_order_id');
            $table->uuid('purchase_order_line_id')->nullable();
            $table->string('kind', 20)->default('drawing');
            $table->string('title', 255)->nullable();
            $table->uuid('shared_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'purchase_order_id']);
            $table->index(['tenant_id', 'attachment_id']);
        });
    }

    public function down(): void
    {
        Schema::dropIfExists('sp_order_attachment_shares');
        Schema::dropIfExists('sp_order_change_proposal_lines');
        Schema::dropIfExists('sp_order_change_proposals');
    }
};

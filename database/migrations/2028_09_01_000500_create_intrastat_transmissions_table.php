<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Attempts to transmit an INTRA list to the customs telematic service (ADM): channel, file, outcome and protocol.
 * Dialect-agnostic (SQLite and PostgreSQL).
 */
return new class extends Migration
{
    public function up(): void
    {
        Schema::create('intrastat_transmissions', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->index()->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('declaration_id')->constrained('intrastat_declarations')->cascadeOnDelete();
            $table->string('channel', 20);
            $table->string('file_name', 40);
            $table->string('content_sha256', 64);
            $table->string('status', 12);
            $table->string('protocol_number', 30)->nullable();
            $table->string('detail', 500)->nullable();
            $table->timestamp('attempted_at');
            $table->uuid('attempted_by')->nullable();
            $table->uuid('created_by')->nullable();
            $table->uuid('updated_by')->nullable();
            $table->uuid('deleted_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'declaration_id'], 'idx_intrastat_tx_declaration');
        });
    }

    public function down(): void
    {
        Schema::dropIfExists('intrastat_transmissions');
    }
};

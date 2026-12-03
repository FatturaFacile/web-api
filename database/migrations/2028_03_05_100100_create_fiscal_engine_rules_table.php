<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Shared fiscal engine (Mod 107): the generic temporal rule table. A row says "in country X, the rule of this type and code
 * has this value from this date to that date": VAT rates, the VAT form boxes, stamp duty, withholding taxes and deadlines.
 * Rows without a company (tenant_id null) are the global statutory values, a company may add its own rows.
 */
return new class extends Migration
{
    public function up(): void
    {
        if (Schema::hasTable('fiscal_rules')) {
            return;
        }

        Schema::create('fiscal_rules', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->string('country', 2);
            $table->string('rule_type', 40);
            $table->string('code', 60);
            $table->decimal('value_decimal', 16, 6)->nullable();
            $table->json('value')->nullable();
            $table->date('valid_from');
            $table->date('valid_to')->nullable();
            $table->boolean('is_active')->default(true);
            $table->string('legal_reference', 190)->nullable();
            $table->string('notes', 255)->nullable();
            $table->uuid('created_by')->nullable();
            $table->uuid('updated_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['country', 'rule_type', 'code', 'valid_from'], 'fiscal_rules_lookup_idx');
            $table->index(['tenant_id', 'country', 'rule_type'], 'fiscal_rules_tenant_idx');
        });
    }

    public function down(): void
    {
        Schema::dropIfExists('fiscal_rules');
    }
};

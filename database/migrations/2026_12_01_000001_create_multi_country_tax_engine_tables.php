<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

return new class extends Migration
{
    public function up(): void
    {
        Schema::create('tax_jurisdictions', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->string('country_code', 2)->unique();
            $table->string('region_code', 10)->nullable();
            $table->string('name_key', 120);
            $table->string('currency_code', 3)->default('EUR');
            $table->boolean('is_eu_member')->default(false);
            $table->boolean('is_eea_member')->default(false);
            $table->boolean('oss_supported')->default(false);
            $table->boolean('ioss_supported')->default(false);
            $table->decimal('distance_selling_threshold_eur', 15, 2)->nullable();
            $table->decimal('mail_order_threshold_local', 15, 2)->nullable();
            $table->string('peppol_scheme_id', 20)->nullable();
            $table->boolean('is_active')->default(true);
            $table->json('metadata')->nullable();
            $table->timestamps();
            $table->softDeletes();
        });

        Schema::create('tax_rate_versions', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->uuid('tenant_id')->nullable()->index();
            $table->uuid('jurisdiction_id')->index();
            $table->string('rate_type', 30);
            $table->decimal('rate_percentage', 6, 3);
            $table->string('uncl5305_category_code', 5);
            $table->string('natura_iva_code', 10)->nullable();
            $table->string('vatex_code', 30)->nullable();
            $table->date('valid_from')->index();
            $table->date('valid_to')->nullable()->index();
            $table->string('description_key', 150);
            $table->string('legal_reference', 255)->nullable();
            $table->boolean('is_active')->default(true);
            $table->timestamps();
            $table->softDeletes();

            $table->foreign('jurisdiction_id')
                ->references('id')
                ->on('tax_jurisdictions')
                ->cascadeOnDelete();
        });

        Schema::create('tax_rule_matrices', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->uuid('tenant_id')->nullable()->index();
            $table->string('rule_code', 60)->index();
            $table->string('seller_country', 2)->index();
            $table->string('buyer_country', 2)->nullable()->index();
            $table->string('buyer_country_group', 20)->nullable();
            $table->string('buyer_type', 10)->default('ANY');
            $table->string('vat_validation_status', 20)->default('ANY');
            $table->string('product_category', 30)->default('ANY');
            $table->string('regime', 40);
            $table->string('rate_type', 30)->default('standard');
            $table->string('uncl5305_category_code', 5);
            $table->string('natura_iva_code', 10)->nullable();
            $table->string('vatex_code', 30)->nullable();
            $table->string('exemption_reason_key', 150)->nullable();
            $table->string('legal_notice_key', 150)->nullable();
            $table->decimal('threshold_amount', 15, 2)->nullable();
            $table->string('threshold_currency', 3)->nullable();
            $table->integer('priority')->default(100);
            $table->date('valid_from')->index();
            $table->date('valid_to')->nullable()->index();
            $table->boolean('is_active')->default(true);
            $table->timestamps();
            $table->softDeletes();
        });

        Schema::create('vies_uid_validation_logs', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->uuid('tenant_id')->nullable()->index();
            $table->string('country_code', 2);
            $table->string('vat_number', 40)->index();
            $table->string('registry_type', 10);
            $table->boolean('is_valid')->default(false);
            $table->string('trader_name', 255)->nullable();
            $table->string('trader_address', 500)->nullable();
            $table->string('consultation_number', 100)->nullable();
            $table->string('source', 30);
            $table->json('raw_response')->nullable();
            $table->timestamp('validated_at');
            $table->timestamp('expires_at')->nullable();
            $table->timestamps();
        });

        Schema::create('vida_drr_submissions', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->uuid('tenant_id')->index();
            $table->uuid('invoice_id')->nullable()->index();
            $table->string('invoice_number', 60);
            $table->date('supply_date')->index();
            $table->string('seller_country', 2);
            $table->string('buyer_country', 2);
            $table->string('buyer_vat_number', 40)->nullable();
            $table->string('regime', 40);
            $table->decimal('taxable_amount', 15, 2);
            $table->decimal('tax_amount', 15, 2);
            $table->string('currency_code', 3)->default('EUR');
            $table->string('uncl5305_category_code', 5);
            $table->string('status', 20)->default('PENDING')->index();
            $table->json('drr_payload');
            $table->string('en16931_xml_hash', 64)->nullable();
            $table->timestamp('submitted_at')->nullable();
            $table->timestamp('acknowledged_at')->nullable();
            $table->text('error_message')->nullable();
            $table->timestamps();
            $table->softDeletes();
        });
    }

    public function down(): void
    {
        Schema::dropIfExists('vida_drr_submissions');
        Schema::dropIfExists('vies_uid_validation_logs');
        Schema::dropIfExists('tax_rule_matrices');
        Schema::dropIfExists('tax_rate_versions');
        Schema::dropIfExists('tax_jurisdictions');
    }
};

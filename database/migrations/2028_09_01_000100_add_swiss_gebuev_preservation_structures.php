<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Swiss GeBüV/Olico structures of the digital preservation module: the procedure documentation dossier
 * (Verfahrensdokumentation), the periodic availability/readability/integrity checks and the evidence hash written when a
 * batch is sealed (lets the verification command detect raw SQL tampering that bypasses the model guards).
 */
return new class extends Migration
{
    public function up(): void
    {
        Schema::create('preservation_procedure_dossiers', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->unsignedInteger('version');
            $table->string('title', 200);
            $table->text('organisation_description');
            $table->text('responsibilities');
            $table->text('process_description');
            $table->text('technical_description');
            $table->text('security_measures');
            $table->text('periodic_check_policy');
            $table->date('valid_from');
            $table->string('status', 12)->default('draft');
            $table->string('content_sha256', 64);
            $table->uuid('approved_by')->nullable();
            $table->timestamp('approved_at')->nullable();
            $table->timestamps();
            $table->timestamp('deleted_at')->nullable();
            $table->uuid('created_by')->nullable();
            $table->uuid('updated_by')->nullable();
            $table->uuid('deleted_by')->nullable();

            $table->unique(['tenant_id', 'version']);
            $table->index(['tenant_id', 'status']);
        });

        Schema::create('preservation_periodic_checks', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->uuid('preservation_batch_id');
            $table->string('check_type', 20);
            $table->boolean('passed');
            $table->unsignedInteger('files_checked')->default(0);
            $table->unsignedInteger('files_failed')->default(0);
            $table->json('details_json')->nullable();
            $table->timestamp('performed_at');
            $table->uuid('performed_by')->nullable();
            $table->timestamps();
            $table->timestamp('deleted_at')->nullable();
            $table->uuid('created_by')->nullable();
            $table->uuid('updated_by')->nullable();
            $table->uuid('deleted_by')->nullable();

            $table->foreign('preservation_batch_id')->references('id')->on('preservation_batches')->cascadeOnDelete();
            $table->index(['tenant_id', 'preservation_batch_id', 'check_type'], 'ppc_batch_type_idx');
        });

        Schema::table('preservation_batches', function (Blueprint $table): void {
            $table->string('evidence_sha256', 64)->nullable();
        });
    }

    public function down(): void
    {
        Schema::table('preservation_batches', function (Blueprint $table): void {
            $table->dropColumn('evidence_sha256');
        });
        Schema::dropIfExists('preservation_periodic_checks');
        Schema::dropIfExists('preservation_procedure_dossiers');
    }
};

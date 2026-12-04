<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

return new class extends Migration
{
    public function up(): void
    {
        Schema::table('purchase_order_lines', function (Blueprint $table): void {
            $table->uuid('cost_center_id')->nullable()->index();
            $table->uuid('project_id')->nullable()->index();
        });
    }

    public function down(): void
    {
        Schema::table('purchase_order_lines', function (Blueprint $table): void {
            $table->dropIndex(['cost_center_id']);
            $table->dropIndex(['project_id']);
            $table->dropColumn(['cost_center_id', 'project_id']);
        });
    }
};

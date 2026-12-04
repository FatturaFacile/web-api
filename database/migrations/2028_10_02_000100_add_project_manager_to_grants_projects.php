<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Names the user who signs the timesheets of a subsidised project as technical / project manager (identity-bound second signature).
 */
return new class extends Migration
{
    public function up(): void
    {
        if (Schema::hasColumn('grants_innovation_projects', 'project_manager_user_id')) {
            return;
        }

        Schema::table('grants_innovation_projects', function (Blueprint $table): void {
            $table->uuid('project_manager_user_id')->nullable()->after('status');
        });
    }

    public function down(): void
    {
        if (Schema::hasColumn('grants_innovation_projects', 'project_manager_user_id')) {
            Schema::table('grants_innovation_projects', function (Blueprint $table): void {
                $table->dropColumn('project_manager_user_id');
            });
        }
    }
};

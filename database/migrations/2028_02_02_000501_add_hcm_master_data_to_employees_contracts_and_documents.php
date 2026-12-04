<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Crypt;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Schema;
use Illuminate\Support\Str;

/**
 * HCM master data (issue #170): the EU/EEA/Swiss citizen flag and the status period of an employee (suspended, parental
 * leave), the tenant scoped emergency contact table (the jsonb column of hr_employees is copied into it and kept), the
 * residence and work permits of non-EU employees, the notice period and the installments per year of a contract, and
 * the version chain of a personnel file document.
 */
return new class extends Migration
{
    public function up(): void
    {
        Schema::table('hr_employees', function (Blueprint $table): void {
            $table->boolean('is_eu_eea_ch_citizen')->nullable();
            $table->date('status_started_on')->nullable();
            $table->date('status_ends_on')->nullable();
            $table->string('status_reason', 255)->nullable();
            $table->string('status_previous', 40)->nullable();
        });

        Schema::create('hr_employee_emergency_contacts', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('employee_id')->constrained('hr_employees')->cascadeOnDelete();
            $table->string('name', 160);
            $table->string('relationship', 80)->nullable();
            $table->text('phone')->nullable();
            $table->text('alternate_phone')->nullable();
            $table->string('email', 191)->nullable();
            $table->unsignedSmallInteger('priority')->default(1);
            $table->text('notes')->nullable();
            $this->audit($table);

            $table->index(['tenant_id', 'employee_id', 'priority'], 'hr_emergency_contacts_idx');
        });

        Schema::create('hr_employee_residence_permits', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('employee_id')->constrained('hr_employees')->cascadeOnDelete();
            $table->string('permit_type', 32);
            $table->text('permit_number')->nullable();
            $table->date('issued_on')->nullable();
            $table->date('expires_on')->nullable();
            $table->boolean('renewal_requested')->default(false);
            $table->date('renewal_requested_on')->nullable();
            $table->text('notes')->nullable();
            $this->audit($table);

            $table->index(['tenant_id', 'employee_id']);
            $table->index(['tenant_id', 'expires_on']);
        });

        Schema::table('hr_employment_contracts', function (Blueprint $table): void {
            $table->unsignedSmallInteger('notice_period_value')->nullable();
            $table->string('notice_period_unit', 8)->nullable();
            $table->unsignedSmallInteger('notice_period_employer_value')->nullable();
            $table->string('notice_period_employer_unit', 8)->nullable();
            $table->unsignedSmallInteger('notice_period_employee_value')->nullable();
            $table->string('notice_period_employee_unit', 8)->nullable();
            $table->string('notice_period_basis', 24)->nullable();
            $table->date('notice_end_date')->nullable();
            $table->unsignedSmallInteger('installments_per_year')->default(12);
        });

        Schema::table('hr_employee_documents', function (Blueprint $table): void {
            $table->unsignedInteger('version')->default(1);
            $table->uuid('version_group_id')->nullable()->index();
            $table->uuid('supersedes_id')->nullable();
            $table->boolean('is_current')->default(true);
            $table->string('checksum_sha256', 64)->nullable();
        });

        $this->copyEmergencyContacts();
    }

    public function down(): void
    {
        Schema::table('hr_employee_documents', function (Blueprint $table): void {
            $table->dropColumn(['version', 'version_group_id', 'supersedes_id', 'is_current', 'checksum_sha256']);
        });
        Schema::table('hr_employment_contracts', function (Blueprint $table): void {
            $table->dropColumn(['notice_period_value', 'notice_period_unit', 'notice_period_employer_value', 'notice_period_employer_unit', 'notice_period_employee_value', 'notice_period_employee_unit', 'notice_period_basis', 'notice_end_date', 'installments_per_year']);
        });
        Schema::dropIfExists('hr_employee_residence_permits');
        Schema::dropIfExists('hr_employee_emergency_contacts');
        Schema::table('hr_employees', function (Blueprint $table): void {
            $table->dropColumn(['is_eu_eea_ch_citizen', 'status_started_on', 'status_ends_on', 'status_reason', 'status_previous']);
        });
    }

    /**
     * Copies the single emergency contact of the jsonb column into the table, one row per contact (the column holds an
     * object or a list of objects). Unknown keys are kept in the notes; the source column is left untouched.
     */
    private function copyEmergencyContacts(): void
    {
        DB::table('hr_employees')->whereNotNull('emergency_contact')->orderBy('id')->each(function (object $employee): void {
            $decoded = is_string($employee->emergency_contact) ? json_decode($employee->emergency_contact, true) : $employee->emergency_contact;

            if (! is_array($decoded) || $decoded === [] || DB::table('hr_employee_emergency_contacts')->where('employee_id', $employee->id)->exists()) {
                return;
            }

            $contacts = array_is_list($decoded) ? $decoded : [$decoded];

            foreach (array_values($contacts) as $index => $contact) {
                $contact = is_array($contact) ? $contact : ['name' => (string) $contact];
                $pick = static fn (array $keys): ?string => collect($keys)->map(fn (string $key) => $contact[$key] ?? null)->first(fn ($value) => is_scalar($value) && $value !== '') === null
                    ? null
                    : (string) collect($keys)->map(fn (string $key) => $contact[$key] ?? null)->first(fn ($value) => is_scalar($value) && $value !== '');
                $phone = $pick(['phone', 'telephone', 'mobile', 'tel']);
                $alternate = $pick(['alternate_phone', 'phone2', 'secondary_phone']);
                $known = ['name', 'full_name', 'contact_name', 'relationship', 'relation', 'phone', 'telephone', 'mobile', 'tel', 'alternate_phone', 'phone2', 'secondary_phone', 'email', 'priority'];
                $rest = array_diff_key($contact, array_flip($known));

                DB::table('hr_employee_emergency_contacts')->insert([
                    'id' => (string) Str::uuid7(), 'tenant_id' => $employee->tenant_id, 'employee_id' => $employee->id,
                    'name' => mb_substr($pick(['name', 'full_name', 'contact_name']) ?? 'Emergency contact', 0, 160),
                    'relationship' => $pick(['relationship', 'relation']),
                    'phone' => $phone === null ? null : Crypt::encryptString($phone),
                    'alternate_phone' => $alternate === null ? null : Crypt::encryptString($alternate),
                    'email' => $pick(['email']),
                    'priority' => (int) ($contact['priority'] ?? $index + 1),
                    'notes' => $rest === [] ? null : json_encode($rest),
                    'created_at' => now(), 'updated_at' => now(),
                ]);
            }
        });
    }

    private function base(Blueprint $table): void
    {
        $table->uuid('id')->primary();
        $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
    }

    private function audit(Blueprint $table): void
    {
        $table->timestamps();
        $table->softDeletes();
        $table->uuid('created_by')->nullable();
        $table->uuid('updated_by')->nullable();
        $table->uuid('deleted_by')->nullable();
    }
};

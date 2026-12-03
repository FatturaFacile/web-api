<?php

declare(strict_types=1);
use App\Casts\EncryptedField;

arch('the surgery clinic domain is pure: no HTTP layer, no Eloquent models, no application layer and no database facade')
    ->expect('Modules\OutpatientSurgeryClinic\Domain')
    ->not->toUse(['Modules\OutpatientSurgeryClinic\Http', 'Modules\OutpatientSurgeryClinic\Models', 'Modules\OutpatientSurgeryClinic\Application', 'Illuminate\Database', 'Illuminate\Support\Facades\DB']);

arch('the surgery clinic controllers keep no database facade and no model query')
    ->expect('Modules\OutpatientSurgeryClinic\Http\Controllers')
    ->not->toUse(['Illuminate\Support\Facades\DB']);

arch('the surgery clinic controllers go through the application layer, never the domain services')
    ->expect('Modules\OutpatientSurgeryClinic\Http\Controllers')
    ->not->toUse(['Modules\OutpatientSurgeryClinic\Domain\Services']);

arch('the surgery clinic enums are enums')
    ->expect('Modules\OutpatientSurgeryClinic\Domain\Enums')
    ->toBeEnums()
    ->ignoring('Modules\OutpatientSurgeryClinic\Domain\Enums\Concerns');

arch('the surgery clinic models are final enterprise models')
    ->expect('Modules\OutpatientSurgeryClinic\Models')
    ->toBeFinal()
    ->toExtend('Enterprise\Foundation\Models\BaseEnterpriseModel');

arch('the surgery clinic requests, resources, commands and handlers are final')
    ->expect(['Modules\OutpatientSurgeryClinic\Http\Requests', 'Modules\OutpatientSurgeryClinic\Http\Resources', 'Modules\OutpatientSurgeryClinic\Application\Commands', 'Modules\OutpatientSurgeryClinic\Application\Handlers'])
    ->toBeFinal();

arch('the surgery clinic commands are immutable value objects')
    ->expect('Modules\OutpatientSurgeryClinic\Application\Commands')
    ->toBeReadonly();

arch('the surgery clinic domain services are final')
    ->expect('Modules\OutpatientSurgeryClinic\Domain\Services')
    ->toBeFinal();

test('the surgery clinic controllers never validate inline', function (): void {
    foreach (glob(dirname(__DIR__, 2).'/modules/95_OutpatientSurgeryClinic/src/Http/Controllers/*.php') ?: [] as $file) {
        expect((string) file_get_contents($file))->not->toContain('->validate(');
    }
});

test('every write endpoint of the surgery clinic takes a form request, never the bare request', function (): void {
    foreach (glob(dirname(__DIR__, 2).'/modules/95_OutpatientSurgeryClinic/src/Http/Controllers/*.php') ?: [] as $file) {
        $source = (string) file_get_contents($file);

        preg_match_all('/#\[OA\\\\(Post|Put|Patch)\(.*?\n    public function \w+\(([^)]*)\)/s', $source, $writes, PREG_SET_ORDER);

        foreach ($writes as $write) {
            expect($write[2])->toContain('Request $request')->not->toStartWith('Request $request');
        }
    }
});

test('every class of the surgery clinic vertical declares strict types', function (): void {
    $iterator = new RecursiveIteratorIterator(new RecursiveDirectoryIterator(dirname(__DIR__, 2).'/modules/95_OutpatientSurgeryClinic', FilesystemIterator::SKIP_DOTS));

    foreach ($iterator as $file) {
        if (str_ends_with($file->getFilename(), '.php')) {
            expect((string) file_get_contents($file->getPathname()))->toContain('declare(strict_types=1);');
        }
    }
});

test('the patient identity and the clinical text of the surgical records are declared encrypted and kept out of the audit payload', function (): void {
    foreach (['SurgicalProcedure' => ['patient_name', 'patient_birth_date', 'patient_insurance_number', 'clinical_notes', 'anesthesia_record'], 'ImplantableProsthesisLog' => ['patient_name'], 'ClinicInsuranceClaim' => ['xml_payload']] as $model => $fields) {
        $class = 'Modules\OutpatientSurgeryClinic\Models\\'.$model;
        $instance = new $class;

        foreach ($fields as $field) {
            expect(array_keys($instance->encryptedFieldMap()))->toContain($field)
                ->and($instance->auditExcludedAttributes())->toContain($field)
                ->and($instance->getCasts()[$field])->toBe(EncryptedField::class);
        }
    }
});

test('the clinical records are written to the ledger only through the audit trail service or the model events', function (): void {
    $iterator = new RecursiveIteratorIterator(new RecursiveDirectoryIterator(dirname(__DIR__, 2).'/modules/95_OutpatientSurgeryClinic/src', FilesystemIterator::SKIP_DOTS));

    foreach ($iterator as $file) {
        if (! str_ends_with($file->getFilename(), '.php') || $file->getFilename() === 'ClinicalAuditTrail.php') {
            continue;
        }

        expect((string) file_get_contents($file->getPathname()))->not->toContain('AuditLedgerService')->not->toContain('enterprise_audit_ledger');
    }
});

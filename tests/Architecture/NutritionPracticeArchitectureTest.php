<?php

declare(strict_types=1);

arch('the nutrition domain is pure: no HTTP layer, no Eloquent models, no application layer and no database facade')
    ->expect('Modules\NutritionPractice\Domain')
    ->not->toUse(['Modules\NutritionPractice\Http', 'Modules\NutritionPractice\Models', 'Modules\NutritionPractice\Application', 'Illuminate\Database', 'Illuminate\Support\Facades\DB']);

arch('the nutrition controllers keep no database facade')
    ->expect('Modules\NutritionPractice\Http\Controllers')
    ->not->toUse(['Illuminate\Support\Facades\DB']);

arch('the nutrition controllers go through the application layer, never the domain services')
    ->expect('Modules\NutritionPractice\Http\Controllers')
    ->not->toUse(['Modules\NutritionPractice\Domain\Services']);

arch('the nutrition enums are enums')
    ->expect('Modules\NutritionPractice\Domain\Enums')
    ->toBeEnums()
    ->ignoring('Modules\NutritionPractice\Domain\Enums\Concerns');

arch('the nutrition models are final enterprise models')
    ->expect('Modules\NutritionPractice\Models')
    ->toBeFinal()
    ->toExtend('Enterprise\Foundation\Models\BaseEnterpriseModel');

arch('the nutrition requests and resources are final')
    ->expect(['Modules\NutritionPractice\Http\Requests', 'Modules\NutritionPractice\Http\Resources'])
    ->toBeFinal()
    ->ignoring('Modules\NutritionPractice\Http\Requests\Concerns');

arch('the nutrition domain services are final')
    ->expect('Modules\NutritionPractice\Domain\Services')
    ->toBeFinal();

test('the nutrition controllers never validate inline', function (): void {
    foreach (glob(dirname(__DIR__, 2).'/modules/94_NutritionPractice/src/Http/Controllers/*.php') ?: [] as $file) {
        expect((string) file_get_contents($file))->not->toContain('->validate(');
    }
});

test('every class of the nutrition vertical declares strict types', function (): void {
    $iterator = new RecursiveIteratorIterator(new RecursiveDirectoryIterator(dirname(__DIR__, 2).'/modules/94_NutritionPractice', FilesystemIterator::SKIP_DOTS));

    foreach ($iterator as $file) {
        if (str_ends_with($file->getFilename(), '.php') && ! str_ends_with($file->getFilename(), '.blade.php')) {
            expect((string) file_get_contents($file->getPathname()))->toContain('declare(strict_types=1);');
        }
    }
});

test('every write endpoint of the nutrition vertical uses a form request', function (): void {
    foreach (glob(dirname(__DIR__, 2).'/modules/94_NutritionPractice/src/Http/Controllers/*.php') ?: [] as $file) {
        // A POST, PUT or DELETE action that takes a body takes a FormRequest, never the bare Request.
        expect((string) file_get_contents($file))->not->toContain('(Request $request');
    }
});

test('the clinical free text is encrypted at rest', function (): void {
    $record = (string) file_get_contents(dirname(__DIR__, 2).'/modules/94_NutritionPractice/src/Models/NutritionRecord.php');
    $measurement = (string) file_get_contents(dirname(__DIR__, 2).'/modules/94_NutritionPractice/src/Models/BiaMeasurement.php');

    expect($record)->toContain("'clinical_notes' => 'encrypted'")->and($measurement)->toContain("'practitioner_notes' => 'encrypted'");
});

test('every table of the nutrition vertical carries a nullable tenant id', function (): void {
    $migration = (string) file_get_contents(dirname(__DIR__, 2).'/database/migrations/2028_01_22_000100_create_nutrition_practice_mod270_tables.php');

    expect($migration)->toContain("foreignUuid('tenant_id')->nullable()")->and(substr_count($migration, 'Schema::create('))->toBe(10);
});

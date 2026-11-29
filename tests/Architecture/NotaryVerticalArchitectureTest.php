<?php

declare(strict_types=1);

arch('the notary domain is pure: no HTTP layer, no Eloquent models, no application layer and no database facade')
    ->expect('Modules\NotaryVertical\Domain')
    ->not->toUse(['Modules\NotaryVertical\Http', 'Modules\NotaryVertical\Models', 'Modules\NotaryVertical\Application', 'Illuminate\Database', 'Illuminate\Support\Facades\DB']);

arch('the notary controllers keep no database facade')
    ->expect('Modules\NotaryVertical\Http\Controllers')
    ->not->toUse(['Illuminate\Support\Facades\DB']);

arch('the notary enums are enums')
    ->expect('Modules\NotaryVertical\Domain\Enums')
    ->toBeEnums()
    ->ignoring('Modules\NotaryVertical\Domain\Enums\Concerns');

arch('the notary models are final enterprise models')
    ->expect('Modules\NotaryVertical\Models')
    ->toBeFinal()
    ->toExtend('Enterprise\Foundation\Models\BaseEnterpriseModel');

arch('the notary requests and resources are final')
    ->expect(['Modules\NotaryVertical\Http\Requests', 'Modules\NotaryVertical\Http\Resources'])
    ->toBeFinal()
    ->ignoring('Modules\NotaryVertical\Http\Requests\Concerns');

arch('the notary domain services are final')
    ->expect('Modules\NotaryVertical\Domain\Services')
    ->toBeFinal();

test('the notary controllers never validate inline', function (): void {
    foreach (glob(dirname(__DIR__, 2).'/modules/93_NotaryVertical/src/Http/Controllers/*.php') ?: [] as $file) {
        expect((string) file_get_contents($file))->not->toContain('->validate(');
    }
});

test('every class of the notary vertical declares strict types', function (): void {
    $iterator = new RecursiveIteratorIterator(new RecursiveDirectoryIterator(dirname(__DIR__, 2).'/modules/93_NotaryVertical', FilesystemIterator::SKIP_DOTS));

    foreach ($iterator as $file) {
        if (str_ends_with($file->getFilename(), '.php')) {
            expect((string) file_get_contents($file->getPathname()))->toContain('declare(strict_types=1);');
        }
    }
});

test('every write endpoint of the notary vertical uses a form request', function (): void {
    foreach (glob(dirname(__DIR__, 2).'/modules/93_NotaryVertical/src/Http/Controllers/*.php') ?: [] as $file) {
        $source = (string) file_get_contents($file);

        // A POST or PUT action that takes a body takes a FormRequest, never the bare Request.
        expect($source)->not->toContain('(Request $request');
    }
});

test('the repertory entries are never written outside the numbering service', function (): void {
    $iterator = new RecursiveIteratorIterator(new RecursiveDirectoryIterator(dirname(__DIR__, 2).'/modules/93_NotaryVertical/src', FilesystemIterator::SKIP_DOTS));

    foreach ($iterator as $file) {
        if (! str_ends_with($file->getFilename(), '.php') || $file->getFilename() === 'RepertoryNumbering.php') {
            continue;
        }

        expect((string) file_get_contents($file->getPathname()))->not->toContain('RepertoryEntry::query()->create(');
    }
});

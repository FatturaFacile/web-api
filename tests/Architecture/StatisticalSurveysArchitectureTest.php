<?php

declare(strict_types=1);

arch('the statistical surveys domain is pure: no HTTP layer, no Eloquent models, no application layer and no database facade')
    ->expect('Modules\StatisticalSurveys\Domain')
    ->not->toUse(['Modules\StatisticalSurveys\Http', 'Modules\StatisticalSurveys\Models', 'Modules\StatisticalSurveys\Application', 'Illuminate\Database', 'Illuminate\Support\Facades\DB']);

arch('the statistical surveys controllers keep no database facade')
    ->expect('Modules\StatisticalSurveys\Http\Controllers')
    ->not->toUse(['Illuminate\Support\Facades\DB']);

arch('the statistical surveys enums are enums')
    ->expect('Modules\StatisticalSurveys\Domain\Enums')
    ->toBeEnums()
    ->ignoring('Modules\StatisticalSurveys\Domain\Enums\Concerns');

arch('the statistical surveys models are final enterprise models')
    ->expect('Modules\StatisticalSurveys\Models')
    ->toBeFinal()
    ->toExtend('Enterprise\Foundation\Models\BaseEnterpriseModel');

arch('the statistical surveys requests and resources are final')
    ->expect(['Modules\StatisticalSurveys\Http\Requests', 'Modules\StatisticalSurveys\Http\Resources'])
    ->toBeFinal();

arch('the statistical surveys commands are immutable value objects')
    ->expect('Modules\StatisticalSurveys\Application\Commands')
    ->toBeReadonly();

arch('the extractors implement the source adapter contract')
    ->expect('Modules\StatisticalSurveys\Application\Services\Extraction')
    ->toImplement('Modules\StatisticalSurveys\Application\Services\Extraction\SourceExtractor')
    ->ignoring([
        'Modules\StatisticalSurveys\Application\Services\Extraction\ExtractionSpec',
        'Modules\StatisticalSurveys\Application\Services\Extraction\ExtractionResult',
        'Modules\StatisticalSurveys\Application\Services\Extraction\DrilldownPage',
        'Modules\StatisticalSurveys\Application\Services\Extraction\ExtractorRegistry',
        'Modules\StatisticalSurveys\Application\Services\Extraction\SourceExtractor',
    ]);

test('the statistical surveys controllers never validate inline', function (): void {
    foreach (glob(dirname(__DIR__, 2).'/modules/93_StatisticalSurveys/src/Http/Controllers/*.php') ?: [] as $file) {
        expect((string) file_get_contents($file))->not->toContain('->validate(');
    }
});

test('every class of the statistical surveys module declares strict types', function (): void {
    $iterator = new RecursiveIteratorIterator(new RecursiveDirectoryIterator(dirname(__DIR__, 2).'/modules/93_StatisticalSurveys', FilesystemIterator::SKIP_DOTS));

    foreach ($iterator as $file) {
        if ($file->getExtension() === 'php') {
            expect((string) file_get_contents($file->getPathname()))->toContain('declare(strict_types=1);');
        }
    }
});

test('the statistical surveys module has no debug calls', function (): void {
    $iterator = new RecursiveIteratorIterator(new RecursiveDirectoryIterator(dirname(__DIR__, 2).'/modules/93_StatisticalSurveys', FilesystemIterator::SKIP_DOTS));

    foreach ($iterator as $file) {
        if ($file->getExtension() === 'php') {
            expect((string) file_get_contents($file->getPathname()))->not->toMatch('/\b(dd|dump|ray|var_dump|print_r)\s*\(/');
        }
    }
});

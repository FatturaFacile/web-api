<?php

declare(strict_types=1);

arch('the SIEM domain is pure: no HTTP layer, no Eloquent models, no application layer, no database')
    ->expect('Modules\SiemAccessLogs\Domain')
    ->not->toUse(['Modules\SiemAccessLogs\Http', 'Modules\SiemAccessLogs\Models', 'Modules\SiemAccessLogs\Application', 'Illuminate\Database', 'Illuminate\Support\Facades\DB']);

arch('the SIEM controllers keep no database facade and never reach into the domain services')
    ->expect('Modules\SiemAccessLogs\Http\Controllers')
    ->not->toUse(['Illuminate\Support\Facades\DB', 'Modules\SiemAccessLogs\Domain\Services']);

arch('the SIEM enums are enums')
    ->expect('Modules\SiemAccessLogs\Domain\Enums')
    ->toBeEnums();

arch('the SIEM models, requests, resources, handlers and domain services are final')
    ->expect([
        'Modules\SiemAccessLogs\Models',
        'Modules\SiemAccessLogs\Http\Requests',
        'Modules\SiemAccessLogs\Http\Resources',
        'Modules\SiemAccessLogs\Domain\Services',
        'Modules\SiemAccessLogs\Domain\Compliance',
    ])
    ->toBeFinal()
    ->ignoring(['Modules\SiemAccessLogs\Models\Concerns', 'Modules\SiemAccessLogs\Domain\Compliance\ComplianceAuditStrategyInterface']);

arch('the compliance strategies implement the strategy interface')
    ->expect([
        'Modules\SiemAccessLogs\Domain\Compliance\ItalyGaranteSysAdminStrategy',
        'Modules\SiemAccessLogs\Domain\Compliance\SwitzerlandNlpdJournalisationStrategy',
    ])
    ->toImplement('Modules\SiemAccessLogs\Domain\Compliance\ComplianceAuditStrategyInterface');

arch('the append only audit models use the append only guard')
    ->expect([
        'Modules\SiemAccessLogs\Models\UserAccessLog',
        'Modules\SiemAccessLogs\Models\PersonalDataAccessAuditLog',
    ])
    ->toUse('Modules\SiemAccessLogs\Models\Concerns\AppendOnly');

arch('the enterprise packages never depend on the SIEM module')
    ->expect('Enterprise')
    ->not->toUse('Modules\SiemAccessLogs');

test('the SIEM controllers never validate inline', function (): void {
    foreach (glob(dirname(__DIR__, 2).'/modules/96_SiemAccessLogs/src/Http/Controllers/*.php') ?: [] as $file) {
        expect((string) file_get_contents($file))->not->toContain('->validate(');
    }
});

test('every class of the SIEM module declares strict types', function (): void {
    $iterator = new RecursiveIteratorIterator(new RecursiveDirectoryIterator(dirname(__DIR__, 2).'/modules/96_SiemAccessLogs', FilesystemIterator::SKIP_DOTS));

    foreach ($iterator as $file) {
        if (str_ends_with($file->getFilename(), '.php')) {
            expect((string) file_get_contents($file->getPathname()))->toContain('declare(strict_types=1);');
        }
    }
});

test('the SIEM migration is dialect agnostic', function (): void {
    $migration = (string) file_get_contents(dirname(__DIR__, 2).'/database/migrations/2028_01_26_000100_create_siem_access_logs_mod113_tables.php');

    expect($migration)->not->toContain('ILIKE')->not->toContain('::jsonb')->not->toContain('DB::statement')->not->toContain('jsonb(');
});

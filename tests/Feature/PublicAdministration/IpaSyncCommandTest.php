<?php

declare(strict_types=1);

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\PublicAdministration\Application\Services\IpaRegistry;
use Modules\PublicAdministration\Application\Services\IpaRegistryImporter;
use Modules\PublicAdministration\Models\IpaOffice;

require_once __DIR__.'/PublicAdministrationSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    // The command runs on the console: nobody is signed in.
    paxSetUp($this, signIn: false);
});

afterEach(fn () => app(TenantContext::class)->clear());

it('loads the registry shared by every company with the ipa:sync command', function (): void {
    $path = paxIpaFile(PAX_IPA_FILE, 'tsv');

    try {
        $this->artisan('ipa:sync', ['file' => $path])
            ->expectsOutputToContain('2 of 2 offices loaded')
            ->assertSuccessful();
    } finally {
        @unlink($path);
    }

    $global = IpaOffice::withoutGlobalScopes()->whereNull('tenant_id')->get();

    expect($global)->toHaveCount(2)
        ->and($global->pluck('source')->unique()->all())->toBe(['sync'])
        // Every company reads the global rows.
        ->and(app(IpaRegistry::class)->lookup('UFABCD')->isVerified())->toBeTrue()
        ->and(app(IpaRegistry::class)->lookup('UFXYZ1')->office?->administration_name)->toBe('Comune di Milano');
});

it('loads the file again without duplicating the offices', function (): void {
    $path = paxIpaFile(PAX_IPA_FILE, 'csv');

    try {
        $this->artisan('ipa:sync', ['file' => $path])->assertSuccessful();
        $this->artisan('ipa:sync', ['file' => $path])->assertSuccessful();
    } finally {
        @unlink($path);
    }

    expect(IpaOffice::withoutGlobalScopes()->whereNull('tenant_id')->count())->toBe(2);
});

it('keeps the import of a company beside the shared registry, without writing on it', function (): void {
    $shared = paxIpaFile(PAX_IPA_FILE, 'tsv');
    $own = paxIpaFile(str_replace('Servizio fatturazione', 'Servizio della azienda', PAX_IPA_FILE), 'tsv');

    try {
        $this->artisan('ipa:sync', ['file' => $shared])->assertSuccessful();
        $counts = app(IpaRegistryImporter::class)->importFile($own);
    } finally {
        @unlink($shared);
        @unlink($own);
    }

    $office = app(IpaRegistry::class)->lookup('UFABCD')->office;

    expect($counts)->toBe(['read' => 2, 'imported' => 2])
        ->and(IpaOffice::withoutGlobalScopes()->whereNull('tenant_id')->where('office_code', 'UFABCD')->value('office_name'))->toBe('Servizio fatturazione')
        ->and(IpaOffice::withoutGlobalScopes()->where('tenant_id', $this->tenant->id)->count())->toBe(2)
        // The row of the company wins over the shared one.
        ->and($office?->tenant_id)->toBe($this->tenant->id)
        ->and($office?->office_name)->toBe('Servizio della azienda');
});

it('fails the ipa:sync command with a message when the file cannot be read', function (): void {
    $this->artisan('ipa:sync', ['file' => sys_get_temp_dir().'/missing-'.uniqid().'.txt'])
        ->expectsOutputToContain('cannot be read')
        ->assertFailed();
});

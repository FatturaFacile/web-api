<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Cache;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Schema;
use Modules\AiGovernance\Application\Services\AiGatewayService;
use Modules\AiGovernance\Application\Services\ReversiblePiiVault;

require_once __DIR__.'/AiGovernanceSupport.php';

beforeEach(function (): void {
    aigSetUp($this);
    $this->vault = app(ReversiblePiiVault::class);
});

test('the mapping is stored encrypted, never as plain text', function (): void {
    $this->vault->put('tenant-1', 'corr-1', ['[IBAN_1]' => 'CH9300762011623852957'], 120);

    $stored = (string) Cache::store(config('ai_governance.vault.store'))->get('ai-pii-vault:tenant-1:corr-1');

    expect($stored)->not->toBe('')->not->toContain('CH93')->and($this->vault->peek('tenant-1', 'corr-1'))->toBe(['[IBAN_1]' => 'CH9300762011623852957']);
});

test('pulling the mapping destroys it', function (): void {
    $this->vault->put('tenant-1', 'corr-2', ['[PER_1]' => 'Mario Rossi']);

    expect($this->vault->pull('tenant-1', 'corr-2'))->toBe(['[PER_1]' => 'Mario Rossi'])->and($this->vault->has('tenant-1', 'corr-2'))->toBeFalse()->and($this->vault->pull('tenant-1', 'corr-2'))->toBeNull();
});

test('the mapping expires with its TTL', function (): void {
    $this->vault->put('tenant-1', 'corr-3', ['[PER_1]' => 'Mario Rossi'], 60);

    $this->travel(61)->seconds();

    expect($this->vault->has('tenant-1', 'corr-3'))->toBeFalse()->and($this->vault->peek('tenant-1', 'corr-3'))->toBeNull();
});

test('the TTL is kept inside the configured bounds', function (): void {
    $this->vault->put('tenant-1', 'corr-4', ['[PER_1]' => 'x'], 1);
    $this->travel(31)->seconds();

    expect($this->vault->has('tenant-1', 'corr-4'))->toBeFalse();

    $this->vault->put('tenant-1', 'corr-5', ['[PER_1]' => 'x'], 999999);
    $this->travel(3601)->seconds();

    expect($this->vault->has('tenant-1', 'corr-5'))->toBeFalse();
});

test('a vault entry is private to its tenant and correlation', function (): void {
    $this->vault->put('tenant-1', 'corr-6', ['[PER_1]' => 'Mario Rossi']);

    expect($this->vault->peek('tenant-2', 'corr-6'))->toBeNull()->and($this->vault->peek('tenant-1', 'corr-7'))->toBeNull();
});

test('a corrupted entry is treated as missing', function (): void {
    Cache::store(config('ai_governance.vault.store'))->put('ai-pii-vault:tenant-1:corr-8', 'not-encrypted', 60);

    expect($this->vault->pull('tenant-1', 'corr-8'))->toBeNull();
});

test('no personal data reaches any table during a gateway call', function (): void {
    aigFakeLlm(static fn (string $prompt): string => $prompt);
    aigContact($this, ['first_name' => 'Mario', 'last_name' => 'Rossi']);
    $needles = ['CH9300762011623852957', 'mario.rossi@example.ch', 'Mario Rossi'];

    app(AiGatewayService::class)->execute(aigRequest($this, 'Mario Rossi (mario.rossi@example.ch) pays CH9300762011623852957', ['correlationId' => 'corr-9']));

    $leaks = [];

    foreach (Schema::getTableListing() as $table) {
        $table = str_contains($table, '.') ? substr($table, (int) strrpos($table, '.') + 1) : $table;

        if (in_array($table, ['translations', 'tenants', 'users', 'contacts', 'migrations', 'sessions', 'cache', 'cache_locks', 'jobs', 'failed_jobs'], true)) {
            continue;
        }

        foreach (DB::table($table)->get() as $row) {
            $json = (string) json_encode($row);

            foreach ($needles as $needle) {
                if (str_contains($json, $needle)) {
                    $leaks[] = $table.':'.$needle;
                }
            }
        }
    }

    expect($leaks)->toBe([]);
});

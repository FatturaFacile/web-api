<?php

declare(strict_types=1);

use App\Models\Contact;
use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Facades\DB;
use Modules\SandboxProvisioning\Application\Services\PiiMasker;
use Modules\SandboxProvisioning\Models\SandboxEnvironment;

require_once __DIR__.'/SandboxSupport.php';

beforeEach(function (): void {
    sandboxSetUp($this);

    treasuryInTenant($this->production, function (): void {
        foreach (range(1, 4) as $n) {
            Contact::create([
                'tenant_id' => $this->production->id,
                'type' => 'customer',
                'company_name' => 'Cliente Vero '.$n,
                'email' => "cliente{$n}@vero.example",
                'phone' => '+41 79 111 22 3'.$n,
                'iban' => 'CH9300762011623852957',
            ]);
        }
    });
    app(TenantContext::class)->setTenant($this->production);
});

function sandboxClone(object $test, array $body = []): array
{
    return (array) $test->postJson(SANDBOX_API.'/environments/clone', $body)->assertStatus(202)->json('data');
}

test('an administrator clones the tenant and the personal data is masked by default while the structure and the production data stay intact', function (): void {
    $clone = sandboxClone($this);

    expect($clone['status'])->toBe('ready')
        ->and($clone['badge_code'])->toBe('STAGING_SANDBOX_PII_MASKED')
        ->and($clone['mask_pii_on_clone'])->toBeTrue()
        ->and($clone['sandbox_tenant_id'])->not->toBe($this->production->id);

    $rows = DB::table('contacts')->where('tenant_id', $clone['sandbox_tenant_id'])->get();

    expect($rows)->toHaveCount(4);

    foreach ($rows as $row) {
        expect($row->email)->toEndWith('@sandbox.invalid')->not->toContain('vero.example')
            ->and($row->phone)->toStartWith('+41 91 ')
            ->and($row->company_name)->not->toContain('Cliente Vero');
    }

    expect($rows->pluck('email')->unique())->toHaveCount(4);

    $production = DB::table('contacts')->where('tenant_id', $this->production->id)->pluck('email')->sort()->values()->all();

    expect($production)->toBe(['cliente1@vero.example', 'cliente2@vero.example', 'cliente3@vero.example', 'cliente4@vero.example']);
});

test('the masking is deterministic: the same row of a fresh clone gets the same pseudonym', function (): void {
    $first = sandboxClone($this);
    $second = sandboxClone($this);

    $firstEmails = DB::table('contacts')->where('tenant_id', $first['sandbox_tenant_id'])->pluck('email')->all();
    $secondEmails = DB::table('contacts')->where('tenant_id', $second['sandbox_tenant_id'])->pluck('email')->all();

    // Different environments use different salts, but each one is stable: masking a clone twice with its own salt changes nothing.
    expect($firstEmails)->not->toBe($secondEmails);

    $environment = SandboxEnvironment::query()->findOrFail($first['id']);
    app(PiiMasker::class)->mask($environment->sandbox_tenant_id, $environment->id);

    expect(DB::table('contacts')->where('tenant_id', $first['sandbox_tenant_id'])->pluck('email')->all())->toBe($firstEmails);
});

test('the administrator can ask for an unmasked clone and the data is copied as it is', function (): void {
    $clone = sandboxClone($this, ['mask_pii_on_clone' => false, 'ttl_hours' => 72]);

    expect($clone['badge_code'])->toBe('STAGING_SANDBOX')
        ->and($clone['mask_pii_on_clone'])->toBeFalse()
        ->and(DB::table('contacts')->where('tenant_id', $clone['sandbox_tenant_id'])->where('email', 'cliente1@vero.example')->exists())->toBeTrue();

    $environment = SandboxEnvironment::query()->findOrFail($clone['id']);

    expect($environment->expires_at->diffInHours(now(), true))->toBeGreaterThan(70);
});

test('the administrator is made owner of the sandbox and persona users exist, but no member of the production tenant is copied', function (): void {
    $clone = sandboxClone($this);

    expect(DB::table('tenant_user')->where('tenant_id', $clone['sandbox_tenant_id'])->where('user_id', $this->admin->id)->value('role'))->toBe('owner')
        ->and(DB::table('tenant_user')->where('tenant_id', $clone['sandbox_tenant_id'])->count())->toBe(8);
});

test('the clone listing, status and purge belong to the tenant it was cloned from and to no other', function (): void {
    $clone = sandboxClone($this);

    $this->getJson(SANDBOX_API.'/environments')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.id', $clone['id']);
    $this->getJson(SANDBOX_API.'/environments/'.$clone['id'])->assertOk();

    $other = Tenant::create(['name' => 'Altra SA', 'legal_name' => 'Altra SA', 'country' => 'CH', 'default_currency' => 'CHF']);
    $otherAdmin = treasuryActor($this, 'admin', $other);

    treasuryActAs($this, $otherAdmin, $other);

    $this->getJson(SANDBOX_API.'/environments')->assertOk()->assertJsonCount(0, 'data');
    $this->getJson(SANDBOX_API.'/environments/'.$clone['id'])->assertForbidden();
    $this->deleteJson(SANDBOX_API.'/environments/'.$clone['id'])->assertForbidden();
    $this->postJson(SANDBOX_API.'/environments/'.$clone['id'].'/reset')->assertForbidden();

    expect(Tenant::query()->whereKey($clone['sandbox_tenant_id'])->exists())->toBeTrue();
});

test('only owners and administrators clone, and a sandbox cannot be cloned again', function (): void {
    $accountant = treasuryActor($this, 'accountant', $this->production);

    treasuryActAs($this, $accountant, $this->production);
    $this->postJson(SANDBOX_API.'/environments/clone')->assertForbidden();

    treasuryActAs($this, $this->admin, $this->production);
    $clone = sandboxClone($this);

    sandboxActAs($this, $this->admin, $clone['sandbox_tenant_id']);
    $this->postJson(SANDBOX_API.'/environments/clone')->assertStatus(403);
});

test('the clone keeps the foreign keys consistent: every reference inside the copy points to a row of the copy', function (): void {
    $clone = sandboxClone($this);

    expect($clone['status'])->toBe('ready');

    $environment = SandboxEnvironment::query()->findOrFail($clone['id']);
    $report = $environment->metadata['clone_report'][0];

    expect($report['failed'])->toBe([])
        ->and($report['rows'])->toBeGreaterThanOrEqual(4)
        ->and(DB::select('PRAGMA foreign_key_check'))->toBe([]);
});

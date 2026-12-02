<?php

declare(strict_types=1);

use App\Exceptions\SdiProviderException;
use App\Models\Tenant;
use App\Models\User;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Str;
use Laravel\Sanctum\Sanctum;
use Modules\SDI\Contracts\ImapMailbox;
use Modules\SDI\Services\PecMailboxFactory;
use Modules\SDI\Services\PecMailer;
use Symfony\Component\Mailer\Exception\TransportException;

uses(RefreshDatabase::class);

beforeEach(function (): void {
    $this->tenant = Tenant::create([
        'name' => 'Rossi Srl',
        'legal_name' => 'Rossi Srl',
        'vat_number' => '00811720580',
        'country' => 'IT',
        'default_currency' => 'EUR',
        'sdi_channel' => 'pec',
        'sdi_pec_smtp_host' => 'smtps.pec.example.it',
        'sdi_pec_imap_host' => 'imaps.pec.example.it',
        'sdi_pec_username' => 'rossi@pec.example.it',
        'sdi_pec_password' => 'mailbox-password',
    ]);

    $this->user = User::create(['name' => 'Ada', 'email' => 'ada@example.com', 'password' => bcrypt('secret123')]);
    $this->user->tenants()->attach($this->tenant->id, ['id' => (string) Str::uuid(), 'role' => 'admin']);
});

function pecProbeApi()
{
    Sanctum::actingAs(test()->user);

    return test()->withHeader('X-Tenant-Id', test()->tenant->id);
}

function fakeProbes(bool $smtpOk, bool $imapOk): void
{
    app()->instance(PecMailer::class, new class($smtpOk) extends PecMailer
    {
        public function __construct(private readonly bool $ok) {}

        public function probe(Tenant $tenant): void
        {
            if (! $this->ok) {
                throw new TransportException('Expected 250, got 535 internal-host.example');
            }
        }
    });

    app()->instance(PecMailboxFactory::class, new class($imapOk) extends PecMailboxFactory
    {
        public function __construct(private readonly bool $ok) {}

        public function open(Tenant $tenant): ImapMailbox
        {
            if (! $this->ok) {
                throw new SdiProviderException('The IMAP server could not be reached.');
            }

            return new class implements ImapMailbox
            {
                public function uidsAfter(int $uid): array
                {
                    return [];
                }

                public function fetch(int $uid): string
                {
                    return '';
                }

                public function close(): void {}
            };
        }
    });
}

test('the connection test reports success when both servers accept the login', function (): void {
    fakeProbes(true, true);

    pecProbeApi()->postJson('/api/v1/italy/sdi-pec/test-connection')
        ->assertOk()
        ->assertJsonPath('data.ok', true)
        ->assertJsonPath('data.smtp.ok', true)
        ->assertJsonPath('data.imap.ok', true);
});

test('the connection test tells which server failed without leaking transport details', function (): void {
    fakeProbes(false, true);

    $response = pecProbeApi()->postJson('/api/v1/italy/sdi-pec/test-connection')
        ->assertOk()
        ->assertJsonPath('data.ok', false)
        ->assertJsonPath('data.smtp.ok', false)
        ->assertJsonPath('data.imap.ok', true);

    expect($response->getContent())->not->toContain('internal-host.example');
});

test('the connection test flags a mailbox that is not configured', function (): void {
    $this->tenant->update(['sdi_pec_smtp_host' => null, 'sdi_pec_imap_host' => null]);

    pecProbeApi()->postJson('/api/v1/italy/sdi-pec/test-connection')
        ->assertOk()
        ->assertJsonPath('data.smtp.ok', false)
        ->assertJsonPath('data.imap.ok', false);
});

test('only owners and administrators can test the connection', function (): void {
    $this->user->tenants()->updateExistingPivot($this->tenant->id, ['role' => 'viewer']);

    pecProbeApi()->postJson('/api/v1/italy/sdi-pec/test-connection')->assertForbidden();
});

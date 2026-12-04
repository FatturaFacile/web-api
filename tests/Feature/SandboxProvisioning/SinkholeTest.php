<?php

declare(strict_types=1);

use App\Contracts\Sms\SmsGateway;
use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Database\Seeders\SandboxProvisioning\DemoBlueprintCatalog;
use Illuminate\Notifications\Messages\MailMessage;
use Illuminate\Notifications\Notification;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Http;
use Illuminate\Support\Facades\Mail;
use Illuminate\Support\Facades\Notification as NotificationFacade;
use Modules\SandboxProvisioning\Models\SandboxEnvironment;
use Modules\SandboxProvisioning\Models\SandboxOutboundSinkholeLog;
use Modules\SDI\Gateways\SandboxGateway;
use Modules\SDI\Services\SdiGatewayManager;
use Modules\SwissEbill\Infrastructure\Gateways\EbillGatewayFactory;
use Modules\SwissEbill\Infrastructure\Gateways\SinkholeEbillGateway;
use Modules\SwissEbill\Models\EbillSetting;
use Modules\Treasury\Services\OpenBankingService;

require_once __DIR__.'/SandboxSupport.php';

beforeEach(function (): void {
    sandboxSetUp($this);
    $launched = sandboxLaunch($this, DemoBlueprintCatalog::CODE_IT);
    $this->environment = SandboxEnvironment::query()->findOrFail($launched['id']);
    $this->sandbox = Tenant::query()->findOrFail($this->environment->sandbox_tenant_id);
});

function sandboxLogs(object $test, ?string $channel = null): int
{
    return SandboxOutboundSinkholeLog::query()->where('tenant_id', $test->sandbox->id)->when($channel, fn ($q) => $q->where('channel', $channel))->count();
}

test('an e-mail sent while a sandbox tenant is active never leaves and is kept in the sink-hole log', function (): void {
    app(TenantContext::class)->runWithTenant($this->sandbox, function (): void {
        Mail::raw('Fattura in allegato', fn ($message) => $message->to('cliente.reale@azienda.example')->subject('Fattura 2026/15'));
    });

    expect(count(Mail::mailer()->getSymfonyTransport()->messages()))->toBe(0)
        ->and(sandboxLogs($this, 'email'))->toBe(1);

    $log = SandboxOutboundSinkholeLog::query()->where('tenant_id', $this->sandbox->id)->firstOrFail();

    expect($log->destination)->toBe('cliente.reale@azienda.example')
        ->and($log->subject)->toBe('Fattura 2026/15')
        ->and($log->payload['text'])->toContain('Fattura in allegato')
        ->and($log->sandbox_environment_id)->toBe($this->environment->id);
});

test('an e-mail of a production tenant is sent as usual, and one addressed only to persona users is always dropped', function (): void {
    app(TenantContext::class)->runWithTenant($this->production, function (): void {
        Mail::raw('Ciao', fn ($message) => $message->to('vero@azienda.example')->subject('Reale'));
    });

    expect(count(Mail::mailer()->getSymfonyTransport()->messages()))->toBe(1);

    app(TenantContext::class)->runWithTenant($this->production, function (): void {
        Mail::raw('Ciao', fn ($message) => $message->to('ceo.abc@sandbox.invalid')->subject('Persona'));
    });

    expect(count(Mail::mailer()->getSymfonyTransport()->messages()))->toBe(1);
});

test('notifications that would leave the platform are intercepted while the in-app ones stay', function (): void {
    $notification = new class extends Notification
    {
        public function via(object $notifiable): array
        {
            return ['mail', 'database'];
        }

        public function toMail(object $notifiable): MailMessage
        {
            return (new MailMessage)->subject('Scadenza')->line('Hello');
        }
    };

    app(TenantContext::class)->runWithTenant($this->sandbox, function () use ($notification): void {
        NotificationFacade::route('mail', 'qualcuno@azienda.example')->notify($notification);
    });

    expect(sandboxLogs($this, 'notification'))->toBe(1)
        ->and(count(Mail::mailer()->getSymfonyTransport()->messages()))->toBe(0);
});

test('SMS goes to the sink-hole inside a sandbox and to the gateway outside', function (): void {
    $sent = [];
    $this->app->bind(SmsGateway::class, fn () => new class($sent) implements SmsGateway
    {
        public function __construct(public array &$sent) {}

        public function send(string $to, string $message): void
        {
            $this->sent[] = $to;
        }
    });

    app(TenantContext::class)->runWithTenant($this->sandbox, fn () => app(SmsGateway::class)->send('+41791234567', 'Codice 123456'));

    expect($sent)->toBe([])->and(sandboxLogs($this, 'sms'))->toBe(1);

    app(TenantContext::class)->runWithTenant($this->production, fn () => app(SmsGateway::class)->send('+41791234567', 'Codice 654321'));

    expect($sent)->toBe(['+41791234567']);
});

test('every outbound HTTP call of a sandbox is answered by the sink-hole and logged by channel, and a production call goes through', function (): void {
    Http::fake(['*' => Http::response('real', 200)]);

    $responses = [];

    app(TenantContext::class)->runWithTenant($this->sandbox, function () use (&$responses): void {
        $responses[] = Http::post('https://api.invoicetronic.com/v1/send', ['xml' => '<FatturaElettronica/>']);
        $responses[] = Http::post('https://hooks.cliente.example/webhook/invoice', ['id' => 1]);
        $responses[] = Http::get('https://psd2.bank.example/accounts');
    });

    foreach ($responses as $response) {
        expect($response->status())->toBe(202)->and($response->header('X-Sandbox-Sinkhole'))->toBe('1');
    }

    Http::assertNothingSent();

    expect(sandboxLogs($this, 'sdi'))->toBe(1)
        ->and(sandboxLogs($this, 'webhook'))->toBe(1)
        ->and(sandboxLogs($this, 'banking'))->toBe(1);

    $real = app(TenantContext::class)->runWithTenant($this->production, fn () => Http::get('https://api.example.org/ping'));

    expect($real->body())->toBe('real');
    Http::assertSentCount(1);
});

test('the SDI gateway of a sandbox is the sink-hole gateway, whatever channel the tenant had, and keeps the FatturaPA file', function (): void {
    $this->sandbox->forceFill(['sdi_channel' => 'acube'])->save();

    $gateway = app(SdiGatewayManager::class)->for($this->sandbox->refresh());

    expect($gateway)->toBeInstanceOf(SandboxGateway::class);

    $result = $gateway->send($this->sandbox, 'IT01234567897_00001.xml', '<p:FatturaElettronica>demo</p:FatturaElettronica>');

    expect($result['response']['accepted'])->toBeTrue()
        ->and($result['response']['sandbox'])->toBeTrue()
        ->and(sandboxLogs($this, 'sdi'))->toBe(1)
        ->and(SandboxOutboundSinkholeLog::query()->where('channel', 'sdi')->firstOrFail()->payload['xml'])->toContain('FatturaElettronica');

    $this->production->forceFill(['sdi_channel' => 'local'])->save();

    expect(app(SdiGatewayManager::class)->for($this->production->refresh()))->not->toBeInstanceOf(SandboxGateway::class);
});

test('the eBill gateway of a sandbox is the sink-hole simulator and open banking uses the sandbox bank', function (): void {
    $setting = new EbillSetting(['tenant_id' => $this->sandbox->id]);

    expect(app(EbillGatewayFactory::class)->for($setting))->toBeInstanceOf(SinkholeEbillGateway::class);

    config(['open_banking.driver' => 'psd2']);

    $gateway = app(TenantContext::class)->runWithTenant($this->sandbox, fn () => app(OpenBankingService::class)->gateway());

    expect($gateway->name())->toBe('sandbox')
        ->and(sandboxLogs($this, 'banking'))->toBe(1);
});

test('the sink-hole log is served to the people inside the sandbox, newest first and filterable by channel', function (): void {
    app(TenantContext::class)->runWithTenant($this->sandbox, function (): void {
        Mail::raw('1', fn ($m) => $m->to('a@azienda.example')->subject('Uno'));
        app(SmsGateway::class)->send('+41790000000', 'due');
    });

    sandboxActAs($this, sandboxPersonaUser($this->environment, 'Employee'), $this->sandbox->id);

    $all = $this->getJson(SANDBOX_API.'/current/sinkhole-logs')->assertOk();

    expect($all->json('meta.total'))->toBe(2)->and($all->json('data.0.channel'))->toBe('sms');

    $this->getJson(SANDBOX_API.'/current/sinkhole-logs?channel=email')->assertOk()->assertJsonPath('meta.total', 1)->assertJsonPath('data.0.subject', 'Uno');

    $status = $this->getJson(SANDBOX_API.'/current')->assertOk();

    expect($status->json('data.sinkhole.intercepted_count'))->toBe(2)->and($status->json('data.sinkhole.active'))->toBeTrue();
});

test('nothing of a production tenant is ever written to the sink-hole log', function (): void {
    app(TenantContext::class)->runWithTenant($this->production, fn () => Mail::raw('x', fn ($m) => $m->to('p@azienda.example')->subject('Prod')));

    expect(DB::table('sandbox_outbound_sinkhole_logs')->where('tenant_id', $this->production->id)->count())->toBe(0);
});

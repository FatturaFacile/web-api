<?php

declare(strict_types=1);

use App\Actions\Sdi\ProcessSdiNotification;
use App\Contracts\SdiProvider;
use App\Models\EiInboundLog;
use App\Services\Tenancy\TenantContext;
use Illuminate\Routing\Middleware\ThrottleRequests;
use Illuminate\Support\Facades\Storage;
use Modules\SupplierPortal\SelfBilling\Models\SelfBillingEvent;
use Modules\SupplierPortal\SelfBilling\Models\SelfBillingRun;
use Tests\Support\SelfBillingFixtures;

require_once __DIR__.'/../../../Support/self_billing_helpers.php';

beforeEach(function (): void {
    Storage::fake('local');
    $this->withoutMiddleware(ThrottleRequests::class);
    $this->travelTo('2028-03-15 08:00:00');
    $this->tenant = SelfBillingFixtures::tenant();
    $this->accountant = SelfBillingFixtures::member($this->tenant, 'accountant');
    $this->supplier = SelfBillingFixtures::supplier($this->tenant);
    $this->agreement = SelfBillingFixtures::agreement($this->tenant, $this->supplier, 'IT', ['default_vat_nature' => 'N2.2']);

    $this->app->instance(SdiProvider::class, new class implements SdiProvider
    {
        public function name(): string
        {
            return 'fake';
        }

        public function send(string $fileName, string $xml): array
        {
            return ['uuid' => 'sb-sdi-uuid-1', 'response' => []];
        }
    });

    SelfBillingFixtures::receipt($this->tenant, $this->supplier, [['qty' => '2', 'price' => '10.0000', 'rate' => '22.00', 'description' => 'Bolt']], '2028-03-10');
    $this->runId = sbAs($this->accountant, $this->tenant)->postJson(SB_BASE.'/runs', ['agreement_id' => $this->agreement->id, 'period_from' => '2028-03-01', 'period_to' => '2028-03-31', 'generate' => true])->assertCreated()->json('data.id');
    sbAs($this->accountant, $this->tenant)->postJson(SB_BASE."/runs/{$this->runId}/issue")->assertOk();
});

afterEach(fn () => app(TenantContext::class)->clear());

function sbNotify(string $event, ?string $message = null, string $uuid = 'sb-sdi-uuid-1'): EiInboundLog
{
    return app(ProcessSdiNotification::class)->execute(['provider' => 'fake', 'uuid' => $uuid, 'event_type' => $event, 'message' => $message]);
}

function sbRun(string $id): SelfBillingRun
{
    return SelfBillingRun::withoutGlobalScopes()->findOrFail($id);
}

test('the SDI receipts of an issued self-billed document move the run through delivered to accepted without manual input', function (): void {
    $log = sbNotify('RC');

    expect($log->status)->toBe('processed')
        ->and($log->tenant_id)->toBe($this->tenant->id)
        ->and(sbRun($this->runId)->sdi_status)->toBe('DELIVERED')
        ->and(sbRun($this->runId)->sdi_outcome_at)->not->toBeNull();

    sbNotify('NEC1');
    expect(sbRun($this->runId)->sdi_status)->toBe('ACCEPTED');

    $events = SelfBillingEvent::withoutGlobalScopes()->where('subject_id', $this->runId)->pluck('event')->all();
    expect($events)->toContain('sdi_delivered', 'sdi_accepted');
});

test('a mancata consegna keeps the document valid and locked, and a later delivery receipt completes it', function (): void {
    sbNotify('MC');
    expect(sbRun($this->runId)->sdi_status)->toBe('UNDELIVERED');

    sbAs($this->accountant, $this->tenant)->postJson(SB_BASE."/runs/{$this->runId}/cancel", ['reason' => 'Mistake'])->assertUnprocessable();

    sbNotify('DT');
    expect(sbRun($this->runId)->sdi_status)->toBe('DELIVERED');
});

test('a rejection stores the reason, frees the run for cancellation, and a late receipt never moves it back', function (): void {
    sbNotify('NS', '00305 invalid VAT');

    expect(sbRun($this->runId)->sdi_status)->toBe('REJECTED')
        ->and(sbRun($this->runId)->sdi_error)->toBe('00305 invalid VAT');

    $late = sbNotify('RC');
    expect($late->status)->toBe('ignored')
        ->and(sbRun($this->runId)->sdi_status)->toBe('REJECTED');

    sbAs($this->accountant, $this->tenant)->postJson(SB_BASE."/runs/{$this->runId}/cancel", ['reason' => 'Rejected by SDI'])->assertOk();
});

test('a receipt arriving twice is processed once and a delivery receipt after the acceptance is ignored', function (): void {
    sbNotify('RC');
    $again = sbNotify('RC');
    expect($again->status)->toBe('processed');

    sbNotify('NEC1');
    expect(sbNotify('RC', 'late')->status)->toBe('ignored')
        ->and(sbRun($this->runId)->sdi_status)->toBe('ACCEPTED');
});

test('a receipt for an unknown transmission is still ignored', function (): void {
    expect(sbNotify('RC', null, 'other-uuid')->status)->toBe('ignored')
        ->and(sbRun($this->runId)->sdi_status)->toBe('SENT');
});

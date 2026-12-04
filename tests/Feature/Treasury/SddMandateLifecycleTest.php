<?php

declare(strict_types=1);

use App\Models\Contact;
use Illuminate\Validation\ValidationException;
use Modules\Treasury\Models\SddMandate;
use Modules\Treasury\Models\SddMandateEvent;
use Modules\Treasury\Services\Sdd\SddMandateService;

beforeEach(function (): void {
    treasurySetUp($this);
    treasuryActor($this, 'accountant');
    $this->customer = treasuryInTenant($this->tenant, fn (): Contact => Contact::withoutGlobalScopes()->create([
        'tenant_id' => $this->tenant->id, 'name' => 'Cliente Debitore Srl', 'type' => 'customer',
    ]));
});

/**
 * @return array<string, mixed>
 */
function sddMandatePayload(object $test, array $overrides = []): array
{
    return array_merge([
        'customer_id' => $test->customer->id, 'mandate_reference' => 'rum-2026-001', 'scheme' => 'CORE', 'sequence_mode' => SddMandate::RECURRENT,
        'signature_date' => '2026-01-10', 'debtor_name' => 'Cliente Debitore Srl', 'debtor_iban' => 'DE89 3704 0044 0532 0130 00',
        'creditor_identifier' => 'IT12ZZZ0000012345678901', 'notice_days' => 14,
    ], $overrides);
}

test('a mandate is created with a normalised reference and a consent log entry', function (): void {
    $service = app(SddMandateService::class);
    $mandate = $service->create(sddMandatePayload($this), null);

    expect($mandate->mandate_reference)->toBe('RUM-2026-001')
        ->and($mandate->debtor_iban)->toBe('DE89370400440532013000')
        ->and($mandate->status)->toBe(SddMandate::ACTIVE)
        ->and(SddMandateEvent::query()->where('mandate_id', $mandate->id)->count())->toBeGreaterThanOrEqual(1);
});

test('a duplicate reference or an invalid IBAN is refused', function (): void {
    $service = app(SddMandateService::class);
    $service->create(sddMandatePayload($this), null);

    expect(fn () => $service->create(sddMandatePayload($this), null))->toThrow(ValidationException::class)
        ->and(fn () => $service->create(sddMandatePayload($this, ['mandate_reference' => 'RUM-2', 'debtor_iban' => 'DE00000000000000000000']), null))->toThrow(ValidationException::class);
});

test('suspend, reactivate and revoke are recorded in the consent log', function (): void {
    $service = app(SddMandateService::class);
    $mandate = $service->create(sddMandatePayload($this), null);

    $service->suspend($mandate, 'Customer request', null);
    expect($mandate->fresh()->status)->toBe(SddMandate::SUSPENDED);

    $service->reactivate($mandate->fresh(), null);
    expect($mandate->fresh()->status)->toBe(SddMandate::ACTIVE);

    $service->revoke($mandate->fresh(), 'Closed account', null);
    expect($mandate->fresh()->status)->toBe(SddMandate::REVOKED)
        ->and(SddMandateEvent::query()->where('mandate_id', $mandate->id)->count())->toBeGreaterThanOrEqual(4);
});

test('the consent log is append-only', function (): void {
    $mandate = app(SddMandateService::class)->create(sddMandatePayload($this), null);
    $event = SddMandateEvent::query()->where('mandate_id', $mandate->id)->firstOrFail();

    expect(fn () => $event->update(['event' => 'tampered']))->toThrow(LogicException::class)
        ->and(fn () => $event->delete())->toThrow(LogicException::class);
});

<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\Communication\Models\DeliveryLog;
use Modules\NutritionPractice\Application\Services\ReminderService;
use Modules\NutritionPractice\Models\CarePackage;

require_once __DIR__.'/NutritionSupport.php';

uses(RefreshDatabase::class);

/**
 * A package of a patient linked to a customer with a phone number, with the next visit in the given number of days.
 *
 * @param  array<string, mixed>  $package
 * @param  array<string, mixed>  $contact
 */
function nuDuePackage(object $test, int $inDays, array $package = [], array $contact = []): string
{
    $client = nuClient($test, $contact);
    $record = nuRecord($test, ['customer_id' => (string) $client->id]);

    return (string) $test->postJson(NU_API.'/records/'.$record->id.'/packages', array_merge([
        'name' => 'Pack', 'follow_up_visits_included' => 2, 'total_price' => 200, 'reminder_channel' => 'whatsapp', 'reminder_days_before' => 2,
        'next_recommended_visit_date' => now()->addDays($inDays)->toDateString(),
    ], $package))->assertCreated()->json('data.id');
}

test('the reminder goes out when the next visit is inside the reminder window and only once per visit date', function (): void {
    nuSetUp($this);
    $packageId = nuDuePackage($this, 2);

    expect(app(ReminderService::class)->sendDue())->toBe(1);

    $log = DeliveryLog::query()->where('document_id', $packageId)->firstOrFail();
    expect($log->channel)->toBe('whatsapp')->and($log->message_type)->toBe('nutrition_followup_reminder')->and($log->status)->not->toBe('failed');
    $package = CarePackage::query()->findOrFail($packageId);
    expect($package->last_reminder_visit_date?->toDateString())->toBe('2027-01-20')->and($package->last_reminder_sent_at)->not->toBeNull();

    expect(app(ReminderService::class)->sendDue())->toBe(0)->and(DeliveryLog::query()->where('document_id', $packageId)->count())->toBe(1);
});

test('a visit outside the window, a cancelled package and a package without recipient are not reminded', function (): void {
    nuSetUp($this);
    nuDuePackage($this, 10);
    $cancelled = nuDuePackage($this, 1);
    $this->postJson(NU_API.'/packages/'.$cancelled.'/cancel')->assertOk();
    nuDuePackage($this, 1, [], ['phone' => null, 'email' => null]);

    expect(app(ReminderService::class)->sendDue())->toBe(0)->and(DeliveryLog::query()->count())->toBe(0);
});

test('a new visit date is reminded again', function (): void {
    nuSetUp($this);
    $packageId = nuDuePackage($this, 1);
    expect(app(ReminderService::class)->sendDue())->toBe(1);

    $this->postJson(NU_API.'/packages/'.$packageId.'/schedule-next', ['next_recommended_visit_date' => now()->addDays(2)->toDateString()])->assertOk();

    expect(app(ReminderService::class)->sendDue())->toBe(1)->and(DeliveryLog::query()->where('document_id', $packageId)->count())->toBe(2);
});

test('both channels send one message each and the e-mail channel uses the e-mail address of the patient', function (): void {
    nuSetUp($this);
    $packageId = nuDuePackage($this, 1, ['reminder_channel' => 'both']);

    expect(app(ReminderService::class)->sendDue())->toBe(1);

    $logs = DeliveryLog::query()->where('document_id', $packageId)->orderBy('channel')->get();
    expect($logs->pluck('channel')->all())->toBe(['email', 'whatsapp'])->and($logs->firstWhere('channel', 'email')?->recipient)->toBe('giulia@example.com');
});

test('the practitioner can send the reminder now and gets an error when nobody can be reached', function (): void {
    nuSetUp($this);
    $packageId = nuDuePackage($this, 20);

    $this->postJson(NU_API.'/packages/'.$packageId.'/remind')->assertOk()->assertJsonPath('data.id', $packageId);
    expect(DeliveryLog::query()->where('document_id', $packageId)->count())->toBe(1);

    $silent = nuDuePackage($this, 20, [], ['phone' => null, 'email' => null]);
    $this->postJson(NU_API.'/packages/'.$silent.'/remind')->assertUnprocessable()->assertJsonPath('code', 'no_reminder_recipient');
});

test('the console command reminds every company and the other company is left alone', function (): void {
    nuSetUp($this);
    $packageId = nuDuePackage($this, 1);

    $this->artisan('nutrition:send-followup-reminders')->assertExitCode(0);

    expect(DeliveryLog::query()->withoutGlobalScopes()->where('document_id', $packageId)->count())->toBe(1);
    $this->artisan('nutrition:send-followup-reminders', ['--tenant' => $this->otherTenant->id])->assertExitCode(0);
    expect(DeliveryLog::query()->withoutGlobalScopes()->where('document_id', $packageId)->count())->toBe(1);
});

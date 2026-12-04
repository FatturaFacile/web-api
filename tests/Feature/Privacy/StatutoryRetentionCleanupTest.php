<?php

declare(strict_types=1);

use App\Models\Invoice;
use App\Models\Privacy\PrivacyRetentionPolicy;
use App\Models\Privacy\PrivacyRetentionRun;
use App\Models\Tenant;
use App\Services\Privacy\PersonalDataRegistry;
use App\Services\Privacy\PersonalDataRetention;
use App\Services\Privacy\StatutoryRetentionCatalogue;
use App\Services\Tenancy\TenantContext;
use Enterprise\AuditLedger\Models\AuditLedgerEntry;
use Illuminate\Console\Scheduling\CallbackEvent;
use Illuminate\Console\Scheduling\Event;
use Illuminate\Console\Scheduling\Schedule;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\Storage;
use Illuminate\Support\Str;
use Modules\Documents\Jobs\ApplyDocumentRetentionJob;
use Modules\Documents\Models\DmsDocument;
use Modules\Documents\Models\DmsRetentionPolicy;
use Modules\Documents\Services\DocumentRetention;
use Modules\DocumentTrust\Enums\PreservationDocumentClass;
use Modules\HumanResources\Jobs\PurgeExpiredEmployeeDocumentsJob;
use Modules\HumanResources\Models\Employee;
use Modules\HumanResources\Models\EmployeeDocument;
use Modules\HumanResources\Models\TimeClockEvent;
use Modules\HumanResources\Models\TimeDailyRecord;
use Modules\HumanResources\Services\EmployeeDocumentService;
use Tests\Support\PrivacyFixtures;

uses(RefreshDatabase::class);

/**
 * Every scheduled entry of routes/console.php, classified. An entry missing from both lists fails the test, so a new
 * cleanup is reviewed against the statutory retention classes before it ships.
 */
const SCHEDULE_CLEANUPS = [
    'tenants:backup' => 'backups: rotation only, archives are copies (open question)',
    'tenants:restore-drill' => 'restore drill: read-only verification of the latest archive, deletes nothing',
    'tenants:backup-check' => 'backup alerting: read-only check of backup age, deletes nothing',
    'auth:prune-unverified-users' => 'unverified accounts, no statutory record',
    'sanctum:prune-expired' => 'expired tokens',
    'model:prune' => 'password reset tokens',
    'telescope:prune' => 'debug entries',
    'webhooks:prune' => 'webhook delivery log, technical data',
    'time:purge-expired' => 'guarded: working time records, 5 years',
    'privacy:apply-retention' => 'guarded: erasable tables only',
    'privacy:run-retention-purge' => 'guarded: erasable tables only, fiscal and payroll rules are statutory locked and skipped',
    'demo:reset' => 'guarded: demo flag, never in production',
    'workflow:prune-tokens' => 'approval tokens, not approval decisions',
    'hr:purge-applications' => 'applicant data, erasable',
    'dms:retention' => 'guarded: statutory document types',
    'hr:purge-employee-documents' => 'guarded: payslips and contracts',
    'visitors:purge' => 'visitor data, erasable',
    'hr:recruiting:purge-expired-candidates' => 'candidate data past the consent period, erasable (anonymisation)',
    'platform:prune-idempotency-keys' => 'idempotency keys, technical data',
    'mfg:mes-prune-changes' => 'change log of the reference data pulled by the MES Core, technical data (the entities stay)',
    'associations:expire-memberships' => 'import previews, memberships stay',
    'sales:expire-quotes' => 'status change only',
    'inventory:expire-lots' => 'status change only',
    'inventory:quarantine-expired-lots' => 'moves expired stock to the scrap area, nothing is deleted',
    'inventory:expiring-lot-alerts' => 'notifications only',
    'inventory:expire-reservations' => 'status change only',
    'contracts:deadlines' => 'status change only',
    'sdi:expire-pa-deadlines' => 'status change only',
    'document-trust:verify-preservation' => 'verification only, disposal is manual',
    'Enterprise\EventBus\Jobs\MaintainOutboxLifecycleJob' => 'outbox archive copies (open question)',
    'marketing:refresh-segments' => 'recomputed audience membership of the marketing segments (derived data, no statutory record; consents and suppressions stay)',
    'sandbox:purge-expired' => 'sandbox and demo environments past their expiry: fictitious or masked copies, no statutory record (a production tenant is never touched, see SandboxEnvironment::validateNotProduction)',
    'observability:prune' => 'diagnostics only (slow queries, endpoint samples, connector probes): technical data, no business or statutory record',
];

const SCHEDULE_NON_CLEANUPS = [
    'fatturafacile:preservation:run', 'fatturafacile:preservation:verify', 'subscriptions:process', 'general-ledger:run-scheduled', 'analytics:refresh-kpi-snapshots', 'analytics:run-scheduled-exports', 'analytics:dispatch-scheduled-reports',
    'webhooks:dispatch-overdue', 'treasury:open-banking-sync', 'invoices:send-reminders', 'ecommerce:sync-orders', 'sdi:poll', 'Enterprise\EventBus\Jobs\RelayOutboxEventsJob',
    'Modules\Treasury\Currency\Infrastructure\Jobs\SyncDailyRatesJob', 'Modules\Treasury\Currency\Infrastructure\Jobs\SyncEstvMonthlyRatesJob', 'Modules\Treasury\Currency\Infrastructure\Jobs\ReverseRevaluationsJob',
    'workflow:webhooks', 'workflow:timeouts', 'workflow:reminders', 'crm:activity-reminders', 'esm:sla-breaches', 'esm:support-mailboxes', 'esm:contract-renewals',
    'forecasting:train-payment-models', 'forecasting:refresh-liquidity', 'liquidity:evaluate-alerts', 'crisis-monitoring:compute', 'olive-mill:send-reminders', 'nutrition:send-followup-reminders', 'workshop-tire-shop:run-campaigns', 'fleet:evaluate-deadlines', 'ip:check-statutory-deadlines', 'Modules\DynamicMultiCurrencyPricing\Jobs\EvaluateFxCorridorsJob', 'ModulesDynamicMultiCurrencyPricingJobsvaluateFxCorridorsJob', 'surgery-clinic:reconcile-fees', 'private-security:scan-expiring-credentials', 'private-security:detect-missed-checkpoints', 'forecasting:generate-sku-demand', 'msp:scan-sla', 'msp:daily', 'ai-cognitive:nightly-scoring',
    'inventory:run-due-cycle-counts', 'inventory:close-period', 'inventory:reorder-rules', 'inventory:valuation', 'procurement:expiring-contracts', 'procurement:supplier-otif', 'procurement:overdue-order-reminders', 'procurement:invoice-matching', 'procurement:generate-purchase-suggestions', 'procurement:grir-close', 'hr:expiring-certifications', 'hse:check-expirations', 'tender:scan-alerts',
    'eam:expiring-coverage', 'hr:leave-accruals', 'subscriptions:metered-usage', 'manufacturing:mrp', 'manufacturing:forecast',
    'associations:fee-reminders', 'associations:renewal-reminders', 'associations:certificate-alerts', 'associations:volunteer-alerts',
    'customs:assessment-decisions', 'workspace:sync', 'fiscal-retail:retry-transmissions', 'subscriptions:renewals', 'subscriptions:billing-run',
    'subscriptions:revenue-recognition', 'appointments:reminders',
    'platform:notification-digests', 'platform:notification-alert-rules', 'esm:preventive-maintenance', 'dms:anchor-preservation-chain',
    'contracts:expire-signature-requests', 'signatures:lifecycle', 'facility:release-no-shows', 'facility:generate-inspections', 'hospitality:release-expired-blocks',
    'practice:expire-fee-proposals', 'communication:due-campaigns', 'subscriptions:indexation',
    'exports:run-scheduled', 'business-intelligence:run-snapshots', 'marketplace:check-health', 'supplier-portal:alert-expiring-documents',
    'crm:process-automation', 'ebill:poll-pending-statuses', 'esm:loaners:scan-overdue', 'billing:process-recurring', 'audit:archive-worm', 'mfg:mes-shift-instances', 'projects:evm-snapshots',
    'observability:probe-connectors', 'observability:evaluate-alerts', 'erepair:unclaimed-reminders',
    'observability:probe-connectors', 'erepair:unclaimed-reminders', 'sandbox:build-snapshots',
    'budgeting:reconcile-commitments', 'marketing:run-journeys', 'gdo-trade-terms:accrue', 'franchise-network:maintenance', 'franchise-network:royalties', 'franchise-network:benchmark', 'distribution:drp-run',
    'passenger-transport:track-flights', 'returns:scan-overdue-replacements', 'surveys:process-dispatches', 'surveys:enqueue-semi-annual', 'foreign-vat:deadline-alerts', 'esterometro:check-deadlines',
    'vendor-rating:snapshot', 'cmms:evaluate-maintenance-plans', 'cmms:evaluate-spare-part-reorders', 'eam:evaluate-preventive-maintenance',
    'debt-leasing:check-guarantees', 'debt-leasing:flag-overdue', 'collaboration:sync-calendars', 'collaboration:expire-cards',
    'corporate-conventions:expire', 'rti:calculate-monthly-demurrage', 'rti:send-custody-statements', 'rti:refresh-compliance', 'reports:dispatch-scheduled', 'Enterprise\AuditLedger\Jobs\CreateDailyCheckpointsJob', 'Enterprise\AuditLedger\Jobs\VerifyAuditChainsJob',
];

beforeEach(function (): void {
    $this->travelTo('2026-11-06 10:00:00');
    Storage::fake('local');
    config(['filesystems.private_disk' => 'local']);
    $this->tenant = PrivacyFixtures::tenant('Statutory AG');
});

afterEach(fn () => app(TenantContext::class)->clear());

/**
 * Name of a scheduled event: its name or job class, or the artisan command without arguments.
 */
function statutoryScheduleName(Event $event): string
{
    $name = $event instanceof CallbackEvent ? (string) $event->description : (string) preg_replace("/^.*?artisan['\"]?\s+/", '', (string) $event->command);

    return explode(' ', $name)[0];
}

function statutoryDocument(Tenant $tenant, ?string $type, string $createdAt, DmsRetentionPolicy $policy): DmsDocument
{
    $document = DmsDocument::factory()->create([
        'tenant_id' => $tenant->id,
        'document_type' => $type,
        'retention_policy_id' => $policy->id,
        'retention_until' => now()->subDay()->toDateString(),
    ]);
    DmsDocument::withoutGlobalScopes()->whereKey($document->id)->toBase()->update(['created_at' => $createdAt]);

    return $document;
}

function statutoryEmployeeDocument(Tenant $tenant, Employee $employee, string $type, string $createdAt): EmployeeDocument
{
    $document = EmployeeDocument::factory()->create([
        'tenant_id' => $tenant->id,
        'employee_id' => $employee->id,
        'document_type' => $type,
        'file_path' => 'hr/'.Str::uuid().'.pdf',
        'retention_until' => now()->subDay()->toDateString(),
    ]);
    EmployeeDocument::withoutGlobalScopes()->whereKey($document->id)->toBase()->update(['created_at' => $createdAt]);
    Storage::disk('local')->put($document->file_path, 'x');

    return $document;
}

test('every registry entry that is not erasable has a catalogue rule, and every preservation class is a fiscal record', function (): void {
    foreach ((new PersonalDataRegistry)->entries() as $entry) {
        expect(StatutoryRetentionCatalogue::covers($entry->retention))->toBe(! $entry->retention->isErasable(), $entry->key());
    }

    foreach (PreservationDocumentClass::cases() as $class) {
        expect(StatutoryRetentionCatalogue::retentionForDocumentType($class->value))->toBe(PersonalDataRetention::FiscalRecord)
            ->and(StatutoryRetentionCatalogue::minimumYears(PersonalDataRetention::FiscalRecord))->toBe($class->suggestedRetentionYears());
    }

    expect(StatutoryRetentionCatalogue::retentionForDocumentType('brochure'))->toBeNull()
        ->and(StatutoryRetentionCatalogue::retentionForDocumentType(null))->toBeNull();
});

test('the catalogue matches document types case-insensitively and by their Italian and English names', function (string $documentType, PreservationDocumentClass $class): void {
    expect(StatutoryRetentionCatalogue::preservationClassForDocumentType($documentType))->toBe($class)
        ->and(StatutoryRetentionCatalogue::retentionForDocumentType($documentType))->toBe(PersonalDataRetention::FiscalRecord);
})->with([
    ['Payslip', PreservationDocumentClass::Payslip],
    [' busta  paga ', PreservationDocumentClass::Payslip],
    ['Cedolino', PreservationDocumentClass::Payslip],
    ['pay-slip', PreservationDocumentClass::Payslip],
    ['Issued Invoice', PreservationDocumentClass::IssuedInvoice],
    ['fattura', PreservationDocumentClass::IssuedInvoice],
    ['INVOICE', PreservationDocumentClass::IssuedInvoice],
    ['fattura_ricevuta', PreservationDocumentClass::ReceivedInvoice],
    ['Libro giornale', PreservationDocumentClass::LedgerBook],
    ['Contratto', PreservationDocumentClass::Contract],
    ['contract ', PreservationDocumentClass::Contract],
]);

test('the catalogue holds a record until its period elapsed and evidence indefinitely', function (): void {
    $fiscal = PersonalDataRetention::FiscalRecord;

    expect(StatutoryRetentionCatalogue::isUnderRetention($fiscal, now()->subYears(9)))->toBeTrue()
        ->and(StatutoryRetentionCatalogue::isUnderRetention($fiscal, now()->subYears(10)->subDay()))->toBeTrue()
        ->and(StatutoryRetentionCatalogue::isUnderRetention($fiscal, now()->parse('2016-01-01')))->toBeTrue()
        ->and(StatutoryRetentionCatalogue::isUnderRetention($fiscal, now()->parse('2015-12-31')))->toBeFalse()
        ->and(StatutoryRetentionCatalogue::retentionEndsAt($fiscal, now()->parse('2016-03-15'))?->toDateString())->toBe('2026-12-31')
        ->and(StatutoryRetentionCatalogue::retentionEndsAt(PersonalDataRetention::Evidence, now()))->toBeNull()
        ->and(StatutoryRetentionCatalogue::isUnderRetention(PersonalDataRetention::StatutoryEmployment, now()->subYears(4)))->toBeTrue()
        ->and(StatutoryRetentionCatalogue::isUnderRetention(PersonalDataRetention::StatutoryEmployment, now()->subYears(6)))->toBeFalse()
        ->and(StatutoryRetentionCatalogue::isUnderRetention(PersonalDataRetention::Evidence, now()->subYears(50)))->toBeTrue()
        ->and(StatutoryRetentionCatalogue::isUnderRetention(PersonalDataRetention::Erasable, now()->subYears(50)))->toBeFalse()
        ->and(StatutoryRetentionCatalogue::isUnderRetention($fiscal, null))->toBeTrue()
        ->and(StatutoryRetentionCatalogue::isUnderRetention(PersonalDataRetention::Erasable, null))->toBeFalse();
});

test('dms:retention keeps statutory documents inside their period and moves their retention date to its end', function (): void {
    $policy = DmsRetentionPolicy::factory()->create(['tenant_id' => $this->tenant->id, 'retention_months' => 1, 'action' => 'delete']);
    $payslip = statutoryDocument($this->tenant, 'Busta paga', now()->subYears(2)->toDateTimeString(), $policy);
    $ledger = statutoryDocument($this->tenant, 'ledger_book', now()->subYears(9)->toDateTimeString(), $policy);
    $elapsed = statutoryDocument($this->tenant, 'payslip', now()->subYears(11)->toDateTimeString(), $policy);
    $other = statutoryDocument($this->tenant, null, now()->subYears(2)->toDateTimeString(), $policy);

    app(TenantContext::class)->runWithTenant($this->tenant, fn () => (new ApplyDocumentRetentionJob((string) $this->tenant->id))->handle(app(DocumentRetention::class)));

    $exists = fn (DmsDocument $document): bool => DmsDocument::withoutGlobalScopes()->whereKey($document->id)->whereNull('deleted_at')->exists();
    expect($exists($payslip))->toBeTrue()
        ->and($exists($ledger))->toBeTrue()
        ->and($exists($elapsed))->toBeFalse()
        ->and($exists($other))->toBeFalse()
        ->and(AuditLedgerEntry::query()->where('action', 'DOCUMENT_RETENTION_HELD_STATUTORY')->count())->toBe(2)
        ->and(DmsDocument::withoutGlobalScopes()->findOrFail($payslip->id)->retention_until?->toDateString())->toBe('2034-12-31')
        ->and(DmsDocument::withoutGlobalScopes()->findOrFail($ledger->id)->retention_until?->toDateString())->toBe('2027-12-31');

    $this->travelTo('2026-11-07 10:00:00');
    app(TenantContext::class)->runWithTenant($this->tenant, fn () => (new ApplyDocumentRetentionJob((string) $this->tenant->id))->handle(app(DocumentRetention::class)));

    expect(AuditLedgerEntry::query()->where('action', 'DOCUMENT_RETENTION_HELD_STATUTORY')->count())->toBe(2)
        ->and($exists($payslip))->toBeTrue();
});

test('dms:retention does not archive statutory documents inside their period', function (): void {
    $policy = DmsRetentionPolicy::factory()->create(['tenant_id' => $this->tenant->id, 'retention_months' => 1, 'action' => 'archive']);
    $ledger = statutoryDocument($this->tenant, 'ledger_book', now()->subYears(2)->toDateTimeString(), $policy);
    $other = statutoryDocument($this->tenant, null, now()->subYears(2)->toDateTimeString(), $policy);

    app(TenantContext::class)->runWithTenant($this->tenant, fn () => (new ApplyDocumentRetentionJob((string) $this->tenant->id))->handle(app(DocumentRetention::class)));

    $status = fn (DmsDocument $document): ?string => DmsDocument::withoutGlobalScopes()->whereKey($document->id)->value('status');
    expect($status($ledger))->toBe('active')
        ->and($status($other))->toBe('archived')
        ->and(AuditLedgerEntry::query()->where('action', 'DOCUMENT_RETENTION_HELD_STATUTORY')->count())->toBe(1);
});

test('hr:purge-employee-documents keeps payslips and contracts inside their period even after the retention date', function (): void {
    $employee = Employee::factory()->active()->create(['tenant_id' => $this->tenant->id]);
    $payslip = statutoryEmployeeDocument($this->tenant, $employee, 'payslip', now()->subYears(9)->toDateTimeString());
    $contract = statutoryEmployeeDocument($this->tenant, $employee, 'contract', now()->subYears(3)->toDateTimeString());
    $oldPayslip = statutoryEmployeeDocument($this->tenant, $employee, 'payslip', now()->subYears(11)->toDateTimeString());
    $warning = statutoryEmployeeDocument($this->tenant, $employee, 'warning', now()->subYears(1)->toDateTimeString());

    (new PurgeExpiredEmployeeDocumentsJob((string) $this->tenant->id))->handle(app(EmployeeDocumentService::class));

    $find = fn (EmployeeDocument $document): ?EmployeeDocument => EmployeeDocument::withoutGlobalScopes()->withTrashed()->find($document->id);
    expect($find($payslip))->not->toBeNull()
        ->and($find($contract))->not->toBeNull()
        ->and($find($oldPayslip))->toBeNull()
        ->and($find($warning))->toBeNull()
        ->and($find($payslip)?->retention_until?->toDateString())->toBe('2027-12-31')
        ->and($find($contract)?->retention_until?->toDateString())->toBe('2033-12-31');
    Storage::disk('local')->assertExists($payslip->file_path);
});

test('hr:purge-employee-documents counts the statutory period from the issue date when there is one', function (): void {
    $employee = Employee::factory()->active()->create(['tenant_id' => $this->tenant->id]);
    $issuedLongAgo = statutoryEmployeeDocument($this->tenant, $employee, 'payslip', now()->subYear()->toDateTimeString());
    $issuedLongAgo->update(['issue_date' => '2015-06-30']);
    $issuedRecently = statutoryEmployeeDocument($this->tenant, $employee, 'payslip', now()->subYear()->toDateTimeString());
    $issuedRecently->update(['issue_date' => '2018-06-30']);

    (new PurgeExpiredEmployeeDocumentsJob((string) $this->tenant->id))->handle(app(EmployeeDocumentService::class));

    expect(EmployeeDocument::withoutGlobalScopes()->withTrashed()->find($issuedLongAgo->id))->toBeNull()
        ->and(EmployeeDocument::withoutGlobalScopes()->withTrashed()->find($issuedRecently->id)?->retention_until?->toDateString())->toBe('2028-12-31');
});

test('time:purge-expired keeps working time records inside five whole years, whatever the company setting', function (): void {
    $this->tenant->update(['settings' => ['preferences' => ['time_tracking' => ['retention_years' => 1]]]]);
    $userId = (string) Str::uuid7();
    $event = TimeClockEvent::factory()->create(['tenant_id' => $this->tenant->id, 'user_id' => $userId, 'occurred_at' => '2022-03-01 08:00:00']);
    $record = TimeDailyRecord::factory()->create(['tenant_id' => $this->tenant->id, 'user_id' => $userId, 'work_date' => '2022-03-01']);
    $expired = TimeDailyRecord::factory()->create(['tenant_id' => $this->tenant->id, 'user_id' => $userId, 'work_date' => '2020-12-31']);

    $this->artisan('time:purge-expired')->assertSuccessful();

    expect(TimeClockEvent::withoutGlobalScopes()->whereKey($event->id)->exists())->toBeTrue()
        ->and(TimeDailyRecord::withoutGlobalScopes()->whereKey($record->id)->exists())->toBeTrue()
        ->and(TimeDailyRecord::withoutGlobalScopes()->whereKey($expired->id)->exists())->toBeFalse();
});

test('privacy:apply-retention skips a policy on a fiscal table and changes no row', function (): void {
    $invoice = PrivacyFixtures::invoice($this->tenant, PrivacyFixtures::contact($this->tenant), now()->subYears(9)->toDateString());
    $before = Invoice::withoutGlobalScopes()->findOrFail($invoice->id)->getAttributes();
    PrivacyRetentionPolicy::create(['id' => (string) Str::uuid7(), 'tenant_id' => $this->tenant->id, 'entry_key' => 'invoices', 'retention_days' => 30, 'is_active' => true, 'action' => 'anonymise']);

    $this->artisan('privacy:apply-retention')->assertSuccessful();

    expect(PrivacyRetentionRun::withoutGlobalScopes()->where('tenant_id', $this->tenant->id)->where('entry_key', 'invoices')->value('status'))->toBe('skipped')
        ->and(Invoice::withoutGlobalScopes()->findOrFail($invoice->id)->getAttributes())->toBe($before);
});

test('demo:reset refuses to run unless the demo flag is set and changes nothing', function (): void {
    config(['app.demo_reset' => false]);
    $invoice = PrivacyFixtures::invoice($this->tenant, PrivacyFixtures::contact($this->tenant));

    $this->artisan('demo:reset')->assertFailed();

    expect(Invoice::withoutGlobalScopes()->whereKey($invoice->id)->exists())->toBeTrue()
        ->and(Tenant::query()->whereKey($this->tenant->id)->exists())->toBeTrue();
});

test('demo:reset refuses to run in production even with the demo flag set', function (): void {
    config(['app.demo_reset' => true]);
    app()->detectEnvironment(fn (): string => 'production');
    $invoice = PrivacyFixtures::invoice($this->tenant, PrivacyFixtures::contact($this->tenant));

    $this->artisan('demo:reset')->assertFailed();

    expect(Invoice::withoutGlobalScopes()->whereKey($invoice->id)->exists())->toBeTrue()
        ->and(app()->isDownForMaintenance())->toBeFalse();
});

test('every scheduled entry is classified and none runs a preservation disposal', function (): void {
    $names = collect(app(Schedule::class)->events())->map(statutoryScheduleName(...))->unique()->values()->all();
    $classified = [...array_keys(SCHEDULE_CLEANUPS), ...SCHEDULE_NON_CLEANUPS];

    expect(array_values(array_diff($names, $classified)))->toBe([], 'Scheduled entries not classified for statutory retention')
        ->and(array_values(array_diff(array_keys(SCHEDULE_CLEANUPS), $names)))->toBe([], 'Classified cleanups no longer scheduled')
        ->and(collect($names)->filter(fn (string $name): bool => str_contains(strtolower($name), 'dispos'))->all())->toBe([]);
});

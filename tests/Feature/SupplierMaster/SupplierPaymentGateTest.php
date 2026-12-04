<?php

declare(strict_types=1);

use App\Models\PassiveInvoice;
use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Validation\ValidationException;
use Modules\Procurement\Contracts\SupplierComplianceGateInterface;
use Modules\Procurement\Exceptions\SupplierComplianceBlockedException;
use Modules\Treasury\Actions\ExportSupplierPaymentsAction;

require_once dirname(__DIR__).'/Procurement/ProcurementEnterpriseFixtures.php';

uses(RefreshDatabase::class);

const SPG_BASE = '/api/v1/procurement/supplier-master';

beforeEach(function (): void {
    $this->tenant = procTenant('Pagamenti Fornitori');
    $this->admin = procMember($this->tenant, 'admin');
    procActAs($this->admin, $this->tenant);
});

afterEach(fn () => app(TenantContext::class)->clear());

/**
 * An Italian supplier whose mandatory DURC in the certificate vault is already expired.
 */
function spgSupplierWithExpiredDurc(): string
{
    $id = procSupplier('Fornitore Scaduto');
    test()->putJson(SPG_BASE."/suppliers/{$id}/profile", [
        'country_code' => 'IT', 'legal_name' => 'Fornitore Scaduto Srl', 'supplier_type' => 'goods', 'partita_iva' => '12345678903',
    ])->assertOk();
    test()->postJson(SPG_BASE."/suppliers/{$id}/certifications", [
        'document_type' => 'durc', 'certificate_number' => 'DURC-1', 'expires_at' => now()->subDays(3)->toDateString(),
    ])->assertCreated();

    return $id;
}

function spgPaymentMode(string $mode): void
{
    $settings = test()->getJson(SPG_BASE.'/settings')->assertOk()->json('data');
    test()->putJson(SPG_BASE.'/settings', [...$settings, 'block_mode_payment' => $mode])->assertOk()->assertJsonPath('data.block_mode_payment', $mode);
}

function spgPay(string $tenantId, string $supplierId): void
{
    app(SupplierComplianceGateInterface::class)->assertCanBePaid($tenantId, $supplierId);
}

test('the payment stage is "warn" by default: an expired certificate does not stop the payment', function (): void {
    $id = spgSupplierWithExpiredDurc();

    $this->getJson(SPG_BASE.'/settings')->assertOk()->assertJsonPath('data.block_mode_payment', 'warn');
    $this->getJson(SPG_BASE."/suppliers/{$id}/po-eligibility")->assertOk()
        ->assertJsonPath('data.payment.mode', 'warn')
        ->assertJsonPath('data.payment.eligible', true);

    spgPay((string) $this->tenant->id, $id);
    expect(true)->toBeTrue();
});

test('in block mode an expired DURC in the certificate vault refuses the payment and names the certificate', function (): void {
    $id = spgSupplierWithExpiredDurc();
    spgPaymentMode('block');

    try {
        spgPay((string) $this->tenant->id, $id);
        $this->fail('The payment of a supplier with an expired DURC must be refused.');
    } catch (SupplierComplianceBlockedException $exception) {
        expect($exception->scope)->toBe('PAYMENT')
            ->and($exception->supplierId)->toBe($id)
            ->and(array_column($exception->issues, 'code'))->toContain('certification_expired:durc')
            ->and($exception->getMessage())->toContain('durc');
    }
});

test('an audited override that covers the payment stage lets the payment through', function (): void {
    $id = spgSupplierWithExpiredDurc();
    spgPaymentMode('block');

    $this->postJson(SPG_BASE."/suppliers/{$id}/overrides", ['actions' => ['payment'], 'reason' => 'Salary related supplier, DURC renewal in progress', 'valid_until' => now()->addWeek()->toDateString()])->assertCreated();

    spgPay((string) $this->tenant->id, $id);

    // An override of the order stages alone does not cover the payment.
    $other = spgSupplierWithExpiredDurc();
    $this->postJson(SPG_BASE."/suppliers/{$other}/overrides", ['actions' => ['create', 'issue'], 'reason' => 'Spare parts only, not the payment', 'valid_until' => now()->addWeek()->toDateString()])->assertCreated();
    expect(fn () => spgPay((string) $this->tenant->id, $other))->toThrow(SupplierComplianceBlockedException::class);
});

test('switching the payment stage off lets the payment through', function (): void {
    $id = spgSupplierWithExpiredDurc();
    spgPaymentMode('block');
    spgPaymentMode('off');

    spgPay((string) $this->tenant->id, $id);
    expect(true)->toBeTrue();
});

test('the bank export of a supplier blocked by the certificate vault is refused, and an override reaches the next check', function (): void {
    $id = spgSupplierWithExpiredDurc();
    spgPaymentMode('block');
    $invoice = app(TenantContext::class)->runWithTenant($this->tenant, fn (): PassiveInvoice => PassiveInvoice::create([
        'tenant_id' => $this->tenant->id,
        'supplier_id' => $id,
        'invoice_number' => 'FP-VAULT-1',
        'date' => now()->toDateString(),
        'total_amount' => 100,
        'currency' => 'EUR',
        'document_type' => 'TD01',
    ]));
    $export = fn () => app(ExportSupplierPaymentsAction::class)->export(['invoice_ids' => [(string) $invoice->id], 'format' => 'sepa'], (string) $this->admin->id, null);

    expect($export)->toThrow(SupplierComplianceBlockedException::class);

    $this->postJson(SPG_BASE."/suppliers/{$id}/overrides", ['actions' => ['payment'], 'reason' => 'Salary related supplier, DURC renewal in progress'])->assertCreated();

    // The company has no bank account: the export now fails on that, not on the compliance block.
    expect($export)->toThrow(ValidationException::class);
});

test('the payment run, the payment proposal and the bank export all ask the compliance gate before paying', function (): void {
    $root = dirname(__DIR__, 3).'/';

    foreach (['modules/75_AccountsPayable/src/Services/PaymentRunService.php', 'modules/24_Treasury/src/Services/PaymentProposalService.php', 'modules/24_Treasury/src/Actions/ExportSupplierPaymentsAction.php'] as $file) {
        expect((string) file_get_contents($root.$file))->toContain('SupplierComplianceGateInterface')->toContain('assertCanBePaid(');
    }

    expect((string) file_get_contents($root.'modules/44_SupplierPortal/src/Services/SupplierComplianceGate.php'))->toContain('SupplierPaymentEligibilityInterface');
});

test('the legacy purchase order action applies the supplier master gate at creation and at confirmation', function (): void {
    $source = (string) file_get_contents(dirname(__DIR__, 3).'/app/Actions/Purchases/SavePurchaseOrder.php');

    expect($source)->toContain('SupplierEligibilityGuardInterface::StageCreate')->toContain('SupplierEligibilityGuardInterface::StageIssue');
});

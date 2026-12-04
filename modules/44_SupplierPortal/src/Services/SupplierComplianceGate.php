<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Services;

use Modules\Procurement\Contracts\SupplierComplianceGateInterface;
use Modules\Procurement\Contracts\SupplierPaymentEligibilityInterface;
use Modules\Procurement\Exceptions\SupplierComplianceBlockedException;
use Modules\SupplierPortal\Enums\ComplianceScope;
use Modules\SupplierPortal\Models\DocumentRequirement;
use Modules\SupplierPortal\Support\InTenant;

/**
 * The compliance gate of purchasing and payments: refuses the operation when the supplier has a blocking document issue
 * (missing, rejected or expired document of a BLOCKING requirement), unless an active emergency override of the company
 * covers it. A use of an override is counted and audited. The refusal lists the offending documents in the language of
 * the request.
 */
final readonly class SupplierComplianceGate implements SupplierComplianceGateInterface
{
    public function __construct(private SupplierComplianceService $compliance, private ComplianceOverrideService $overrides, private SupplierPaymentEligibilityInterface $vault) {}

    public function assertCanReceivePurchaseOrder(string $tenantId, string $supplierId): void
    {
        $this->assert($tenantId, $supplierId, ComplianceScope::PurchaseOrder);
    }

    public function assertCanBePaid(string $tenantId, string $supplierId): void
    {
        $this->assert($tenantId, $supplierId, ComplianceScope::Payment);
        $this->assertCertificateVault($tenantId, $supplierId);
    }

    /**
     * The certificate vault of Mod 043 (expired or missing DURC, SUVA and the like) under the "payment" stage of the company
     * policy: blocks, only warns or is off; an audited override lets the payment through.
     */
    private function assertCertificateVault(string $tenantId, string $supplierId): void
    {
        $verdict = InTenant::run($tenantId, fn (): array => $this->vault->check($supplierId));

        if ($verdict['blocking'] === []) {
            return;
        }

        $reasons = array_map(static function (string $code): string {
            [$reason, $document] = array_pad(explode(':', $code, 2), 2, null);
            $key = 'supplier_qualification.payment_reasons.'.$reason;

            return ($document === null ? '' : $document.' - ').(__($key) !== $key ? __($key) : $reason);
        }, $verdict['blocking']);

        throw new SupplierComplianceBlockedException(
            __('supplier_qualification.errors.payment_blocked_certificates', ['documents' => implode('; ', $reasons)]),
            ComplianceScope::Payment->value,
            $supplierId,
            array_map(static fn (string $code): array => ['requirement_id' => '', 'code' => $code, 'reason' => 'certificate_vault'], $verdict['blocking']),
        );
    }

    private function assert(string $tenantId, string $supplierId, ComplianceScope $operation): void
    {
        $issues = $this->compliance->blockingIssues($tenantId, $supplierId);

        if ($issues === []) {
            return;
        }

        $override = $this->overrides->activeFor($tenantId, $supplierId, $operation);

        if ($override !== null) {
            $this->overrides->recordUse($override, $operation, $issues);

            return;
        }

        throw new SupplierComplianceBlockedException(
            $this->message($tenantId, $supplierId, $operation, $issues),
            $operation->value,
            $supplierId,
            $issues,
        );
    }

    /**
     * @param  list<array{requirement_id: string, code: string, reason: string}>  $issues
     */
    private function message(string $tenantId, string $supplierId, ComplianceScope $operation, array $issues): string
    {
        $names = InTenant::run($tenantId, static fn (): array => DocumentRequirement::query()->whereIn('id', array_column($issues, 'requirement_id'))->pluck('name', 'id')->all());

        $documents = array_map(static function (array $issue) use ($names): string {
            $key = 'supplier_qualification.documents.'.$issue['code'];
            $label = __($key) !== $key ? __($key) : (string) ($names[$issue['requirement_id']] ?? $issue['code']);

            return $label.' ('.__('supplier_qualification.reasons.'.$issue['reason']).')';
        }, $issues);

        return __($operation === ComplianceScope::PurchaseOrder ? 'supplier_qualification.errors.purchase_order_blocked' : 'supplier_qualification.errors.payment_blocked', ['documents' => implode('; ', $documents)]);
    }
}

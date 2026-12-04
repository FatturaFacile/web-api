<?php

declare(strict_types=1);

namespace Modules\Procurement\Contracts;

/**
 * The supplier certificate vault (Mod 043) seen from payments: before a payment run, a payment proposal or a bank export
 * pays a supplier, the guard checks the qualification status and the mandatory certifications against the "payment"
 * stage of the company policy (off, warn or block). Without the supplier master module nothing is checked.
 */
interface SupplierPaymentEligibilityInterface
{
    /**
     * Evaluates the supplier for the active company. An active audited override lets a blocked payment through (and the use
     * is written to the audit ledger); the reasons of a mode "warn" are returned, never thrown.
     *
     * @return array{blocking: list<string>, warnings: list<string>} reason codes that stop the payment, and reason codes that only warn (a certification reason is suffixed with ":DOCUMENT_TYPE")
     */
    public function check(string $supplierId): array;
}

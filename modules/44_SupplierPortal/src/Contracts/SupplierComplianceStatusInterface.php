<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Contracts;

/**
 * Read model of the compliance dossier of a supplier: which mandatory documents with a blocking criticality are missing,
 * rejected or expired, and what share of the required documents is valid. Implemented by the qualification dossier
 * and consumed by the vendor rating engine, so the rating never queries the document tables directly.
 */
interface SupplierComplianceStatusInterface
{
    /**
     * Blocking issues of the supplier; empty when the supplier may receive orders and payments.
     *
     * @return list<array{requirement_id: string, code: string, reason: 'missing'|'rejected'|'expired'}>
     */
    public function blockingIssues(string $tenantId, string $supplierId): array;

    /**
     * Share (0 to 100, two decimals, as a string) of the applicable required documents that are approved and not expired;
     * null when no document is required from the supplier.
     */
    public function completenessPercent(string $tenantId, string $supplierId): ?string;
}

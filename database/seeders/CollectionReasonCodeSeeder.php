<?php

declare(strict_types=1);

namespace Database\Seeders;

use Modules\CollectionRemittances\Domain\Services\ReasonCodeCatalog;
use Modules\CollectionRemittances\Models\ReturnReasonCode;

/**
 * Global catalogue of the return reason codes of the collection remittances (Mod 146): the ISO 20022 external reason codes of the SEPA
 * R-transactions, the CBI causali of the Ri.Ba. unpaids and the SIX LSV+ / BDD rejection codes, each with its ISO equivalent. The rows have no company
 * (visible to all) and are keyed by source and code, so the seeder is idempotent. The labels are the `collections.reason.*` translation keys.
 */
final class CollectionReasonCodeSeeder extends GlobalDataSeeder
{
    protected function seedGlobalData(): void
    {
        foreach (ReasonCodeCatalog::rows() as $row) {
            ReturnReasonCode::query()->updateOrCreate(
                ['tenant_id' => null, 'source' => $row['source'], 'code' => $row['code']],
                [
                    'iso_equivalent' => $row['iso_equivalent'],
                    'label_key' => $row['label_key'],
                    'is_customer_fault' => $row['is_customer_fault'],
                    'is_retryable' => $row['is_retryable'],
                ],
            );
        }
    }
}

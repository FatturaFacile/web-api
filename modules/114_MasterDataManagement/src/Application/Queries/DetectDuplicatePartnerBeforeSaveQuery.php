<?php

declare(strict_types=1);

namespace Modules\MasterDataManagement\Application\Queries;

/**
 * Looks for stored partners that the partner about to be saved would duplicate. With `persist` every match also lands in the review queue (source
 * `pre_save`), so that the decision of the user (merge, keep both) is recorded against it.
 */
final readonly class DetectDuplicatePartnerBeforeSaveQuery
{
    /**
     * @param  array<string, mixed>  $payload  company_name, first_name, last_name, vat_number, uid_number, fiscal_code, iban, email, phone
     */
    public function __construct(
        public string $tenantId,
        public array $payload,
        public ?string $excludePartnerId = null,
        public bool $persist = false,
    ) {}
}

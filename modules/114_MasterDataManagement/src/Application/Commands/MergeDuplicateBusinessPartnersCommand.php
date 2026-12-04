<?php

declare(strict_types=1);

namespace Modules\MasterDataManagement\Application\Commands;

/**
 * Merges one or more duplicate partners into the survivor in a single atomic transaction.
 */
final readonly class MergeDuplicateBusinessPartnersCommand
{
    /**
     * @param  list<string>  $absorbedPartnerIds
     * @param  array<string, string>  $fieldResolutions  field => id of the partner (survivor or one of the absorbed) whose value the survivor keeps; fields not listed keep the survivor value and are only filled when empty
     */
    public function __construct(
        public string $tenantId,
        public string $survivorPartnerId,
        public array $absorbedPartnerIds,
        public array $fieldResolutions = [],
        public ?string $executedByUserId = null,
    ) {}
}

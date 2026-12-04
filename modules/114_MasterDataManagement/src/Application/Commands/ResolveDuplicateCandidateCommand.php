<?php

declare(strict_types=1);

namespace Modules\MasterDataManagement\Application\Commands;

use Modules\MasterDataManagement\Domain\Enums\ResolutionAction;

/**
 * The reviewer's decision on one candidate of the deduplication queue. A Merge needs a survivor (default: the stored partner of the candidate).
 */
final readonly class ResolveDuplicateCandidateCommand
{
    /**
     * @param  array<string, string>  $fieldResolutions
     */
    public function __construct(
        public string $tenantId,
        public string $candidateId,
        public ResolutionAction $action,
        public ?string $executedByUserId = null,
        public ?string $survivorPartnerId = null,
        public array $fieldResolutions = [],
    ) {}
}

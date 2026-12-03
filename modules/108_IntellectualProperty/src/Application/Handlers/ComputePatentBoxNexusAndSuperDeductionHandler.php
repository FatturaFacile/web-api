<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Application\Handlers;

use Modules\IntellectualProperty\Application\Queries\ComputePatentBoxNexusAndSuperDeductionQuery;
use Modules\IntellectualProperty\Application\Services\PatentBoxService;

final class ComputePatentBoxNexusAndSuperDeductionHandler
{
    public function __construct(private readonly PatentBoxService $patentBox) {}

    /**
     * @return array<string, mixed>
     */
    public function handle(ComputePatentBoxNexusAndSuperDeductionQuery $query): array
    {
        return $this->patentBox->compute($query->familyId, $query->fiscalYear, $query->taxRegime, $query->overrides);
    }
}

<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Application\Queries;

/**
 * Compute the OECD nexus ratio and the Swiss relief / Italian super deduction of a family, a fiscal year and a regime (nothing is saved).
 */
final readonly class ComputePatentBoxNexusAndSuperDeductionQuery
{
    /**
     * @param  array<string, mixed>  $overrides
     */
    public function __construct(public string $familyId, public int $fiscalYear, public string $taxRegime, public array $overrides = []) {}
}

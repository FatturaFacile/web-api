<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Application\Services\Extraction;

use Modules\StatisticalSurveys\Domain\Enums\SourceDomain;

/**
 * The source adapter of every source domain.
 */
final class ExtractorRegistry
{
    /** @var array<string, SourceExtractor> */
    private array $extractors = [];

    public function __construct()
    {
        foreach ([
            new GeneralLedgerExtractor, new FixedAssetsExtractor, new PayrollExtractor, new TimeAttendanceExtractor, new RecruitingVacanciesExtractor,
            new SalesExtractor(SourceDomain::SALES_INVOICES), new SalesExtractor(SourceDomain::SALES_ORDERS), new PosRetailExtractor, new HospitalityExtractor,
        ] as $extractor) {
            $this->extractors[$extractor->domain()->value] = $extractor;
        }
    }

    public function for(SourceDomain $domain): SourceExtractor
    {
        return $this->extractors[$domain->value];
    }
}

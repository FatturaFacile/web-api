<?php

declare(strict_types=1);

namespace Modules\Associations\Http\Controllers;

use Illuminate\Http\JsonResponse;
use Illuminate\Http\Response;
use Modules\Associations\OpenApi\AssociationGet;
use Modules\Associations\Services\SwissGaapFer21Service;
use Modules\Associations\Support\AssociationCapability;

/**
 * The Swiss GAAP FER 21 accounts of a non-profit body. The Italian third sector statements (models A, B, C and D of the D.M. 5 marzo 2020) are produced by
 * the statements endpoints of the module.
 */
final class NonProfitStatementController extends AssociationController
{
    public function __construct(private readonly SwissGaapFer21Service $fer21) {}

    #[AssociationGet('/api/v1/associations/nonprofit/statements/{year}/fer21', 'showAssociationFer21Statement', 'Swiss GAAP FER 21: balance sheet, operating statement and statement of changes in capital with the funds', response: 'AssociationFer21Statement')]
    public function show(int $year): JsonResponse
    {
        $this->allow(AssociationCapability::Read);

        return response()->json(['data' => $this->fer21->statement($year)]);
    }

    #[AssociationGet('/api/v1/associations/nonprofit/statements/{year}/fer21/csv', 'exportAssociationFer21Csv', 'The FER 21 accounts as CSV', file: true)]
    public function csv(int $year): Response
    {
        $this->allow(AssociationCapability::Finance);

        return response($this->fer21->csv($year), 200, [
            'Content-Type' => 'text/csv; charset=UTF-8',
            'Content-Disposition' => 'attachment; filename="fer21-'.$year.'.csv"',
        ]);
    }

    #[AssociationGet('/api/v1/associations/nonprofit/statements/{year}/fer21/pdf', 'printAssociationFer21Statement', 'The FER 21 accounts as PDF', file: true)]
    public function printStatement(int $year): Response
    {
        $this->allow(AssociationCapability::Finance);

        return $this->pdf($this->fer21->pdf($year), "fer21-{$year}.pdf");
    }
}

<?php

declare(strict_types=1);

namespace Modules\Associations\Http\Controllers;

use Carbon\CarbonImmutable;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\AnonymousResourceCollection;
use Illuminate\Http\Response;
use Modules\Associations\Http\Requests\GenerateCertificatesRequest;
use Modules\Associations\Http\Requests\ReasonRequest;
use Modules\Associations\Http\Resources\AssociationRecordResource;
use Modules\Associations\Models\DonorTaxCertificate;
use Modules\Associations\OpenApi\AssociationGet;
use Modules\Associations\OpenApi\AssociationPost;
use Modules\Associations\Services\AdeDonationsXmlService;
use Modules\Associations\Services\DonorCertificateService;
use Modules\Associations\Support\AssociationCapability;

/**
 * The cumulative annual donor certificates (Spendenbescheinigung, ricevuta per erogazione liberale) and the annual communication of the Italian donations to the
 * Agenzia delle Entrate.
 */
final class DonorCertificateController extends AssociationController
{
    public function __construct(
        private readonly DonorCertificateService $certificates,
        private readonly AdeDonationsXmlService $ade,
    ) {}

    #[AssociationGet('/api/v1/associations/nonprofit/certificates', 'listAssociationDonorCertificates', 'Issued donor certificates', query: ['year', 'donor_id', 'per_page'], response: 'AssociationRecord')]
    public function index(Request $request): AnonymousResourceCollection
    {
        $this->allow(AssociationCapability::Read);

        return AssociationRecordResource::collection(DonorTaxCertificate::query()
            ->when($request->filled('year'), static fn ($query) => $query->where('fiscal_year', $request->integer('year')))
            ->when($request->filled('donor_id'), static fn ($query) => $query->where('donor_id', $request->string('donor_id')->toString()))
            ->orderByDesc('fiscal_year')->orderByDesc('sequential_number')
            ->gridPaginate($this->perPage($request)));
    }

    #[AssociationGet('/api/v1/associations/nonprofit/certificates/preview', 'previewAssociationDonorCertificates', 'Deductible and non-deductible donations per donor before the certificates are issued', query: ['year', 'donor_id'], response: 'AssociationDonorCertificatePreview')]
    public function preview(Request $request): JsonResponse
    {
        $this->allow(AssociationCapability::Finance);

        return response()->json(['data' => $this->certificates->preview($request->integer('year', (int) now()->year), $request->filled('donor_id') ? $request->string('donor_id')->toString() : null)]);
    }

    #[AssociationPost('/api/v1/associations/nonprofit/certificates', 'generateAssociationDonorCertificates', 'Issue the cumulative annual certificates of the year', 'AssociationGenerateCertificatesRequest', response: 'AssociationRecord')]
    public function generate(GenerateCertificatesRequest $request): JsonResponse
    {
        $this->allow(AssociationCapability::Finance);
        $result = $this->certificates->generate(
            (int) $request->validated('year'),
            $request->validated('donor_ids'),
            $request->filled('issued_on') ? CarbonImmutable::parse((string) $request->validated('issued_on')) : null,
        );

        return AssociationRecordResource::collection($result['issued'])->additional(['meta' => ['skipped' => $result['skipped']]])->response()->setStatusCode(201);
    }

    #[AssociationGet('/api/v1/associations/nonprofit/certificates/{id}/pdf', 'printAssociationDonorCertificate', 'A donor certificate as PDF', file: true)]
    public function printCertificate(string $id): Response
    {
        $this->allow(AssociationCapability::Read);
        $certificate = DonorTaxCertificate::query()->findOrFail($id);

        return $this->pdf($this->certificates->pdf($certificate), "certificate-{$certificate->certificate_number}.pdf");
    }

    #[AssociationPost('/api/v1/associations/nonprofit/certificates/{id}/cancel', 'cancelAssociationDonorCertificate', 'Cancel a certificate with a reason; its donations can be certified again', 'AssociationRequiredReasonRequest', response: 'AssociationRecord')]
    public function cancel(ReasonRequest $request, string $id): AssociationRecordResource
    {
        $this->allow(AssociationCapability::Finance);

        return new AssociationRecordResource($this->certificates->cancel(DonorTaxCertificate::query()->findOrFail($id), (string) $request->validated('reason')));
    }

    #[AssociationGet('/api/v1/associations/nonprofit/ade-donations/{year}', 'exportAssociationAdeDonations', 'The annual communication of the liberal donations to the Agenzia delle Entrate (Italy) as XML', file: true)]
    public function ade(int $year): Response
    {
        $this->allow(AssociationCapability::Finance);
        $built = $this->ade->build($year);

        return response($built['xml'], 200, [
            'Content-Type' => 'application/xml; charset=UTF-8',
            'Content-Disposition' => 'attachment; filename="erogazioni-liberali-'.$year.'.xml"',
            'X-Donors' => (string) $built['donors'],
            'X-Donations' => (string) $built['donations'],
            'X-Excluded' => (string) $built['excluded'],
        ]);
    }
}

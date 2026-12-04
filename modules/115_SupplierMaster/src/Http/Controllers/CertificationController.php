<?php

declare(strict_types=1);

namespace Modules\SupplierMaster\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Response;
use Modules\Procurement\Http\Controllers\Concerns\ProcurementControllerHelpers;
use Modules\Procurement\Models\Supplier;
use Modules\Procurement\Models\SupplierDocument;
use Modules\SupplierMaster\Http\Requests\StoreCertificationRequest;
use Modules\SupplierMaster\Http\Requests\VerifyCertificationRequest;
use Modules\SupplierMaster\Http\Resources\CertificationResource;
use Modules\SupplierMaster\Services\CertificationService;

/**
 * Document and certification vault of a supplier: the documents, the validity matrix against the required documents of
 * the country, and the verification by the company.
 */
final class CertificationController extends Controller
{
    use ProcurementControllerHelpers;

    public function __construct(private readonly CertificationService $certifications) {}

    public function index(string $id): JsonResponse
    {
        $supplier = Supplier::query()->findOrFail($id);

        return response()->json([
            'data' => CertificationResource::collection(SupplierDocument::query()->where('supplier_id', $supplier->id)->orderBy('document_type')->orderByDesc('expires_at')->get()),
            'matrix' => $this->certifications->matrix($supplier),
            'blocking_issues' => $this->certifications->blockingIssues($supplier),
            'country_code' => $this->certifications->countryOf($supplier),
        ]);
    }

    /**
     * The document types the company tracks per country (required and optional), as codes the form translates.
     */
    public function catalog(): JsonResponse
    {
        return response()->json(['data' => config('supplier_master.document_types')]);
    }

    public function store(StoreCertificationRequest $request, string $id): JsonResponse
    {
        $supplier = Supplier::query()->findOrFail($id);
        $this->authorize('update', $supplier);

        return (new CertificationResource($this->certifications->add($supplier, $request->validated(), $this->actorId($request))))->response()->setStatusCode(Response::HTTP_CREATED);
    }

    public function update(StoreCertificationRequest $request, string $id): CertificationResource
    {
        $document = SupplierDocument::query()->findOrFail($id);
        $this->authorize('update', $document->supplier);

        return new CertificationResource($this->certifications->update($document, $request->validated()));
    }

    public function verify(VerifyCertificationRequest $request, string $id): CertificationResource
    {
        $document = SupplierDocument::query()->findOrFail($id);
        $this->authorize('update', $document->supplier);

        return new CertificationResource($this->certifications->verify($document, (string) $request->input('verification_status'), $this->actorId($request)));
    }

    public function destroy(string $id): Response
    {
        $document = SupplierDocument::query()->findOrFail($id);
        $this->authorize('update', $document->supplier);
        $this->certifications->remove($document);

        return response()->noContent();
    }
}

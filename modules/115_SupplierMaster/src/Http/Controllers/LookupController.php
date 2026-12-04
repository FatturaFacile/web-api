<?php

declare(strict_types=1);

namespace Modules\SupplierMaster\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Modules\Procurement\Models\Supplier;
use Modules\SupplierMaster\Http\Requests\LookupRequest;
use Modules\SupplierMaster\Http\Requests\LookupViesRequest;
use Modules\SupplierMaster\Services\SupplierProfileService;
use Modules\SupplierMaster\Services\ViesLookupService;
use Modules\SupplierMaster\Services\ZefixLookupService;

/**
 * Online registry lookups of the master data form: Zefix (Swiss commercial register) and VIES (EU VAT validation).
 */
final class LookupController extends Controller
{
    public function __construct(private readonly SupplierProfileService $profiles) {}

    public function zefix(LookupRequest $request, ZefixLookupService $zefix): JsonResponse
    {
        $result = $zefix->lookup($request->input('uid'), $request->input('name'));
        $this->remember($request->input('supplier_id'), 'zefix', $result);

        return response()->json(['data' => $result]);
    }

    public function vies(LookupViesRequest $request, ViesLookupService $vies): JsonResponse
    {
        $result = $vies->lookup((string) $request->input('country_code'), (string) $request->input('vat_number'));
        $this->remember($request->input('supplier_id'), 'vies', $result);

        return response()->json(['data' => $result]);
    }

    /**
     * @param  array<string, mixed>  $result
     */
    private function remember(?string $supplierId, string $source, array $result): void
    {
        $supplier = $supplierId === null ? null : Supplier::query()->find($supplierId);

        if ($supplier !== null) {
            $this->profiles->recordLookup($supplier, $source, $result);
        }
    }
}

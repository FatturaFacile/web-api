<?php

declare(strict_types=1);

namespace Modules\SupplierMaster\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Modules\Procurement\Models\Supplier;
use Modules\SupplierMaster\Domain\ValueObjects\CodiceFiscale;
use Modules\SupplierMaster\Domain\ValueObjects\Iban;
use Modules\SupplierMaster\Domain\ValueObjects\PartitaIva;
use Modules\SupplierMaster\Domain\ValueObjects\SwissUid;
use Modules\SupplierMaster\Http\Requests\RegistryRequest;
use Modules\SupplierMaster\Http\Requests\UpdateSupplierProfileRequest;
use Modules\SupplierMaster\Http\Requests\ValidateIdentifierRequest;
use Modules\SupplierMaster\Http\Resources\SupplierProfileResource;
use Modules\SupplierMaster\Models\SupplierAddress;
use Modules\SupplierMaster\Models\SupplierMasterContact;
use Modules\SupplierMaster\Services\SupplierProfileService;
use Modules\SupplierMaster\Services\SupplierRegistryQuery;

/**
 * Supplier registry and dual CH/IT master data.
 */
final class SupplierMasterController extends Controller
{
    public function __construct(
        private readonly SupplierRegistryQuery $registry,
        private readonly SupplierProfileService $profiles,
    ) {}

    public function index(RegistryRequest $request): JsonResponse
    {
        $page = $this->registry->paginate($request->filters(), (string) $request->input('sort', 'company_name'), (string) $request->input('direction', 'asc'), (int) $request->input('per_page', 25));

        return response()->json([
            'data' => $page->items(),
            'meta' => ['current_page' => $page->currentPage(), 'per_page' => $page->perPage(), 'total' => $page->total(), 'last_page' => $page->lastPage()],
        ]);
    }

    public function show(string $id): SupplierProfileResource
    {
        return $this->resource(Supplier::query()->findOrFail($id));
    }

    public function update(UpdateSupplierProfileRequest $request, string $id): SupplierProfileResource
    {
        $supplier = Supplier::query()->findOrFail($id);
        $this->authorize('update', $supplier);

        $this->profiles->save($supplier, $request->validated(), $request->user()?->getAuthIdentifier() === null ? null : (string) $request->user()->getAuthIdentifier());

        return $this->resource($supplier->refresh());
    }

    /**
     * Live validation of one identifier for the form: normalised value and, for an IBAN, whether it is a QR-IBAN.
     */
    public function validateIdentifier(ValidateIdentifierRequest $request): JsonResponse
    {
        $value = (string) $request->input('value');

        $result = match ($request->input('type')) {
            'uid' => ($uid = SwissUid::tryFrom($value)) === null ? ['valid' => false] : ['valid' => true, 'normalized' => $uid->withSuffix(), 'vat_suffix' => $uid->vatSuffix],
            'iban' => ($iban = Iban::tryFrom($value)) === null ? ['valid' => false] : ['valid' => true, 'normalized' => $iban->formatted(), 'country_code' => $iban->country(), 'is_qr_iban' => $iban->isQrIban(), 'clearing_number' => $iban->institutionId()],
            'partita_iva' => ($vat = PartitaIva::tryFrom($value)) === null ? ['valid' => false] : ['valid' => true, 'normalized' => $vat->value],
            'codice_fiscale' => ($cf = CodiceFiscale::tryFrom($value)) === null ? ['valid' => false] : ['valid' => true, 'normalized' => $cf->value, 'is_company' => $cf->isCompany()],
            default => preg_match('/^[A-Za-z0-9]{7}$/', $value) === 1 ? ['valid' => true, 'normalized' => strtoupper($value)] : ['valid' => false],
        };

        return response()->json(['data' => $result + ['type' => $request->input('type'), 'message_key' => $result['valid'] ? null : 'supplier_master.validation.'.$request->input('type').'_invalid']]);
    }

    private function resource(Supplier $supplier): SupplierProfileResource
    {
        return new SupplierProfileResource([
            'supplier' => $supplier,
            'profile' => $this->profiles->find($supplier),
            'addresses' => SupplierAddress::query()->where('supplier_id', $supplier->id)->orderByDesc('is_primary')->get(),
            'contacts' => SupplierMasterContact::query()->where('supplier_id', $supplier->id)->orderByDesc('is_primary')->get(),
        ]);
    }
}

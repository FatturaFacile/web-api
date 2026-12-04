<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use App\Models\Contact;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\ReturnableTransportItems\Application\Services\DepositLedgerService;
use Modules\ReturnableTransportItems\Http\Controllers\Concerns\InteractsWithRti;
use Modules\ReturnableTransportItems\Http\Requests\DepositFilterRequest;
use Modules\ReturnableTransportItems\Http\Resources\DepositEntryResource;
use Modules\ReturnableTransportItems\Models\RtiContainerType;
use Modules\ReturnableTransportItems\Models\RtiDepositEntry;
use OpenApi\Attributes as OA;

/**
 * The deposit ledger of the returnable containers: deposits charged at the shipment, refunded at the return or forfeited when the
 * containers are lost, with the VAT regime of the company, and the deposit position per customer and container type.
 */
final class DepositController extends Controller
{
    use ApiResponse;
    use InteractsWithRti;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/rti/deposits', operationId: 'rtiDepositsIndex', summary: 'Deposit ledger (filters: counterparty_type, counterparty_id, entry_type, rti_container_type_id, from, to)', security: self::SECURITY, tags: ['Returnable transport items'], responses: [new OA\Response(response: 200, description: 'Deposit entries')])]
    public function index(DepositFilterRequest $request, DepositLedgerService $service): JsonResponse
    {
        Gate::authorize('viewAny', RtiDepositEntry::class);

        return $this->paged($service->paginate($request->validated(), $this->perPage()), DepositEntryResource::class);
    }

    #[OA\Get(path: '/api/v1/rti/deposits/balances', operationId: 'rtiDepositsBalances', summary: 'Deposit position per counterparty, container type and currency: charged, refunded, forfeited and still held', security: self::SECURITY, tags: ['Returnable transport items'], responses: [new OA\Response(response: 200, description: 'Deposit balances')])]
    public function balances(DepositFilterRequest $request, DepositLedgerService $service): JsonResponse
    {
        Gate::authorize('viewAny', RtiDepositEntry::class);

        $rows = $service->balances($request->validated());
        $names = Contact::query()->whereIn('id', array_column($rows, 'counterparty_id'))->get()->mapWithKeys(static fn (Contact $contact): array => [(string) $contact->getKey() => (string) ($contact->company_name ?: trim((string) $contact->first_name.' '.(string) $contact->last_name))]);
        $types = RtiContainerType::query()->whereIn('id', array_column($rows, 'rti_container_type_id'))->get()->keyBy(fn (RtiContainerType $type): string => (string) $type->getKey());

        $rows = array_map(static fn (array $row): array => $row + [
            'counterparty_name' => $names[$row['counterparty_id']] ?? '',
            'container_type_code' => $types[$row['rti_container_type_id']]->code ?? '',
            'container_type_name' => $types[$row['rti_container_type_id']]->name ?? '',
        ], $rows);

        return $this->successResponse($rows, $this->message('loaded'));
    }
}

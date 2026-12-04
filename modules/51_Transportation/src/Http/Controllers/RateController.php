<?php

declare(strict_types=1);

namespace Modules\Transportation\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Validation\ValidationException;
use Modules\Transportation\Http\Controllers\Concerns\InteractsWithTransportation;
use Modules\Transportation\Http\Requests\RateCalculationRequest;
use Modules\Transportation\Models\TmsCarrier;
use Modules\Transportation\Models\TmsTariffTable;
use Modules\Transportation\Services\RateCalculator;
use OpenApi\Attributes as OA;

/**
 * Rate calculation of one carrier for a shipment.
 */
final class RateController extends Controller
{
    use InteractsWithTransportation;

    public function __construct(private readonly RateCalculator $rates) {}

    #[OA\Post(path: '/api/v1/transportation/rates/calculate', operationId: 'calculateTransportationRate', description: 'Prices a shipment with the active tariff tables of one carrier valid on the date: the most specific band matching the zones, the weight and the distance gives the fixed amount plus the price per kg and per km the rate basis allows, raised to the minimum charge, plus the fuel surcharge. 422 when no band matches.', summary: 'Calculate a freight rate', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Transportation'], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(required: ['carrier_id', 'weight_kg'], properties: [new OA\Property(property: 'carrier_id', type: 'string', format: 'uuid'), new OA\Property(property: 'weight_kg', type: 'string', example: '250'), new OA\Property(property: 'distance_km', type: 'string', example: '420', nullable: true), new OA\Property(property: 'origin_zone', type: 'string', nullable: true), new OA\Property(property: 'destination_zone', type: 'string', nullable: true), new OA\Property(property: 'volume_cbm', description: 'Raises the weight to the volumetric weight of the carrier', type: 'string', nullable: true), new OA\Property(property: 'loading_meters', type: 'string', nullable: true), new OA\Property(property: 'origin_country', type: 'string', nullable: true), new OA\Property(property: 'origin_postcode', description: 'Resolves the origin zone (wins over origin_zone)', type: 'string', nullable: true), new OA\Property(property: 'destination_country', type: 'string', nullable: true), new OA\Property(property: 'destination_postcode', type: 'string', nullable: true), new OA\Property(property: 'surcharges', description: 'Requested surcharge types: adr, tail_lift, island, toll', type: 'array', items: new OA\Items(type: 'string'), nullable: true), new OA\Property(property: 'date', type: 'string', format: 'date', nullable: true), new OA\Property(property: 'currency', type: 'string', example: 'EUR', nullable: true)])), responses: [
        new OA\Response(response: 200, description: 'The rate with its breakdown', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', ref: '#/components/schemas/TransportationRateOffer')])),
        new OA\Response(ref: '#/components/responses/TransportationUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/TransportationForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/TransportationNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/TransportationUnprocessable', response: 422),
    ])]
    public function calculate(RateCalculationRequest $request): JsonResponse
    {
        $this->authorize('viewAny', TmsTariffTable::class);
        $data = $request->validated();

        $carrier = TmsCarrier::query()->findOrFail($data['carrier_id']);
        $tenantId = $this->tenantId();
        $weight = $this->rates->chargeableWeight($carrier, (string) $data['weight_kg'], isset($data['volume_cbm']) ? (string) $data['volume_cbm'] : null, isset($data['loading_meters']) ? (string) $data['loading_meters'] : null);
        $originZone = $this->rates->zoneOf($tenantId, $data['origin_country'] ?? null, $data['origin_postcode'] ?? null) ?? $data['origin_zone'] ?? null;
        $destinationZone = $this->rates->zoneOf($tenantId, $data['destination_country'] ?? null, $data['destination_postcode'] ?? null) ?? $data['destination_zone'] ?? null;
        $offer = $this->rates->rate($carrier, $weight, isset($data['distance_km']) ? (string) $data['distance_km'] : null, $originZone, $destinationZone, $data['date'] ?? now()->toDateString(), $data['currency'] ?? null, $data['surcharges'] ?? []);

        if ($offer === null) {
            throw ValidationException::withMessages(['carrier_id' => [__('transportation_errors.rate.no_rate', ['carrier' => $carrier->name])]]);
        }

        return response()->json(['data' => $offer]);
    }
}

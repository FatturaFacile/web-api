<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Http\Controllers;

use App\Http\Controllers\Controller;
use Carbon\CarbonImmutable;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Modules\OmnichannelMessaging\Application\Queries\GetOmnichannelAnalyticsQuery;
use Modules\OmnichannelMessaging\Http\Controllers\Concerns\RespondsWithPages;
use OpenApi\Attributes as OA;

/**
 * Delivery analytics of the omnichannel messages.
 */
final class AnalyticsController extends Controller
{
    use RespondsWithPages;

    #[OA\Get(path: '/api/v1/omnichannel/analytics', operationId: 'omnichannelAnalytics', summary: 'Sent, delivered, read, replied and failed messages per channel, fallback SMS and credits (default: last 30 days)', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Omnichannel'], responses: [new OA\Response(response: 200, description: 'Totals, per channel figures and inbox state')])]
    public function show(Request $request, GetOmnichannelAnalyticsQuery $query): JsonResponse
    {
        $from = $this->date($request->query('from'));
        $to = $this->date($request->query('to'));

        return $this->successResponse($query->handle($from?->startOfDay(), $to?->endOfDay()));
    }

    private function date(mixed $value): ?CarbonImmutable
    {
        if (! is_string($value) || $value === '') {
            return null;
        }

        try {
            return CarbonImmutable::parse($value);
        } catch (\Throwable) {
            return null;
        }
    }
}

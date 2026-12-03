<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\PluginMarketplace\Application\Services\PluginSlotService;
use Modules\PluginMarketplace\Domain\Enums\PluginUiSlot;
use Modules\PluginMarketplace\Domain\Exceptions\PluginDomainException;
use Modules\PluginMarketplace\Http\Controllers\Concerns\InteractsWithPlugins;
use Modules\PluginMarketplace\Models\TenantInstalledPlugin;
use OpenApi\Attributes as OA;

/**
 * Declarative widgets that the installed plugins of the company render in a UI slot (read by every member).
 */
final class SlotController extends Controller
{
    use ApiResponse;
    use InteractsWithPlugins;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/plugins/slots/{slot}', operationId: 'pluginsSlotsShow', summary: 'Widgets of the plugins that declared a UI slot', security: self::SECURITY, tags: ['Plugins'], responses: [new OA\Response(response: 200, description: 'Slot content')])]
    public function show(string $slot, PluginSlotService $slots): JsonResponse
    {
        Gate::authorize('viewAny', TenantInstalledPlugin::class);

        $uiSlot = PluginUiSlot::tryFrom($slot) ?? throw PluginDomainException::because('slot_unknown', ['slot' => $slot], 404);

        return $this->successResponse(['slot' => $uiSlot->value, 'plugins' => $slots->collect($uiSlot)], $this->message('loaded'));
    }
}

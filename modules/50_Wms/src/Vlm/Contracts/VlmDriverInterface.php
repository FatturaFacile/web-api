<?php

declare(strict_types=1);

namespace Modules\Wms\Vlm\Contracts;

use Modules\Wms\Models\WmsVlmDevice;
use Modules\Wms\Models\WmsVlmRequest;
use Modules\Wms\Vlm\DTOs\VlmDispatchResult;
use Modules\Wms\Vlm\DTOs\VlmStatusResult;
use Modules\Wms\Vlm\Enums\VlmVendor;
use Modules\Wms\Vlm\Exceptions\VlmGatewayException;

/**
 * One maker's gateway of a vertical lift module. A driver translates the vendor-neutral request of the WMS into the call the
 * gateway of that maker understands and its answers back into WMS statuses; the endpoint comes from the device record.
 */
interface VlmDriverInterface
{
    /**
     * The vendor key of the {@see VlmVendor} the driver serves.
     */
    public function vendor(): string;

    /**
     * Asks the lift to bring the tray of the request to its bay.
     *
     * @throws VlmGatewayException when the gateway cannot be reached
     */
    public function dispatch(WmsVlmDevice $device, WmsVlmRequest $request, string $callbackUrl): VlmDispatchResult;

    /**
     * Reads the state of a request already sent.
     *
     * @throws VlmGatewayException when the gateway cannot be reached
     */
    public function status(WmsVlmDevice $device, WmsVlmRequest $request): VlmStatusResult;

    /**
     * Withdraws a request that has not been completed yet.
     *
     * @throws VlmGatewayException when the gateway cannot be reached
     */
    public function cancel(WmsVlmDevice $device, WmsVlmRequest $request): bool;

    /**
     * Whether the gateway answers.
     */
    public function ping(WmsVlmDevice $device): bool;
}

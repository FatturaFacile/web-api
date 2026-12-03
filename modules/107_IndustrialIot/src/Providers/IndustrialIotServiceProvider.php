<?php

declare(strict_types=1);

namespace Modules\IndustrialIot\Providers;

use Illuminate\Support\Facades\Event;
use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\IndustrialIot\Listeners\DispatchRecipeOnPhaseStarted;
use Modules\IndustrialIot\Models\IoTGateway;
use Modules\IndustrialIot\Models\MachineDownlinkDispatch;
use Modules\IndustrialIot\Models\MachineStopEvent;
use Modules\IndustrialIot\Models\MachineTelemetrySample;
use Modules\IndustrialIot\Models\RealtimeOeeSnapshot;
use Modules\IndustrialIot\Policies\IotPolicy;
use Modules\Manufacturing\Events\MesExecutionStartedEvent;

/**
 * Mod 163 — industrial IoT connector (Issue #409): OPC-UA / MQTT Sparkplug B / Modbus TCP / MTConnect gateways of CNC and PLC machines, the
 * bidirectional link (recipe downlink, telemetry uplink with automatic progress declaration), stop detection, real time OEE, energy allocation, the
 * Andon board and the Industria 4.0 / Transizione 5.0 and EnAW / IEC 62443 evidence.
 */
final class IndustrialIotServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        $this->mergeConfigFrom(__DIR__.'/../../../../config/industrial_iot.php', 'industrial_iot');
    }

    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');
        $this->loadViewsFrom(__DIR__.'/../../resources/views', 'industrial_iot');

        foreach ([IoTGateway::class, MachineTelemetrySample::class, MachineStopEvent::class, RealtimeOeeSnapshot::class, MachineDownlinkDispatch::class] as $model) {
            Gate::policy($model, IotPolicy::class);
        }

        Event::listen(MesExecutionStartedEvent::class, [DispatchRecipeOnPhaseStarted::class, 'handle']);
    }
}

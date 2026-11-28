<?php

declare(strict_types=1);

namespace Modules\SolarOm\Http\Requests;

/**
 * The SCADA daily aggregates of a plant and the latest string currents.
 */
final class IngestTelemetryRequest extends SolarOmRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'days' => ['present', 'array', 'max:400'],
            'days.*.metric_date' => ['required', 'date'],
            'days.*.h_poa_kwh_m2' => ['required', 'numeric', 'min:0', 'max:15'],
            'days.*.g_poa_wm2' => ['nullable', 'numeric', 'min:0', 'max:1800'],
            'days.*.module_temp_c' => ['nullable', 'numeric', 'between:-40,120'],
            'days.*.ambient_temp_c' => ['nullable', 'numeric', 'between:-50,60'],
            'days.*.actual_ac_energy_kwh' => ['required', 'numeric', 'min:0'],
            'days.*.self_consumed_kwh' => ['nullable', 'numeric', 'min:0'],
            'days.*.grid_injected_kwh' => ['nullable', 'numeric', 'min:0'],
            'days.*.bess_charged_kwh' => ['nullable', 'numeric', 'min:0'],
            'days.*.bess_discharged_kwh' => ['nullable', 'numeric', 'min:0'],
            'days.*.bess_soh_percent' => ['nullable', 'numeric', 'between:0,100'],
            'days.*.total_sunlight_hours' => ['required', 'numeric', 'between:0,24'],
            'days.*.forced_outage_hours' => ['nullable', 'numeric', 'between:0,24'],
            'days.*.dso_curtailment_hours' => ['nullable', 'numeric', 'between:0,24'],
            'days.*.force_majeure_hours' => ['nullable', 'numeric', 'between:0,24'],
            'strings' => ['sometimes', 'array', 'max:5000'],
            'strings.*.code' => ['required', 'string', 'max:40'],
            'strings.*.current_a' => ['nullable', 'numeric', 'min:0', 'max:100'],
        ];
    }
}

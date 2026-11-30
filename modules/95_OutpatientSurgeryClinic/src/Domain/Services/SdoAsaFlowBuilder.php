<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Domain\Services;

/**
 * Builds the regional discharge flows of Italy: the SDO (scheda di dimissione ospedaliera, inpatient and day hospital) and the ASA (assistenza specialistica
 * ambulatoriale, outpatient) flow. The file has a header record "H" with the structure code, the flow kind and the period, one record "D" per episode
 * (pipe separated) and a trailer record "T" with the number of records and the sum of the amounts. Private practice (libera professione) and direct or
 * indirect insurance conventions are flagged on the record. The layout is a reference layout: every region publishes its own record specification.
 */
final class SdoAsaFlowBuilder
{
    /**
     * @param  array{structure_code: string, flow_kind: string, period: string, episodes: list<array{episode_code: string, patient_hash: string, admission_date: string, discharge_date: string, regime: string, diagnosis_code: string|null, procedure_code: string, tariff_code: string|null, amount: float, private_practice: bool, convention: string|null}>}  $flow
     */
    public function generate(array $flow): string
    {
        $lines = ['H|'.$this->clean($flow['structure_code']).'|'.strtoupper($flow['flow_kind']).'|'.$flow['period']];
        $total = 0.0;

        foreach ($flow['episodes'] as $episode) {
            $lines[] = implode('|', [
                'D',
                $this->clean($episode['episode_code']),
                $episode['patient_hash'],
                $episode['admission_date'],
                $episode['discharge_date'],
                $episode['regime'],
                $this->clean((string) $episode['diagnosis_code']),
                $this->clean($episode['procedure_code']),
                $this->clean((string) $episode['tariff_code']),
                number_format($episode['amount'], 2, '.', ''),
                $episode['private_practice'] ? 'LP' : 'SSN',
                $this->clean((string) $episode['convention']),
            ]);
            $total += $episode['amount'];
        }

        $lines[] = 'T|'.count($flow['episodes']).'|'.number_format($total, 2, '.', '');

        return implode("\n", $lines)."\n";
    }

    private function clean(string $value): string
    {
        return str_replace(['|', "\r", "\n"], ' ', trim($value));
    }
}

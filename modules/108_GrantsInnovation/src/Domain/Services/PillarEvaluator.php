<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Domain\Services;

use Modules\GrantsInnovation\Domain\Enums\Light;
use Modules\GrantsInnovation\Domain\Enums\Pillar;

/**
 * Traffic light of the five pillars of a subsidised asset (order, supplier invoices, delivery and interconnection, technical appraisal, F24 quotas and
 * OIC 16). Every pillar answers a light and a stable reason code translated by the dictionary (GRANTS.PILLAR.REASON.*).
 */
final class PillarEvaluator
{
    /**
     * @param  array{orders_total: int, orders_annotated: int, invoices_total: int, invoices_open: int, has_asset: bool, interconnection_verified: bool, iot_linked: bool, ex_post_submitted: bool, auditor_certified: bool, quotas_total: int, quotas_unlocked: int, deferred_rows: int}  $facts
     * @return array<string, array{light: string, reason: string}>
     */
    public function evaluate(array $facts): array
    {
        return [
            Pillar::Order->value => $this->order($facts),
            Pillar::Invoices->value => $this->invoices($facts),
            Pillar::Delivery->value => $this->delivery($facts),
            Pillar::Appraisal->value => $this->appraisal($facts),
            Pillar::F24Oic16->value => $this->f24($facts),
        ];
    }

    /**
     * @param  array<string, array{light: string, reason: string}>  $pillars
     */
    public function overall(array $pillars): Light
    {
        $lights = array_column($pillars, 'light');

        return match (true) {
            in_array(Light::Red->value, $lights, true) => Light::Red,
            in_array(Light::Amber->value, $lights, true) => Light::Amber,
            default => Light::Green,
        };
    }

    /**
     * @param  array<string, mixed>  $facts
     * @return array{light: string, reason: string}
     */
    private function order(array $facts): array
    {
        return match (true) {
            $facts['orders_total'] === 0 => $this->result(Light::Red, 'no_orders'),
            $facts['orders_annotated'] < $facts['orders_total'] => $this->result(Light::Amber, 'orders_not_annotated'),
            default => $this->result(Light::Green, 'orders_annotated'),
        };
    }

    /**
     * @param  array<string, mixed>  $facts
     * @return array{light: string, reason: string}
     */
    private function invoices(array $facts): array
    {
        return match (true) {
            $facts['invoices_open'] > 0 => $this->result(Light::Red, 'invoice_anomalies'),
            $facts['invoices_total'] === 0 => $this->result(Light::Amber, 'no_invoices_checked'),
            default => $this->result(Light::Green, 'invoices_compliant'),
        };
    }

    /**
     * @param  array<string, mixed>  $facts
     * @return array{light: string, reason: string}
     */
    private function delivery(array $facts): array
    {
        return match (true) {
            ! $facts['has_asset'] => $this->result(Light::Red, 'no_asset'),
            ! $facts['interconnection_verified'] => $this->result(Light::Red, 'not_interconnected'),
            ! $facts['iot_linked'] => $this->result(Light::Amber, 'iot_missing'),
            default => $this->result(Light::Green, 'interconnected'),
        };
    }

    /**
     * @param  array<string, mixed>  $facts
     * @return array{light: string, reason: string}
     */
    private function appraisal(array $facts): array
    {
        return match (true) {
            $facts['ex_post_submitted'] && $facts['auditor_certified'] => $this->result(Light::Green, 'appraisal_complete'),
            $facts['ex_post_submitted'] || $facts['auditor_certified'] => $this->result(Light::Amber, 'appraisal_partial'),
            default => $this->result(Light::Red, 'appraisal_missing'),
        };
    }

    /**
     * @param  array<string, mixed>  $facts
     * @return array{light: string, reason: string}
     */
    private function f24(array $facts): array
    {
        return match (true) {
            $facts['quotas_total'] === 0 || $facts['deferred_rows'] === 0 => $this->result(Light::Red, 'not_synchronised'),
            $facts['quotas_unlocked'] === 0 => $this->result(Light::Amber, 'quotas_locked'),
            default => $this->result(Light::Green, 'quotas_available'),
        };
    }

    /**
     * @return array{light: string, reason: string}
     */
    private function result(Light $light, string $reason): array
    {
        return ['light' => $light->value, 'reason' => $reason];
    }
}

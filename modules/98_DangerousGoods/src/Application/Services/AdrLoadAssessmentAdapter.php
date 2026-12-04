<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Application\Services;

use App\Contracts\AdrLoadAssessor;
use App\Support\Adr\AdrAssessment;

/**
 * Implements the platform contract of the ADR load assessment on the compliance service of the module: the 1,000 point rule and the mixed loading check
 * of the goods being consolidated (cross-dock), booked (dock appointment) or planned (transport order). The driver and vehicle checks are left out: the
 * load has no driver or vehicle yet, they are verified when the delivery note is dispatched.
 */
final class AdrLoadAssessmentAdapter implements AdrLoadAssessor
{
    /** Warnings that concern the driver or the vehicle of the transport, not the goods of the load. */
    private const array TransportWarnings = [
        'DRIVER_CERTIFICATE_MISSING', 'DRIVER_CFP_EXPIRED', 'DRIVER_CFP_CLASS_NOT_COVERED', 'VEHICLE_PROFILE_MISSING', 'ORANGE_PLATES_MISSING',
        'ADR_KIT_MISSING', 'VEHICLE_CERTIFICATE_EXPIRED', 'TUNNEL_CATEGORY_FORBIDDEN',
    ];

    public function __construct(private readonly AdrComplianceService $compliance) {}

    public function assess(array $items): AdrAssessment
    {
        $rows = array_values(array_filter($items, static fn (array $item): bool => (float) $item['quantity'] > 0.0));

        if ($rows === []) {
            return AdrAssessment::none();
        }

        $evaluation = $this->compliance->simulate($rows, null, null, null, null);

        if ($evaluation['has_dangerous_goods'] !== true) {
            return AdrAssessment::none();
        }

        /** @var array<string, mixed> $points */
        $points = $evaluation['points'];
        $unByKey = [];

        foreach ((array) $evaluation['lines'] as $line) {
            $unByKey[(string) $line['key']] = (string) $line['un_number'];
        }

        $violations = [];

        foreach ((array) $evaluation['mixed_loading']['violations'] as $violation) {
            $violations[] = [
                'un_number_a' => $unByKey[(string) $violation['line_a']] ?? '',
                'un_number_b' => $unByKey[(string) $violation['line_b']] ?? '',
                'class_a' => (string) $violation['class_a'],
                'class_b' => (string) $violation['class_b'],
                'rule' => (string) $violation['rule'],
                'reason_code' => (string) $violation['reason_code'],
                'reason' => (string) ($violation['reason'] ?? ''),
            ];
        }

        $warnings = [];

        foreach ((array) $evaluation['warnings'] as $warning) {
            if (! in_array($warning['code'], self::TransportWarnings, true)) {
                $warnings[] = ['code' => (string) $warning['code'], 'severity' => (string) $warning['severity'], 'text' => (string) $warning['text']];
            }
        }

        return new AdrAssessment(
            true,
            (float) $points['total_points'],
            (float) $points['threshold'],
            (bool) $points['requires_full_adr'],
            $evaluation['blocked'] === true,
            $violations,
            $warnings,
        );
    }
}

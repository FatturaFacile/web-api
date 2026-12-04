<?php

declare(strict_types=1);

/*
|--------------------------------------------------------------------------
| Mod 236 — ADR assessment of the loads of the logistics documents (issue #482)
|--------------------------------------------------------------------------
| What happens when the goods of a cross-dock order, a dock appointment or a transport order cannot be loaded together (ADR 7.5.2 mixed loading):
| `block` refuses the save with a 422 problem listing the incompatible pairs, `warn` stores the assessment and lets the user go on, `off` skips the check.
| The ADR points total and the incompatible pairs are always stored with the document when the check is not `off`.
*/
return [
    'cross_dock' => env('ADR_CROSS_DOCK_MODE', 'block'),
    'dock_appointment' => env('ADR_DOCK_APPOINTMENT_MODE', 'warn'),
    'transport_order' => env('ADR_TRANSPORT_ORDER_MODE', 'warn'),
];

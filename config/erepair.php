<?php

declare(strict_types=1);

/*
|--------------------------------------------------------------------------
| Smartphone, PC and electronics repair shops (Mod 396)
|--------------------------------------------------------------------------
| Working assumptions of the vertical, to be reviewed with the shop owner: the shop hours quoted in the "ready for pickup" message, the
| unclaimed-device reminder ladder, the retention of the quote approval link and the throttle of the public tracking page.
*/
return [
    // Days after the device is ready for pickup on which a reminder goes out (15 / 30 / 60 / 90 / 180); the last one announces the disposal.
    'unclaimed_reminder_days' => [15, 30, 60, 90, 180],

    // Channels a reminder or a notification can use, in the order of preference of the shop.
    'channels' => ['sms', 'whatsapp', 'email'],

    // Hours of the counter quoted in the "ready for pickup" message (one line per range, plain text, not translated: they are data).
    'store_hours' => env('EREPAIR_STORE_HOURS', 'Mon-Fri 09:00-12:30 / 14:30-19:00, Sat 09:30-13:00'),

    // A microscope quote link stops answering after this many days.
    'quote_link_days' => 7,

    // Express repairs promise a finished device within this window of minutes.
    'express_minutes' => ['min' => 30, 'max' => 60],

    // The public tracking page and the quote approval answer 30 requests per minute and IP.
    'public_throttle' => '30,1',

    // Frontend path of the public tracking page the QR code of the receipt points to ({token} is replaced).
    'tracking_path' => '/repair/track/{token}',

    // Used-device purchases are booked under the VAT margin scheme (art. 36 DL 41/95 in Italy); the shop confirms the regime per purchase.
    'buyback_margin_regime' => ['IT' => 'MARGIN_ART_36', 'CH' => 'NONE'],

    // B2B list price of each Level 3 board repair (EUR) and the discount percentage of each partner tier.
    'dealer_list_prices' => [
        'CPU_REBALLING' => 120.0, 'TRISTAR_HYDRA_IC' => 80.0, 'NAND_DATA_RECOVERY' => 180.0, 'BGA_MICROSOLDERING' => 100.0, 'OTHER' => 60.0,
    ],
    'dealer_tier_discount' => ['STANDARD' => 0.0, 'SILVER' => 7.5, 'GOLD' => 15.0],

    // Printable labels (thermal roll, millimetres).
    'label' => ['width_mm' => 62, 'esd_tray_height_mm' => 29, 'receipt_height_mm' => 100],
];

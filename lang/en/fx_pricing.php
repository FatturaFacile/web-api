<?php

declare(strict_types=1);

/*
| Texts of the API for the dynamic multi-currency price lists (Issue #455): success messages, domain errors (rendered as RFC 7807 problems, the
| stable code is translated by the client as FXP.ERR.<code>) and the corridor breach notification.
*/

return [
    'messages' => [
        'listed' => 'Records retrieved successfully.',
        'shown' => 'Record retrieved successfully.',
        'profile_saved' => 'Rounding profile saved.',
        'profile_deleted' => 'Rounding profile deleted.',
        'rounding_previewed' => 'Rounding calculated.',
        'price_list_saved' => 'Price list saved.',
        'price_list_deleted' => 'Price list deleted.',
        'item_saved' => 'Price list item saved.',
        'items_generated' => 'Price list items generated.',
        'override_reset' => 'Manual override removed: the item has the calculated price again.',
        'item_deleted' => 'Price list item removed.',
        'corridor_saved' => 'FX corridor saved.',
        'no_corridor' => 'The price list has no FX corridor.',
        'corridor_evaluated' => 'FX corridor evaluated.',
        'proposal_dismissed' => 'Repricing proposal dismissed.',
        'reprice_previewed' => 'Repricing preview calculated.',
        'repriced' => 'Price list repriced on the new FX rate.',
        'margin_evaluated' => 'Margin evaluated at today\'s spot rate.',
        'margin_unlocked' => 'Margin alert unlocked.',
        'margin_rejected' => 'Margin alert rejected.',
    ],

    'errors' => [
        'rounding_tier_invalid' => 'A rounding tier uses an invalid strategy (:strategy).',
        'rounding_tier_range' => 'A rounding tier has an upper bound (:to) that is not above its lower bound (:from).',
        'rounding_tier_overlap' => 'The rounding tiers overlap.',
        'rounding_step_required' => 'The rounding step is required and must be greater than zero.',
        'rounding_profile_in_use' => 'The profile is used by at least one price list and cannot be deleted.',
        'rounding_profile_read_only' => 'The shipped profiles are read-only: duplicate it to change it.',
        'same_currency' => 'The base currency and the target currency must differ.',
        'fx_rate_invalid' => 'The exchange rate must be greater than zero.',
        'base_price_list_required' => 'A base price list is required when the list is pegged to a base price list.',
        'validity_range_invalid' => 'The validity end date is before the start date.',
        'code_taken' => 'A price list with the code :code already exists.',
        'price_invalid' => 'The price must be greater than zero.',
        'item_exists' => 'The product is already in the price list.',
        'no_base_amount' => 'The product has no price base (base price list, cost or recent exchange rate).',
        'fx_rate_unavailable' => 'No recent exchange rate is available for the pair :pair.',
        'currency_unsupported' => 'The currency is not supported by the dynamic price lists (:from, :to).',
        'price_list_not_found' => 'Price list not found.',
        'proposal_not_pending' => 'The proposal has already been handled.',
        'override_reason_required' => 'The reason for the unlock is required (at least :min characters).',
        'margin_below_minimum' => ':lines line(s) below the minimum margin (lowest :margin% against :minimum% at the spot rate :rate): a manager with the approve-margin-override permission must unlock the document.',
    ],

    'notifications' => [
        'breach' => [
            'subject' => 'FX corridor breached: price list :code (:pair)',
            'body' => 'The spot rate :spot of :pair has been outside the corridor around the reference rate :reference for :days consecutive days (deviation :deviation%). A repricing proposal is waiting for your review.',
            'action' => 'Open the price list to preview and apply the guided repricing.',
        ],
    ],
];

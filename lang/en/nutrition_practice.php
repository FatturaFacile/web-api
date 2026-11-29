<?php

declare(strict_types=1);

return [
    'messages' => [
        'listed' => 'List retrieved successfully.',
        'loaded' => 'Data retrieved successfully.',
        'record_saved' => 'The patient record was saved.',
        'record_archived' => 'The patient record was archived.',
        'package_saved' => 'The care package was saved.',
        'package_cancelled' => 'The care package was cancelled.',
        'package_scheduled' => 'The next visit was scheduled.',
        'reminder_sent' => 'The follow-up reminder was sent.',
        'measurement_previewed' => 'The values were calculated.',
        'measurement_saved' => 'The visit was recorded.',
        'measurement_deleted' => 'The visit was deleted.',
        'plan_saved' => 'The meal plan was saved.',
        'plan_published' => 'The meal plan was published to the patient app.',
        'plan_archived' => 'The meal plan was archived.',
        'shopping_list_loaded' => 'The shopping list was retrieved.',
        'shopping_item_checked' => 'The shopping list was updated.',
        'substitution_calculated' => 'The equivalent quantity was calculated.',
        'diary_logged' => 'The meal was logged.',
        'diary_reviewed' => 'The diary entry was reviewed.',
        'profile_saved' => 'The billing profile was saved.',
        'billing_previewed' => 'The invoice preview was calculated.',
        'invoice_created' => 'The healthcare invoice was created.',
        'transmission_recorded' => 'The Sistema TS transmission outcome was recorded.',
    ],

    'errors' => [
        'record_not_found' => 'The patient record does not exist.',
        'record_archived' => 'An archived patient record cannot be changed.',
        'package_not_found' => 'The care package does not exist.',
        'package_closed' => 'The care package is no longer active.',
        'package_expired' => 'The care package has expired.',
        'package_exhausted' => 'The care package has no visits left.',
        'package_other_patient' => 'The care package belongs to another patient.',
        'package_already_invoiced' => 'The care package has already been invoiced.',
        'measurement_not_found' => 'The visit does not exist.',
        'plan_not_found' => 'The meal plan does not exist.',
        'plan_archived' => 'An archived meal plan cannot be changed or published.',
        'plan_empty' => 'The meal plan has no items to publish.',
        'food_not_found' => 'The food does not exist.',
        'substitution_impossible' => 'The food :food cannot replace the planned one on this basis.',
        'shopping_item_not_found' => 'The shopping list has no such item.',
        'entry_not_found' => 'The diary entry does not exist.',
        'photo_not_found' => 'The photo does not exist.',
        'customer_required' => 'Link a customer to the patient record before invoicing.',
        'no_billable_lines' => 'There is nothing to invoice.',
        'tariff_code_unknown' => 'The tariff 590 code :code is unknown.',
        'swiss_profile_incomplete' => 'The ZSR and GLN numbers are required to invoice under tariff 590.',
        'document_not_found' => 'The billing document does not exist.',
        'document_has_no_xml' => 'The billing document has no XML payload.',
        'transmission_not_applicable' => 'The Sistema TS transmission cannot be recorded for this document.',
        'no_reminder_recipient' => 'The patient has no e-mail address or phone number for the reminder channel, or the channel is switched off.',
        'macro_split_not_100' => 'The macronutrient split must add up to 100 percent.',
    ],

    'reminder' => [
        'subject' => 'Reminder: your next nutrition visit',
        'body' => 'Hello :name, this is a reminder of your next visit on :date. Reply to this message if you need to change the appointment.',
    ],

    'tariff' => [
        'initial_consultation' => 'Initial nutritional consultation',
        'follow_up_consultation' => 'Follow-up nutritional consultation',
        'bia_measurement' => 'Bioelectrical impedance measurement',
        'diet_plan' => 'Elaboration of the dietary plan',
    ],

    'billing' => [
        'social_security_contribution' => 'Integrative social security contribution',
    ],
];

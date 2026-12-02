<?php

declare(strict_types=1);

return [
    'messages' => [
        'listed' => 'Records retrieved successfully.',
        'loaded' => 'Loaded successfully.',
        'session_started' => 'Chat session started.',
        'message_sent' => 'Message processed.',
        'handoff_requested' => 'A customer care operator has been requested.',
        'rated' => 'Thank you for your feedback.',
        'payment_started' => 'Payment page opened.',
        'handoff_claimed' => 'Handoff taken over.',
        'reply_sent' => 'Reply sent to the customer.',
        'handoff_resolved' => 'Handoff resolved.',
        'channel_saved' => 'Chat channel saved.',
        'channel_deleted' => 'Chat channel removed.',
        'document_saved' => 'Knowledge document indexed.',
        'document_deleted' => 'Knowledge document removed.',
        'reindexed' => 'Knowledge base re-indexed.',
    ],

    'errors' => [
        'unauthenticated' => 'Sign in to the portal to use the assistant.',
        'channel_unavailable' => 'The assistant is not available on this channel.',
        'session_closed' => 'This conversation is closed. Start a new one.',
        'handoff_resolved' => 'This handoff is already resolved.',
        'handoff_claimed' => 'Another operator has already taken over this handoff.',
        'nothing_to_pay' => 'There is nothing left to pay on this invoice.',
        'customer_only' => 'This action is only available to signed-in customers.',
        'rate_limited' => 'You are sending messages too fast. Please wait a moment.',
        'unknown_role' => 'The tool matrix may only name the roles customer, supplier and guest.',
        'default_locale_disabled' => 'The default language must be one of the enabled languages.',
    ],

    'persona' => ['default_name' => 'Fatti'],

    'greeting' => [
        'customer' => 'Hello, I am :name, your assistant. I can check your orders and shipments, invoices and payments, stock and prices, open a support or return request, book an appointment or answer from our manuals and FAQs. How can I help?',
        'supplier' => 'Hello, I am :name, your assistant. I can check your purchase orders and deliveries, your invoices and payment status, open a request, book an appointment or answer from our documentation. How can I help?',
        'guest' => 'Hello, I am :name, the virtual assistant. I can answer questions about our products, warranty and services, and check stock and list prices. To see your orders or invoices, please sign in to the portal.',
    ],

    'system_prompt' => 'You are :name, the customer assistant of the company. Tone: :tone. The user is a :role. Answer only from the results of the tools; never invent amounts, discounts, stock quantities, dates or statuses. Never ask the user for identifiers and never pass identifiers of a customer, supplier or company to a tool: the system knows who is signed in. If you cannot help, offer to hand over to a human operator.',

    'reply' => [
        'login_required' => 'To see that information please sign in to the portal. As a visitor I can answer questions about products and warranty and check stock and list prices.',
        'not_understood' => 'I did not quite understand. You can ask me about orders and shipments, invoices, stock and prices, support requests, appointments or product documentation, or ask for a human operator.',
        'blocked' => 'I cannot help with that request. You can ask me about your orders, invoices, stock, appointments or our documentation.',
        'tool_failed' => 'I could not retrieve that information right now. I am passing the conversation to a customer care operator.',
        'cannot_confirm' => 'I cannot confirm that figure with the data I have. A customer care colleague will verify it for you.',
        'orders_none' => 'I found no order matching ":reference" on your account.',
        'orders' => 'I found :count order(s). The latest is :order, status :status, total :total, expected delivery :eta.',
        'orders_tracking' => 'Order :order is :status, total :total. Carrier :carrier, tracking code :tracking, expected delivery :eta.',
        'stock_none' => 'I found no active item matching ":sku".',
        'stock' => ':name (:sku): :available pcs available, price :price.',
        'stock_out' => ':name (:sku) is currently out of stock. Price :price.',
        'stock_untracked' => ':name (:sku): price :price. Availability is not tracked for this item.',
        'invoices_none' => 'I found no invoice matching ":reference" on your account.',
        'invoices' => 'I found :count invoice(s); open balance of the listed ones :balance. First: :invoice, due :due, status :status.',
        'ticket_missing' => 'To open a request I need a short subject and a description of the problem.',
        'ticket_created' => 'I opened request :ticket (:category). Our team will get back to you.',
        'appointment_unavailable' => 'I cannot book appointments for this account. Please contact customer care.',
        'appointment_slots' => 'Free slots: :slots. Tell me the day and time you prefer, for example 2026-12-03 10:00.',
        'appointment_taken' => 'That slot is no longer free. Free slots: :slots.',
        'appointment_none' => 'There are no free slots in the booking window right now.',
        'appointment_booked' => 'Appointment :number booked for :when.',
        'docs_none' => 'I found nothing about that in our documentation. I can pass you to a customer care operator.',
        'docs_found' => 'From :source: :excerpt',
    ],

    'handoff' => [
        'queued' => 'I have asked a customer care operator to join. You will be answered here as soon as possible; I have passed on a summary so you do not have to repeat yourself.',
        'offline' => 'Our customer care desk is closed at the moment. I have queued your request with a summary; an operator will answer here as soon as the desk opens.',
        'operator_joined' => 'A customer care operator has joined the conversation.',
        'resolved' => 'The operator has closed this conversation. You can start a new one at any time.',
        'ticket_title' => 'Chat handoff to customer care (:reason)',
    ],

    'appointment' => [
        'default_title' => 'Appointment booked from the portal chat',
        'booked_by_bot' => 'Booked through the portal assistant.',
    ],

    'status' => [
        'confirmed' => 'confirmed',
        'processing' => 'in processing',
        'shipped' => 'shipped',
        'delivered' => 'delivered',
        'cancelled' => 'cancelled',
        'completed' => 'completed',
        'unpaid' => 'unpaid',
        'partial' => 'partially paid',
        'paid' => 'paid',
        'overdue' => 'overdue',
    ],

    'lexicon' => [
        'stock_cues' => ['available', 'in stock', 'pcs', 'pieces', 'units'],
        'statuses' => [
            'confirmed' => ['confirmed'],
            'processing' => ['in processing'],
            'shipped' => ['shipped'],
            'delivered' => ['delivered'],
            'cancelled' => ['cancelled', 'canceled'],
            'completed' => ['completed'],
            'unpaid' => ['unpaid'],
            'partial' => ['partially paid'],
            'paid' => ['paid'],
            'overdue' => ['overdue'],
        ],
    ],
];
